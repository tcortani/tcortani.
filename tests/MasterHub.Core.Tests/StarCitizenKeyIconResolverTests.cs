using System;
using MasterHub.Core.StarCitizen;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenKeyIconResolverTests
{
    private static StarCitizenTelemetrySnapshot Live(bool? gear = null, bool? vtol = null) =>
        new(StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow, GearDeployed: gear, VtolDeployed: vtol);

    [Theory]
    [InlineData(true, "lucide:plane-landing")]
    [InlineData(false, "lucide:plane")]
    public void Landing_UsesOnlyDetectedGearState(bool deployed, string expected)
    {
        Assert.Equal(expected, StarCitizenKeyIconResolver.Resolve("LANDING", Live(gear: deployed)));
    }

    [Theory]
    [InlineData(true, "lucide:plane-landing")]
    [InlineData(false, "lucide:plane")]
    public void Vtol_UsesOnlyDetectedVtolState(bool deployed, string expected)
    {
        Assert.Equal(expected, StarCitizenKeyIconResolver.Resolve("VTOL", Live(vtol: deployed)));
    }

    [Fact]
    public void UnknownOrUnavailableTelemetry_DoesNotOverrideProfileIcon()
    {
        Assert.Null(StarCitizenKeyIconResolver.Resolve("LANDING", Live()));
        Assert.Null(StarCitizenKeyIconResolver.Resolve("VTOL",
            StarCitizenTelemetrySnapshot.Unavailable("LOCAL API OFFLINE")));
    }

    [Fact]
    public void UnsupportedControls_AreNeverOverridden()
    {
        Assert.Null(StarCitizenKeyIconResolver.Resolve("PRIMARY", Live(gear: true, vtol: true)));
        Assert.Null(StarCitizenKeyIconResolver.Resolve("LIGHTS", Live(gear: true, vtol: true)));
    }
}
