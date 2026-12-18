using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MasterHub.Core.StarCitizen;
using Xunit;

namespace MasterHub.Core.Tests.StarCitizen;

public sealed class StarCitizenTelemetryParserTests
{
    [Fact]
    public void ParseResponse_MapsKnownFlightStateValues()
    {
        var snapshot = StarCitizenTelemetryService.ParseResponse(CreateResponse());

        Assert.Equal(StarCitizenTelemetryStatus.Live, snapshot.Status);
        Assert.Equal(false, snapshot.GearDeployed);
        Assert.Equal(true, snapshot.VtolDeployed);
        Assert.Equal("NAV", snapshot.MasterMode);
    }

    [Fact]
    public void ParseResponse_SkipsDeprecatedUnknownGroups()
    {
        var response = new List<byte>();
        WriteVarint(response, (100u << 3) | 3u); // start group, field 100
        WriteVarint(response, (1u << 3) | 0u);
        WriteVarint(response, 99);
        WriteVarint(response, (100u << 3) | 4u); // matching end group
        response.AddRange(CreateResponse());

        var snapshot = StarCitizenTelemetryService.ParseResponse(response.ToArray());

        Assert.Equal(false, snapshot.GearDeployed);
        Assert.Equal(true, snapshot.VtolDeployed);
    }

    [Fact]
    public void Accumulator_MergesIndependentSectionsAndExpiresStaleVehicleState()
    {
        var accumulator = new StarCitizenTelemetryAccumulator();
        var start = new DateTimeOffset(2026, 12, 17, 0, 0, 0, TimeSpan.Zero);

        var vehicle = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(CreateResponse()), start);
        Assert.Equal(false, vehicle.GearDeployed);
        Assert.Equal(true, vehicle.VtolDeployed);

        var actor = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(CreateActorResponse()), start.AddSeconds(1));
        Assert.Equal(false, actor.GearDeployed);
        Assert.Equal(true, actor.VtolDeployed);
        Assert.Equal("NAV", actor.MasterMode);
        Assert.Equal("FLIGHT", actor.OperatorMode);

        var expired = accumulator.Apply(
            StarCitizenTelemetryService.ParseFrame(Array.Empty<byte>()),
            start.AddSeconds(5));

        Assert.Null(expired.GearDeployed);
        Assert.Null(expired.VtolDeployed);
        Assert.Null(expired.MasterMode);
        Assert.Null(expired.OperatorMode);
    }

    [Fact]
    public void Accumulator_PreservesFieldsOmittedFromPartialUpdateWithinSameSection()
    {
        var accumulator = new StarCitizenTelemetryAccumulator();
        var start = new DateTimeOffset(2026, 12, 18, 0, 0, 0, TimeSpan.Zero);

        var complete = new StarCitizenTelemetryFrame(
            new StarCitizenTelemetrySnapshot(
                StarCitizenTelemetryStatus.Live, start,
                ShipName: "Test Ship", MasterMode: "NAV", GearDeployed: true,
                WeaponsOnline: true, SpeedMps: 42),
            HasVehicle: true, HasWeapons: false, HasActor: false, HasGame: false);
        accumulator.Apply(complete, start);

        var partial = new StarCitizenTelemetryFrame(
            new StarCitizenTelemetrySnapshot(
                StarCitizenTelemetryStatus.Live, start.AddSeconds(1),
                SpeedMps: 55),
            HasVehicle: true, HasWeapons: false, HasActor: false, HasGame: false);
        var merged = accumulator.Apply(partial, start.AddSeconds(1));

        Assert.Equal("Test Ship", merged.ShipName);
        Assert.Equal("NAV", merged.MasterMode);
        Assert.True(merged.GearDeployed);
        Assert.True(merged.WeaponsOnline);
        Assert.Equal(55, merged.SpeedMps);
    }

    [Fact]
    public void Accumulator_KeepsVehicleStateAtFreshnessBoundaryAndExpiresImmediatelyAfter()
    {
        var accumulator = new StarCitizenTelemetryAccumulator();
        var start = new DateTimeOffset(2026, 12, 17, 0, 0, 0, TimeSpan.Zero);
        var initial = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(CreateResponse()), start);
        var atBoundary = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(Array.Empty<byte>()), start.AddSeconds(3));
        Assert.Equal(initial.GearDeployed, atBoundary.GearDeployed);
        Assert.Equal(initial.VtolDeployed, atBoundary.VtolDeployed);
        var expired = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(Array.Empty<byte>()), start.AddMilliseconds(3001));
        Assert.Null(expired.GearDeployed);
        Assert.Null(expired.VtolDeployed);
        Assert.Null(expired.MasterMode);
        Assert.Equal(StarCitizenTelemetryStatus.Connected, expired.Status);
    }

    [Fact]
    public void Accumulator_RefreshesOnlyTheSectionThatActuallyArrives()
    {
        var accumulator = new StarCitizenTelemetryAccumulator();
        var start = new DateTimeOffset(2026, 12, 17, 0, 0, 0, TimeSpan.Zero);
        accumulator.Apply(StarCitizenTelemetryService.ParseFrame(CreateResponse()), start);
        var actorOnly = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(CreateActorResponse()), start.AddSeconds(2));
        Assert.Equal(false, actorOnly.GearDeployed);
        Assert.Equal(true, actorOnly.VtolDeployed);
        Assert.Equal("NAV", actorOnly.MasterMode);
        Assert.Equal("FLIGHT", actorOnly.OperatorMode);
        var afterVehicleExpiry = accumulator.Apply(StarCitizenTelemetryService.ParseFrame(CreateActorResponse()), start.AddMilliseconds(3001));
        Assert.Null(afterVehicleExpiry.GearDeployed);
        Assert.Null(afterVehicleExpiry.VtolDeployed);
        Assert.Null(afterVehicleExpiry.MasterMode);
        Assert.Equal("FLIGHT", afterVehicleExpiry.OperatorMode);
    }

    [Fact]
    public void Accumulator_ClearsFutureDatedSectionsAfterSystemClockMovesBackwards()
    {
        var accumulator = new StarCitizenTelemetryAccumulator();
        var start = new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero);

        var initial = accumulator.Apply(
            StarCitizenTelemetryService.ParseFrame(CreateResponse()), start);
        Assert.Equal(false, initial.GearDeployed);
        Assert.Equal(true, initial.VtolDeployed);

        // Simulate a wall-clock correction: a prior section timestamp is now in the future.
        var afterClockCorrection = accumulator.Apply(
            StarCitizenTelemetryService.ParseFrame(Array.Empty<byte>()), start.AddSeconds(-1));

        Assert.Null(afterClockCorrection.GearDeployed);
        Assert.Null(afterClockCorrection.VtolDeployed);
        Assert.Null(afterClockCorrection.MasterMode);
        Assert.Equal(StarCitizenTelemetryStatus.Connected, afterClockCorrection.Status);
    }

    [Fact]
    public void ParsePower_TreatsOmittedProto3BooleansAsOffWhenPowerSectionExists()
    {
        var power = new List<byte>();
        WriteFieldVarint(power, 2, 1); // engines on; omitted booleans default to false

        var vehicle = new List<byte>();
        WriteFieldBytes(vehicle, 9, power.ToArray());

        var frame = new List<byte>();
        WriteFieldBytes(frame, 2, vehicle.ToArray());

        var response = new List<byte>();
        WriteFieldBytes(response, 3, frame.ToArray());

        var snapshot = StarCitizenTelemetryService.ParseResponse(response.ToArray());

        Assert.True(snapshot.EnginesOnline);
        Assert.False(snapshot.WeaponsOnline);
        Assert.False(snapshot.ShieldsOnline);
        Assert.False(snapshot.CoolersOnline);
    }

    [Fact]
    public void ParsePower_ReportsShieldsOnlineOnlyWhenBothComponentsArePowered()
    {
        var power = new List<byte>();
        WriteFieldVarint(power, 8, 1); // shield generators on
        WriteFieldVarint(power, 9, 1); // shield emitters on

        var vehicle = new List<byte>();
        WriteFieldBytes(vehicle, 9, power.ToArray());
        var frame = new List<byte>();
        WriteFieldBytes(frame, 2, vehicle.ToArray());
        var response = new List<byte>();
        WriteFieldBytes(response, 3, frame.ToArray());

        var snapshot = StarCitizenTelemetryService.ParseResponse(response.ToArray());

        Assert.True(snapshot.ShieldsOnline);
    }

    [Fact]
    public void ParseResponse_RejectsTruncatedLengthDelimitedField()
    {
        Assert.Throws<InvalidDataException>(() =>
            StarCitizenTelemetryService.ParseResponse(new byte[] { 0x1A, 0x05, 0x01 }));
    }

    [Fact]
    public void ParseResponse_RejectsVarintsWiderThan64Bits()
    {
        var malformed = new byte[11];
        malformed[0] = 0x08;
        for (var i = 1; i < malformed.Length; i++) malformed[i] = 0xFF;

        Assert.Throws<InvalidDataException>(() =>
            StarCitizenTelemetryService.ParseResponse(malformed));
    }

    [Fact]
    public async Task ReadExactAsync_UsesTheConfiguredIdleTimeout()
    {
        Assert.Equal(TimeSpan.FromSeconds(3), StarCitizenTelemetryService.StreamIdleTimeout);

        using var stream = new BlockingReadStream();
        await Assert.ThrowsAsync<TimeoutException>(() =>
            StarCitizenTelemetryService.ReadExactAsync(
                stream, new byte[1], CancellationToken.None, TimeSpan.FromMilliseconds(25)));
    }

    private sealed class BlockingReadStream : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return 0;
        }
    }

    private static byte[] CreateActorResponse()
    {
        var actorState = new List<byte>();
        WriteFieldVarint(actorState, 5, 2); // actor operator mode FLIGHT

        var actor = new List<byte>();
        WriteFieldBytes(actor, 2, actorState.ToArray());

        var response = new List<byte>();
        WriteFieldBytes(response, 6, actor.ToArray());
        return response.ToArray();
    }

    private static byte[] CreateResponse()
    {
        var flightState = new List<byte>();
        WriteFieldVarint(flightState, 2, 1); // gear stowed
        WriteFieldVarint(flightState, 3, 3); // VTOL deployed

        var flight = new List<byte>();
        WriteFieldBytes(flight, 1, flightState.ToArray());

        var vehicle = new List<byte>();
        WriteFieldBytes(vehicle, 8, flight.ToArray());
        WriteFieldBytes(vehicle, 12, CreateFieldVarint(1, 1)); // NAV

        var frame = new List<byte>();
        WriteFieldBytes(frame, 2, vehicle.ToArray());

        var response = new List<byte>();
        WriteFieldBytes(response, 3, frame.ToArray());
        return response.ToArray();
    }

    private static byte[] CreateFieldVarint(int field, ulong value)
    {
        var bytes = new List<byte>();
        WriteFieldVarint(bytes, field, value);
        return bytes.ToArray();
    }

    private static void WriteFieldVarint(List<byte> output, int field, ulong value)
    {
        WriteVarint(output, ((ulong)field << 3) | 0);
        WriteVarint(output, value);
    }

    private static void WriteFieldBytes(List<byte> output, int field, byte[] value)
    {
        WriteVarint(output, ((ulong)field << 3) | 2);
        WriteVarint(output, (ulong)value.Length);
        output.AddRange(value);
    }

    private static void WriteVarint(List<byte> output, ulong value)
    {
        while (value >= 0x80)
        {
            output.Add((byte)((value & 0x7F) | 0x80));
            value >>= 7;
        }
        output.Add((byte)value);
    }
}
