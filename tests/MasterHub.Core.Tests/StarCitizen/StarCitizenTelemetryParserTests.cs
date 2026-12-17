using System;
using System.Collections.Generic;
using System.IO;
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
