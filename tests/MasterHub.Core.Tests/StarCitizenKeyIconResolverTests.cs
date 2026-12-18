using System;
using MasterHub.Core.StarCitizen;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenKeyIconResolverTests
{
    private static StarCitizenTelemetrySnapshot Live(bool? gear = null, bool? vtol = null) =>
        new(StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow, GearDeployed: gear, VtolDeployed: vtol);

    [Theory]
    [InlineData(true, "lucide:plane-landing")]
    [InlineData(false, "lucide:plane-takeoff")]
    public void Landing_UsesOnlyDetectedGearState(bool deployed, string expected)
    {
        Assert.Equal(expected, StarCitizenKeyIconResolver.Resolve("LANDING", Live(gear: deployed)));
    }

    [Theory]
    [InlineData(true, "lucide:plane-takeoff")]
    [InlineData(false, "lucide:plane")]
    public void Vtol_UsesOnlyDetectedVtolState(bool deployed, string expected)
    {
        Assert.Equal(expected, StarCitizenKeyIconResolver.Resolve("VTOL", Live(vtol: deployed)));
    }

    [Theory]
    [InlineData("NAV MODE", "NAV", "lucide:navigation")]
    [InlineData("NAV MODE", "SCM", "lucide:crosshair")]
    [InlineData("ENGINES", "ON", "lucide:gauge")]
    [InlineData("ENGINES", "OFF", "lucide:power")]
    [InlineData("SHIELDS", "ON", "lucide:shield-check")]
    [InlineData("SHIELDS", "OFF", "lucide:shield-off")]
    public void DynamicShipControls_ResolveOnlyKnownLiveStates(string label, string state, string expected)
    {
        var snapshot = label switch
        {
            "NAV MODE" => new StarCitizenTelemetrySnapshot(StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow, MasterMode: state),
            "ENGINES" => new StarCitizenTelemetrySnapshot(StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow, EnginesOnline: state == "ON"),
            _ => new StarCitizenTelemetrySnapshot(StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow, ShieldsOnline: state == "ON")
        };
        Assert.Equal(expected, StarCitizenKeyIconResolver.Resolve(label, snapshot));
    }


    [Theory]
    [InlineData("N", "LANDING")]
    [InlineData("K", "VTOL")]
    [InlineData("B", "NAV MODE")]
    [InlineData("I", "ENGINES")]
    [InlineData("O", "SHIELDS")]
    public void TelemetryImages_RestoreOnlyTheMatchingEmbeddedArtworkLabel(string hotkey, string expectedLabel)
    {
        Assert.Equal(expectedLabel, StarCitizenKeyIconResolver.ResolveTelemetryOverrideLabel(true, null, hotkey));
    }

    [Theory]
    [InlineData(false, null, "N")]
    [InlineData(false, "", "K")]
    [InlineData(true, null, "F1")]
    [InlineData(true, null, "L")]
    public void StaticArtworkAndUnsupportedTelemetryKeys_DoNotGainLabels(bool telemetryActive, string? subtitle, string hotkey)
    {
        Assert.Null(StarCitizenKeyIconResolver.ResolveTelemetryOverrideLabel(telemetryActive, subtitle, hotkey));
    }

    [Fact]
    public void TelemetryOverride_PreservesAnExistingConfiguredSubtitle()
    {
        Assert.Equal("CUSTOM LABEL", StarCitizenKeyIconResolver.ResolveTelemetryOverrideLabel(true, "CUSTOM LABEL", "N"));
    }

    [Theory]
    [InlineData("N", "LANDING")]
    [InlineData("K", "VTOL")]
    [InlineData("B", "NAV MODE")]
    [InlineData("I", "ENGINES")]
    [InlineData("O", "SHIELDS")]
    public void TelemetryIconOverride_RestoresTheMatchingVisibleControlLabel(string hotkey, string expectedLabel)
    {
        Assert.Equal(expectedLabel, StarCitizenKeyIconResolver.ResolveControlLabel(hotkey));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("F1")]
    [InlineData("L")]
    public void UnsupportedHotkeys_DoNotGainTelemetryLabels(string? hotkey)
    {
        Assert.Null(StarCitizenKeyIconResolver.ResolveControlLabel(hotkey));
    }

    [Theory]
    [InlineData("LANDING", "N")]
    [InlineData("VTOL", "K")]
    [InlineData("NAV MODE", "B")]
    [InlineData("ENGINES", "I")]
    [InlineData("SHIELDS", "O")]
    public void ArtworkBackedShipKeys_AreFoundWithoutSubtitleOverlays(string label, string hotkey)
    {
        Assert.True(StarCitizenKeyIconResolver.MatchesControlLabel(label, "", hotkey));
        Assert.False(StarCitizenKeyIconResolver.MatchesControlLabel("PRIMARY", "", hotkey));
    }

    [Fact]
    public void ExistingSubtitleLabels_RemainThePreferredMatch()
    {
        Assert.True(StarCitizenKeyIconResolver.MatchesControlLabel("LANDING", "landing", "N"));
        Assert.False(StarCitizenKeyIconResolver.MatchesControlLabel("VTOL", "LANDING", "K"));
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
