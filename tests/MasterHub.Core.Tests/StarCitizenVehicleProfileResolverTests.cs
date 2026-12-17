using System;
using System.Collections.Generic;
using MasterHub.Core.Profiles;
using MasterHub.Core.StarCitizen;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenVehicleProfileResolverTests
{
    private static ProfileModel Vehicle(string id, params string[] aliases) =>
        new() { Id = id, StarCitizenVehicleMatch = new List<string>(aliases) };

    private static StarCitizenTelemetrySnapshot Live(string? name, string? vehicleClass = null) =>
        new(StarCitizenTelemetryStatus.Live, DateTimeOffset.UtcNow, ShipName: name, ShipClass: vehicleClass);

    [Theory]
    [InlineData("RSI Ursa", "ground-rover")]
    [InlineData("Tumbril Cyclone RN", "ground-rover")]
    [InlineData("Greycat MTC", "ground-rover")]
    [InlineData("Greycat ROC-DS", "industrial-mining")]
    [InlineData("Argo ATLS GEO", "industrial-mining")]
    [InlineData("R.A.P.T.O.R.", "industrial-mining")]
    [InlineData("Tumbril Cyclone RC", "racing-vehicle")]
    [InlineData("Argo G12r", "racing-vehicle")]
    [InlineData("Mirai Pulse LX", "racing-vehicle")]
    [InlineData("Tumbril Cyclone MT", "ground-combat")]
    [InlineData("Tumbril Storm AA", "ground-combat")]
    [InlineData("Anvil Atlas", "ground-combat")]
    [InlineData("Argo G12a", "ground-combat")]
    [InlineData("Greycat MDC", "ground-combat")]
    [InlineData("Anvil Ballista Dunestalker", "ground-combat")]
    [InlineData("RSI Ursa Medivac Wikelo Special", "medical-ground")]
    [InlineData("Argo ATLS GEO IKTI", "power-suit")]
    [InlineData("Argo ATLS IKTI RAD", "power-suit")]
    [InlineData("Argo ATLS IKTI Akuma", "power-suit")]
    [InlineData("Drake Dragonfly Black", "racing-vehicle")]
    [InlineData("Drake Dragonfly Star Kitten", "racing-vehicle")]
    [InlineData("Drake Dragonfly Yellowjacket", "racing-vehicle")]
    [InlineData("Origin X1 Force", "speeder-bike")]
    [InlineData("Tumbril Ranger CV", "speeder-bike")]
    [InlineData("Drake Mule", "cargo-logistics")]
    [InlineData("Argo CSV-FM", "cargo-logistics")]
    [InlineData("Argo ATLS", "cargo-logistics")]
    [InlineData("Greycat MFC", "cargo-logistics")]
    public void RecognizedVehicleIdentitySelectsMostSpecificProfile(string vehicleName, string expectedProfile)
    {
        var profiles = new[]
        {
            Vehicle("ground-rover", "ursa", "ursa fortuna", "lynx", "cyclone", "cyclone rn", "ptv", "stv", "spartan", "utv", "auxilia", "little guy", "g12", "pelican", "mtc"),
            Vehicle("speeder-bike", "dragonfly", "nox", "nox kue", "hoverquad", "pulse", "x1", "x1 force", "ranger cv"),
            Vehicle("racing-vehicle", "cyclone rc", "ranger rc", "pulse lx", "x1 velocity", "g12r", "dragonfly black", "dragonfly star kitten", "dragonfly yellowjacket"),
            Vehicle("industrial-mining", "roc", "roc-ds", "atls geo", "harvester", "raptor"),
            Vehicle("cargo-logistics", "mule", "csv-sm", "csv-fm", "atls", "mfc"),
            Vehicle("ground-combat", "atlas", "ballista", "ballista dunestalker", "ballista snowblind", "centurion", "cyclone aa", "cyclone mt", "cyclone tr", "nova", "storm", "storm aa", "mdc", "g12a", "ranger tr"),
            Vehicle("medical-ground", "ursa medivac", "ursa medivac wikelo special"),
            Vehicle("power-suit", "atls ikti", "atls geo ikti", "atls ikti akuma", "atls ikti rad", "akuma")
        };
        var coordinator = new StarCitizenProfileCoordinator();

        Assert.True(coordinator.TryResolveVehicleProfile(Live(vehicleName), profiles, out var actual));
        Assert.Equal(expectedProfile, actual);
    }

    [Fact]
    public void UnknownVehicleUsesShipBaselineAndUnavailableTelemetryNeverGuesses()
    {
        var profiles = new[] { Vehicle("ground-rover", "ursa", "cyclone"), Vehicle("racing-vehicle", "cyclone rc", "dragonfly black") };
        var coordinator = new StarCitizenProfileCoordinator();

        Assert.True(coordinator.TryResolveVehicleProfile(Live("Unknown Experimental Vehicle"), profiles, out var unknownFallback));
        Assert.Equal(StarCitizenProfileCoordinator.ShipProfileId, unknownFallback);
        Assert.True(coordinator.TryResolveVehicleProfile(Live("Mule", "Cutlass Black"), profiles, out var baseline),
            "An identified but unclassified canonical vehicle class should return to Ship Controls.");
        Assert.Equal(StarCitizenProfileCoordinator.ShipProfileId, baseline);
        Assert.True(coordinator.TryResolveVehicleProfile(Live("Mule"), profiles, out var nameFallback),
            "An identified display name without a canonical class should return to the Ship Controls baseline.");
        Assert.Equal(StarCitizenProfileCoordinator.ShipProfileId, nameFallback);
        Assert.True(coordinator.TryResolveVehicleProfile(Live("My Custom Name", "Tumbril Cyclone RC"), profiles, out var racing));
        Assert.Equal("racing-vehicle", racing);
        Assert.False(coordinator.TryResolveVehicleProfile(
            StarCitizenTelemetrySnapshot.Unavailable("LOCAL API OFFLINE"), profiles, out _));
        Assert.False(coordinator.TryResolveVehicleProfile(Live(null), profiles, out _));
    }

    [Fact]
    public void SelectorIncludesShipPersonalAndEveryVehicleClassInStableOrder()
    {
        Assert.Equal(10, StarCitizenProfileCoordinator.SelectableProfileIds.Count);
        Assert.Equal(StarCitizenProfileCoordinator.ShipProfileId, StarCitizenProfileCoordinator.SelectableProfileIds[0]);
        Assert.Equal(StarCitizenProfileCoordinator.PersonalProfileId, StarCitizenProfileCoordinator.SelectableProfileIds[1]);
        Assert.Contains(StarCitizenProfileCoordinator.GroundRoverProfileId, StarCitizenProfileCoordinator.SelectableProfileIds);
        Assert.Contains(StarCitizenProfileCoordinator.PowerSuitProfileId, StarCitizenProfileCoordinator.SelectableProfileIds);
    }

    [Fact]
    public void ManualSelectionOfAnyStarCitizenProfileKeepsGameContext()
    {
        var coordinator = new StarCitizenProfileCoordinator();
        coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.PersonalProfileId);

        coordinator.RecordManualProfileSelection(StarCitizenProfileCoordinator.GroundCombatProfileId);

        Assert.True(coordinator.IsStarCitizenForeground);
        coordinator.RecordManualProfileSelection(StarCitizenProfileCoordinator.DesktopProfileId);
        Assert.False(coordinator.IsStarCitizenForeground);
    }
}
