using MasterHub.Core.Profiles;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenRoleSelectionCoordinatorTests
{
    [Fact]
    public void ShipDefaultsToPilotSeat()
    {
        var coordinator = new StarCitizenRoleSelectionCoordinator();
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);

        Assert.Equal("pilot", coordinator.ActiveJob?.Id);
        Assert.Equal("pilot-seat", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void JobPreviewDoesNotChangeActiveRoleUntilConfirmed()
    {
        var coordinator = new StarCitizenRoleSelectionCoordinator();
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);

        var preview = coordinator.PreviewJob(1);

        Assert.Equal("copilot-systems", preview?.Id);
        Assert.Equal("pilot", coordinator.ActiveJob?.Id);
        Assert.True(coordinator.HasPendingJobPreview);
        Assert.True(coordinator.ConfirmJob());
        Assert.Equal("copilot-systems", coordinator.ActiveJob?.Id);
        Assert.Equal("copilot-station", coordinator.ActiveStation?.Id);
        Assert.False(coordinator.HasPendingJobPreview);
    }

    [Fact]
    public void ChangingJobResetsStationToTheNewJobsDefault()
    {
        var coordinator = new StarCitizenRoleSelectionCoordinator();
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);
        coordinator.PreviewJob(3);
        Assert.True(coordinator.ConfirmJob());

        Assert.Equal("turret-gunner", coordinator.ActiveJob?.Id);
        Assert.Equal("turret-1", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void StationPreviewRequiresConfirmedJobAndDoesNotCommitUntilConfirmed()
    {
        var coordinator = new StarCitizenRoleSelectionCoordinator();
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);
        coordinator.PreviewJob(3);

        Assert.Null(coordinator.PreviewStation(1));
        Assert.True(coordinator.ConfirmJob());
        Assert.Equal("turret-1", coordinator.ActiveStation?.Id);

        var preview = coordinator.PreviewStation(1);
        Assert.Equal("turret-2", preview?.Id);
        Assert.Equal("turret-1", coordinator.ActiveStation?.Id);
        Assert.True(coordinator.ConfirmStation());
        Assert.Equal("turret-2", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void SelectionIsRememberedSeparatelyForEachVehicleProfile()
    {
        var saved = new Dictionary<string, StarCitizenRoleSelectionSetting>(StringComparer.OrdinalIgnoreCase);
        var coordinator = new StarCitizenRoleSelectionCoordinator(saved);
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);
        coordinator.PreviewJob(3);
        Assert.True(coordinator.ConfirmJob());
        coordinator.PreviewStation(1);
        Assert.True(coordinator.ConfirmStation());

        coordinator.SelectVehicle(StarCitizenProfileCoordinator.GroundCombatProfileId);
        Assert.Equal("driver", coordinator.ActiveJob?.Id);
        coordinator.PreviewJob(1);
        Assert.True(coordinator.ConfirmJob());

        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);
        Assert.Equal("turret-gunner", coordinator.ActiveJob?.Id);
        Assert.Equal("turret-2", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void SelectionIsRememberedPerVehicleIdentityWithinTheSameProfile()
    {
        var saved = new Dictionary<string, StarCitizenRoleSelectionSetting>(StringComparer.OrdinalIgnoreCase);
        var coordinator = new StarCitizenRoleSelectionCoordinator(saved);

        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId, "Aegis Vanguard");
        coordinator.PreviewJob(3);
        Assert.True(coordinator.ConfirmJob());
        coordinator.PreviewStation(1);
        Assert.True(coordinator.ConfirmStation());

        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId, "Anvil Arrow");
        Assert.Equal("pilot", coordinator.ActiveJob?.Id);

        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId, "Aegis Vanguard");
        Assert.Equal("turret-gunner", coordinator.ActiveJob?.Id);
        Assert.Equal("turret-2", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void InvalidSavedJobOrStationFallsBackToVehicleDefault()
    {
        var saved = new Dictionary<string, StarCitizenRoleSelectionSetting>
        {
            [StarCitizenProfileCoordinator.ShipProfileId] = new() { JobId = "unknown", StationId = "unknown" }
        };
        var coordinator = new StarCitizenRoleSelectionCoordinator(saved);
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);

        Assert.Equal("pilot", coordinator.ActiveJob?.Id);
        Assert.Equal("pilot-seat", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void InvalidSavedStationKeepsValidJobAndUsesThatJobsDefaultStation()
    {
        var saved = new Dictionary<string, StarCitizenRoleSelectionSetting>
        {
            [StarCitizenProfileCoordinator.ShipProfileId] = new() { JobId = "turret-gunner", StationId = "missing-station" }
        };
        var coordinator = new StarCitizenRoleSelectionCoordinator(saved);
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);

        Assert.Equal("turret-gunner", coordinator.ActiveJob?.Id);
        Assert.Equal("turret-1", coordinator.ActiveStation?.Id);
    }

    [Fact]
    public void UnknownProfileHasNoRoleCatalog()
    {
        var coordinator = new StarCitizenRoleSelectionCoordinator();
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.DesktopProfileId);

        Assert.Empty(coordinator.AvailableJobs);
        Assert.Null(coordinator.ActiveJob);
        Assert.Null(coordinator.ActiveStation);
    }

    [Fact]
    public void RoleFaderCatalogMapsContinuousFunctionsToPhysicalSliders()
    {
        Assert.Equal("SHIP SPEED LIMITER", StarCitizenRoleFaderCatalog.GetFunctionLabels("pilot")[3]);
        Assert.Equal("TURRET SPEED LIMITER", StarCitizenRoleFaderCatalog.GetFunctionLabels("turret-gunner")[0]);
        Assert.Equal("SALVAGE BEAM SPACING", StarCitizenRoleFaderCatalog.GetFunctionLabels("salvage-operator", "salvage-operator")[0]);
        Assert.Equal("TURRET SPEED LIMITER", StarCitizenRoleFaderCatalog.GetFunctionLabels("salvage-operator", "salvage-remote-turret")[0]);
        Assert.Equal("TRACTOR BEAM DISTANCE", StarCitizenRoleFaderCatalog.GetFunctionLabels("cargo-operator", "tractor-beam")[0]);
        Assert.Equal("MINING LASER POWER", StarCitizenRoleFaderCatalog.GetFunctionLabels("mining-operator")[0]);
        Assert.Equal("VEHICLE SPEED", StarCitizenRoleFaderCatalog.GetFunctionLabels("driver")[0]);
        Assert.Equal("MOVEMENT SPEED", StarCitizenRoleFaderCatalog.GetFunctionLabels("power-suit-operator")[0]);
    }

    [Fact]
    public void RolesWithoutVerifiedContinuousControlsRemainUnassigned()
    {
        foreach (var job in new[] { "copilot-systems", "engineering", "electronic-warfare", "bombardier", "medical-operator" })
        {
            Assert.All(StarCitizenRoleFaderCatalog.GetFunctionLabels(job), label => Assert.True(string.IsNullOrWhiteSpace(label)));
        }
    }

    [Fact]
    public void SpecialistRolesAreMarkedForManualVehicleStationVerification()
    {
        var coordinator = new StarCitizenRoleSelectionCoordinator();
        coordinator.SelectVehicle(StarCitizenProfileCoordinator.ShipProfileId);

        Assert.False(coordinator.AvailableJobs.Single(x => x.Id == "pilot").RequiresManualVerification);
        Assert.True(coordinator.AvailableJobs.Single(x => x.Id == "turret-gunner").RequiresManualVerification);
        Assert.True(coordinator.AvailableJobs.Single(x => x.Id == "salvage-operator").RequiresManualVerification);
    }
}
