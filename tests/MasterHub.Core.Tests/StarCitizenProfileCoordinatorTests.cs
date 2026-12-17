using MasterHub.Core.Profiles;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenProfileCoordinatorTests
{
    [Fact]
    public void GameProfileRequestEntersGameContext_AndDesktopFallbackLeavesIt()
    {
        var coordinator = new StarCitizenProfileCoordinator();

        Assert.False(coordinator.IsStarCitizenForeground);
        Assert.Equal(StarCitizenProfileCoordinator.PersonalProfileId,
            coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.PersonalProfileId));
        Assert.True(coordinator.IsStarCitizenForeground);

        coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.DesktopProfileId);
        Assert.False(coordinator.IsStarCitizenForeground);
        Assert.False(coordinator.TryResolveInGameToggle(
            StarCitizenProfileCoordinator.PersonalProfileId,
            StarCitizenProfileCoordinator.ShipProfileId, out _));
    }

    [Fact]
    public void EncoderToggleAcceptsOnlyTheConfiguredOppositeProfile_AndOnlyInGame()
    {
        var coordinator = new StarCitizenProfileCoordinator();
        Assert.False(coordinator.TryResolveInGameToggle(
            StarCitizenProfileCoordinator.ShipProfileId,
            StarCitizenProfileCoordinator.PersonalProfileId, out _));

        coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.PersonalProfileId);

        Assert.True(coordinator.TryResolveInGameToggle(
            StarCitizenProfileCoordinator.PersonalProfileId,
            StarCitizenProfileCoordinator.ShipProfileId, out var target));
        Assert.Equal(StarCitizenProfileCoordinator.ShipProfileId, target);

        Assert.True(coordinator.TryResolveInGameToggle(
            StarCitizenProfileCoordinator.ShipProfileId,
            StarCitizenProfileCoordinator.PersonalProfileId, out target));
        Assert.Equal(StarCitizenProfileCoordinator.PersonalProfileId, target);
    }

    [Fact]
    public void ManualSelectionOfDesktopProfileEndsGameContext()
    {
        var coordinator = new StarCitizenProfileCoordinator();
        coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.PersonalProfileId);

        coordinator.RecordManualProfileSelection(StarCitizenProfileCoordinator.DesktopProfileId);

        Assert.False(coordinator.IsStarCitizenForeground);
    }

    [Fact]
    public void InvalidOrUnrelatedTargetsAreRejectedWithoutChangingContext()
    {
        var coordinator = new StarCitizenProfileCoordinator();
        coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.PersonalProfileId);

        Assert.False(coordinator.TryResolveInGameToggle(
            StarCitizenProfileCoordinator.PersonalProfileId, "unrelated-profile", out _));
        Assert.False(coordinator.TryResolveInGameToggle(
            "unrelated-profile", StarCitizenProfileCoordinator.ShipProfileId, out _));
        Assert.True(coordinator.IsStarCitizenForeground);
    }

    [Fact]
    public async Task ConcurrentToggleResolutionIsThreadSafe()
    {
        var coordinator = new StarCitizenProfileCoordinator();
        coordinator.ObserveAutomaticProfileRequest(StarCitizenProfileCoordinator.PersonalProfileId);

        var results = await Task.WhenAll(Enumerable.Range(0, 32).Select(index => Task.Run(() =>
            {
                return coordinator.TryResolveInGameToggle(
                    StarCitizenProfileCoordinator.PersonalProfileId,
                    StarCitizenProfileCoordinator.ShipProfileId, out var target) &&
                    target == StarCitizenProfileCoordinator.ShipProfileId;
            })));

        Assert.All(results, result => Assert.True(result));
    }
}
