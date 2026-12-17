using System;
using System.Buffers.Binary;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace MasterHub.Core.StarCitizen;

public enum StarCitizenTelemetryStatus { Unavailable, Connected, Live }

public sealed record StarCitizenTelemetrySnapshot(
    StarCitizenTelemetryStatus Status,
    DateTimeOffset ReceivedAt,
    string? ShipName = null,
    string? ShipClass = null,
    string? MasterMode = null,
    string? OperatorMode = null,
    float? SpeedMps = null,
    float? HydrogenFuel = null,
    float? QuantumFuel = null,
    float? RadarAltitudeM = null,
    float? VerticalSpeedMps = null,
    float? HeadingDegrees = null,
    float? ShieldLevel = null,
    float? HullHealth = null,
    int? WeaponsReady = null,
    int? WeaponsTotal = null,
    int? Decoys = null,
    int? Noise = null,
    string? QuantumState = null,
    string? QuantumDestination = null,
    float? QuantumEtaSeconds = null,
    bool? GearDeployed = null,
    bool? VtolDeployed = null,
    bool? EnginesOnline = null,
    bool? WeaponsOnline = null,
    bool? ShieldsOnline = null,
    bool? CoolersOnline = null,
    string? GameMode = null)
{
    public static StarCitizenTelemetrySnapshot Unavailable(string? reason = null) =>
        new(StarCitizenTelemetryStatus.Unavailable, DateTimeOffset.UtcNow, GameMode: reason);
}

/// <summary>
/// Read-only client for Star Citizen's local gRPC telemetry service. It connects only to loopback,
/// never reads game memory, never modifies game files, and never sends control actions.
/// </summary>
public interface IStarCitizenTelemetryService : IDisposable
{
    StarCitizenTelemetrySnapshot Latest { get; }
    event Action<StarCitizenTelemetrySnapshot>? Updated;
    void Start();
}

public sealed class StarCitizenTelemetryService : IStarCitizenTelemetryService
{
    private const string Endpoint = "http://127.0.0.1:2942/sc.game.telemetry.v1.GameTelemetryService/TelemetryStream";
    private const int MaxFrameBytes = 1_000_000;
    private static readonly TimeSpan StreamIdleTimeout = TimeSpan.FromSeconds(10);
    private readonly HttpClient _http;
    private readonly CancellationTokenSource _stop = new();
    private readonly object _gate = new();
    private StarCitizenTelemetrySnapshot _latest = StarCitizenTelemetrySnapshot.Unavailable("LOCAL API OFFLINE");
    private Task? _worker;
    private bool _disposed;

    public StarCitizenTelemetryService()
    {
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
        _http = new HttpClient(new SocketsHttpHandler { EnableMultipleHttp2Connections = true }) { Timeout = Timeout.InfiniteTimeSpan };
    }

    public StarCitizenTelemetrySnapshot Latest { get { lock (_gate) return _latest; } }
    public event Action<StarCitizenTelemetrySnapshot>? Updated;

    public void Start()
    {
        lock (_gate)
        {
            if (_disposed || _worker != null) return;
            _worker = Task.Run(() => RunAsync(_stop.Token));
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint)
                {
                    Version = HttpVersion.Version20,
                    VersionPolicy = HttpVersionPolicy.RequestVersionExact,
                    Content = new ByteArrayContent(new byte[5]) // empty protobuf request, with the gRPC message envelope
                };
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/grpc");
                request.Headers.TryAddWithoutValidation("TE", "trailers");
                using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException($"Local telemetry service returned {(int)response.StatusCode}.");

                Publish(new StarCitizenTelemetrySnapshot(StarCitizenTelemetryStatus.Connected, DateTimeOffset.UtcNow, GameMode: "WAITING FOR PLAYER DATA"));
                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                while (!cancellationToken.IsCancellationRequested)
                {
                    var header = new byte[5];
                    if (!await ReadExactAsync(stream, header, cancellationToken).ConfigureAwait(false))
                    {
                        Publish(StarCitizenTelemetrySnapshot.Unavailable("TELEMETRY STREAM ENDED"));
                        break;
                    }
                    if (header[0] != 0) throw new InvalidDataException("Compressed telemetry frames are not supported.");
                    int length = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(1, 4));
                    if (length < 0 || length > MaxFrameBytes) throw new InvalidDataException("Telemetry frame size is invalid.");
                    var payload = new byte[length];
                    if (!await ReadExactAsync(stream, payload, cancellationToken).ConfigureAwait(false))
                    {
                        Publish(StarCitizenTelemetrySnapshot.Unavailable("TELEMETRY FRAME INCOMPLETE"));
                        break;
                    }
                    var snapshot = ParseResponse(payload);
                    Publish(snapshot with { Status = StarCitizenTelemetryStatus.Live, ReceivedAt = DateTimeOffset.UtcNow });
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                Publish(StarCitizenTelemetrySnapshot.Unavailable(ex is HttpRequestException ? "LOCAL API OFFLINE" : "TELEMETRY DISCONNECTED"));
            }

            try { await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false); }
            catch (OperationCanceledException) { break; }
        }
    }

    private void Publish(StarCitizenTelemetrySnapshot snapshot)
    {
        lock (_gate) _latest = snapshot;
        try { Updated?.Invoke(snapshot); } catch { }
    }

    private static async Task<bool> ReadExactAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            using var idle = CancellationTokenSource.CreateLinkedTokenSource(ct);
            idle.CancelAfter(StreamIdleTimeout);
            int read;
            try
            {
                read = await stream.ReadAsync(buffer.AsMemory(offset, buffer.Length - offset), idle.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                throw new TimeoutException($"Star Citizen telemetry stream was idle for {StreamIdleTimeout.TotalSeconds:0} seconds.");
            }

            if (read == 0) return false;
            offset += read;
        }
        return true;
    }

    internal static StarCitizenTelemetrySnapshot ParseResponse(byte[] data)
    {
        string? shipName = null, shipClass = null, masterMode = null, operatorMode = null, quantumState = null, destination = null, gameMode = null;
        float? speed = null, hydrogen = null, quantumFuel = null, altitude = null, vertical = null, heading = null, shields = null, hull = null, eta = null;
        bool? gear = null, vtol = null, engines = null, weaponsOnline = null, shieldsOnline = null, coolers = null;
        int ready = 0, total = 0, decoys = 0, noise = 0;
        bool hasWeapons = false, hasDecoys = false, hasNoise = false;

        var root = new ProtoReader(data);
        while (root.TryRead(out int field, out int wire, out ulong scalar, out float number, out byte[]? nested))
        {
            if (wire != 2 || nested == null) continue;
            switch (field)
            {
                case 3: ParseVehicleFrame(nested, ref shipName, ref shipClass, ref masterMode, ref speed, ref hydrogen, ref quantumFuel, ref altitude, ref vertical, ref heading, ref shields, ref hull, ref quantumState, ref destination, ref eta, ref gear, ref vtol, ref engines, ref weaponsOnline, ref shieldsOnline, ref coolers); break;
                case 4: ParseWeapons(nested, ref ready, ref total, ref decoys, ref noise, ref hasWeapons, ref hasDecoys, ref hasNoise); break;
                case 6: operatorMode = ParseActor(nested); break;
                case 9: gameMode = ParseGame(nested); break;
            }
        }

        return new StarCitizenTelemetrySnapshot(
            StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow,
            shipName, shipClass, masterMode, operatorMode, speed, hydrogen, quantumFuel,
            altitude, vertical, heading, shields, hull,
            hasWeapons ? ready : null, hasWeapons ? total : null,
            hasDecoys ? decoys : null, hasNoise ? noise : null,
            quantumState, destination, eta, gear, vtol, engines, weaponsOnline, shieldsOnline, coolers, gameMode);
    }

    private static void ParseVehicleFrame(byte[] data, ref string? name, ref string? shipClass, ref string? mode,
        ref float? speed, ref float? hydrogen, ref float? quantumFuel, ref float? altitude, ref float? vertical,
        ref float? heading, ref float? shields, ref float? hull, ref string? quantumState, ref string? destination,
        ref float? eta, ref bool? gear, ref bool? vtol, ref bool? engines, ref bool? weapons, ref bool? shieldOnline, ref bool? coolers)
    {
        // TelemetryStreamResponse.vehicle is a VehicleFrame; VehicleFrame.state (field 2)
        // contains the actual VehicleState fields consumed by ParseVehicle.
        var frame = new ProtoReader(data);
        while (frame.TryRead(out int field, out int wire, out ulong scalar, out float number, out byte[]? nested))
        {
            if (field == 2 && wire == 2 && nested != null)
                ParseVehicle(nested, ref name, ref shipClass, ref mode, ref speed, ref hydrogen, ref quantumFuel,
                    ref altitude, ref vertical, ref heading, ref shields, ref hull, ref quantumState, ref destination,
                    ref eta, ref gear, ref vtol, ref engines, ref weapons, ref shieldOnline, ref coolers);
        }
    }

    private static void ParseVehicle(byte[] data, ref string? name, ref string? shipClass, ref string? mode,
        ref float? speed, ref float? hydrogen, ref float? quantumFuel, ref float? altitude, ref float? vertical,
        ref float? heading, ref float? shields, ref float? hull, ref string? quantumState, ref string? destination,
        ref float? eta, ref bool? gear, ref bool? vtol, ref bool? engines, ref bool? weapons, ref bool? shieldOnline, ref bool? coolers)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
        {
            if (w == 2 && b != null)
            {
                if (f == 1) name = Text(b);
                else if (f == 2) shipClass = Text(b);
                else if (f == 8) ParseFlight(b, ref speed, ref hydrogen, ref quantumFuel, ref altitude, ref vertical, ref heading, ref gear, ref vtol);
                else if (f == 9) ParsePower(b, ref engines, ref weapons, ref shieldOnline, ref coolers);
                else if (f == 10) shields = ParseShield(b);
                else if (f == 12) mode = ParseMasterMode(b);
                else if (f == 13) ParseQuantum(b, ref quantumState, ref destination, ref eta);
            }
            else if (f == 11 && w == 5) hull = n;
        }
    }

    private static void ParseFlight(byte[] data, ref float? speed, ref float? hydrogen, ref float? quantumFuel,
        ref float? altitude, ref float? vertical, ref float? heading, ref bool? gear, ref bool? vtol)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
        {
            if (w == 2 && b != null && f == 1)
            {
                var state = new ProtoReader(b);
                while (state.TryRead(out int sf, out int sw, out ulong sv, out float sn, out byte[]? sb))
                {
                    if (sw == 0 && sf == 2) gear = sv switch { 1 => false, 3 => true, _ => null };
                    if (sw == 0 && sf == 3) vtol = sv switch { 1 => false, 3 => true, _ => null };
                }
            }
            else if (w == 2 && b != null && f == 3)
            {
                var instruments = new ProtoReader(b);
                while (instruments.TryRead(out int inf, out int iw, out ulong iv, out float value, out byte[]? ib))
                {
                    if (iw != 5) continue;
                    switch (inf) { case 1: speed = value; break; case 2: hydrogen = value; break; case 3: quantumFuel = value; break; case 7: altitude = value; break; case 8: vertical = value; break; case 10: heading = value; break; }
                }
            }
        }
    }

    private static void ParsePower(byte[] data, ref bool? engines, ref bool? weapons, ref bool? shields, ref bool? coolers)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
            if (w == 0) { if (f == 2) engines = v != 0; else if (f == 3) weapons = v != 0; else if (f == 4) coolers = v != 0; else if (f == 8 || f == 9) shields = v != 0; }
    }

    private static float? ParseShield(byte[] data)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
            if (f == 1 && w == 5) return n;
        return null;
    }

    private static string? ParseMasterMode(byte[] data)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
            if (f == 1 && w == 0) return v switch { 1 => "NAV", 2 => "SCM", 3 => "STEALTH", _ => null };
        return null;
    }

    private static void ParseQuantum(byte[] data, ref string? state, ref string? destination, ref float? eta)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
        {
            if (f == 1 && w == 0) state = v switch { 1 => "OFF", 2 => "IDLE", 3 => "ALIGN", 4 => "TRAVEL", 5 => "COOLDOWN", _ => null };
            else if (f == 4 && w == 2 && b != null) destination = ParseLocation(b);
            else if (f == 5 && w == 5) eta = n;
        }
    }

    private static string? ParseLocation(byte[] data)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
            if (f == 2 && w == 2 && b != null) return Text(b);
        return null;
    }

    private static void ParseWeapons(byte[] data, ref int ready, ref int total, ref int decoys, ref int noise, ref bool hasWeapons, ref bool hasDecoys, ref bool hasNoise)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
        {
            if (f == 4 && w == 2 && b != null)
            {
                total++; hasWeapons = true;
                var weapon = new ProtoReader(b);
                while (weapon.TryRead(out int wf, out int ww, out ulong wv, out float wn, out byte[]? wb))
                    if (wf == 3 && ww == 0 && wv != 0) ready++;
            }
            else if (f == 5 && w == 2 && b != null)
            {
                var cm = new ProtoReader(b);
                int type = 0, amount = 0;
                while (cm.TryRead(out int cf, out int cw, out ulong cv, out float cn, out byte[]? cb))
                { if (cf == 1 && cw == 0) type = (int)cv; if (cf == 2 && cw == 0) amount = (int)cv; }
                if (type == 1) { decoys = amount; hasDecoys = true; }
                if (type == 2) { noise = amount; hasNoise = true; }
            }
        }
    }

    private static string? ParseActor(byte[] data)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
        {
            if (f == 2 && w == 2 && b != null)
            {
                var actor = new ProtoReader(b);
                while (actor.TryRead(out int af, out int aw, out ulong av, out float an, out byte[]? ab))
                    if (af == 5 && aw == 0) return av switch { 2 => "FLIGHT", 3 => "COMBAT", 4 => "TURRET", 5 => "MISSILE", 6 => "SCANNING", 7 => "MINING", 8 => "QUANTUM", 9 => "REFUEL", 11 => "SALVAGE", _ => null };
            }
        }
        return null;
    }

    private static string? ParseGame(byte[] data)
    {
        var r = new ProtoReader(data);
        while (r.TryRead(out int f, out int w, out ulong v, out float n, out byte[]? b))
            if (f == 3 && w == 2 && b != null) return Text(b);
        return null;
    }

    private static string Text(byte[] bytes) => System.Text.Encoding.UTF8.GetString(bytes);

    private ref struct ProtoReader
    {
        private readonly ReadOnlySpan<byte> _data;
        private int _position;
        public ProtoReader(ReadOnlySpan<byte> data) { _data = data; _position = 0; }

        public bool TryRead(out int field, out int wire, out ulong scalar, out float number, out byte[]? bytes)
        {
            field = wire = 0; scalar = 0; number = 0; bytes = null;
            if (_position >= _data.Length) return false;
            ulong tag = ReadVarint();
            field = (int)(tag >> 3); wire = (int)(tag & 7);
            if (field == 0) throw new InvalidDataException("Invalid protobuf field.");
            switch (wire)
            {
                case 0: scalar = ReadVarint(); break;
                case 1: Ensure(8); _position += 8; break;
                case 2:
                    ulong size = ReadVarint();
                    if (size > (ulong)(_data.Length - _position)) throw new InvalidDataException("Invalid protobuf length.");
                    bytes = _data.Slice(_position, (int)size).ToArray(); _position += (int)size; break;
                case 3:
                    SkipGroup(field); break;
                case 4:
                    throw new InvalidDataException("Unexpected protobuf end-group tag.");
                case 5:
                    Ensure(4); number = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(_data.Slice(_position, 4))); _position += 4; break;
                default: throw new InvalidDataException("Unsupported protobuf wire type.");
            }
            return true;
        }

        private ulong ReadVarint()
        {
            ulong result = 0; int shift = 0;
            while (_position < _data.Length && shift < 64)
            {
                byte b = _data[_position++];
                if (shift == 63 && (b & 0xFE) != 0)
                    throw new InvalidDataException("Protobuf varint exceeds 64 bits.");
                result |= (ulong)(b & 0x7F) << shift;
                if ((b & 0x80) == 0) return result;
                shift += 7;
            }
            throw new InvalidDataException("Invalid protobuf varint.");
        }

        private void SkipGroup(int groupField)
        {
            while (_position < _data.Length)
            {
                ulong tag = ReadVarint();
                int field = (int)(tag >> 3);
                int wire = (int)(tag & 7);
                if (field == 0) throw new InvalidDataException("Invalid protobuf group field.");

                if (wire == 4)
                {
                    if (field != groupField) throw new InvalidDataException("Mismatched protobuf end-group tag.");
                    return;
                }

                switch (wire)
                {
                    case 0: ReadVarint(); break;
                    case 1: Ensure(8); _position += 8; break;
                    case 2:
                        ulong size = ReadVarint();
                        if (size > (ulong)(_data.Length - _position)) throw new InvalidDataException("Invalid protobuf length.");
                        _position += (int)size;
                        break;
                    case 3: SkipGroup(field); break;
                    case 5: Ensure(4); _position += 4; break;
                    default: throw new InvalidDataException("Unsupported protobuf wire type.");
                }
            }
            throw new InvalidDataException("Unterminated protobuf group.");
        }

        private void Ensure(int count)
        {
            if (count < 0 || _position > _data.Length - count)
                throw new InvalidDataException("Truncated protobuf field.");
        }
    }

    public void Dispose()
    {
        lock (_gate) { if (_disposed) return; _disposed = true; }
        _stop.Cancel();
        try { _worker?.Wait(TimeSpan.FromSeconds(2)); } catch { }
        _http.Dispose();
        _stop.Dispose();
    }
}
