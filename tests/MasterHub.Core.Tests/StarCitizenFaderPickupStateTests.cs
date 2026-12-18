using MasterHub.Core.StarCitizen;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenFaderPickupStateTests
{
    [Fact]
    public void FirstSampleOnlyEstablishesPickupBaseline()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(40));
        Assert.True(state.IsEngaged);
        Assert.Null(state.Observe(40));
        Assert.Equal(1, state.Observe(60));
    }

    [Fact]
    public void OffZoneDisengagesWithoutWritingZero()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(60));
        Assert.Equal(1, state.Observe(80));
        Assert.Null(state.Observe(5));
        Assert.False(state.IsEngaged);
        Assert.Null(state.Observe(0));
        Assert.Null(state.Observe(5));
    }

    [Fact]
    public void ReengagementUsesPickupAndHysteresis()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(40));
        Assert.Equal(1, state.Observe(60));
        Assert.Null(state.Observe(5));
        Assert.Null(state.Observe(7));
        Assert.False(state.IsEngaged);
        Assert.Null(state.Observe(8));
        Assert.True(state.IsEngaged);
        Assert.Null(state.Observe(8));
        Assert.Equal(1, state.Observe(18));
    }

    [Fact]
    public void SmallJitterWithinSameDetentDoesNotEmitInput()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(40));
        Assert.Null(state.Observe(41));
        Assert.Null(state.Observe(43));
        Assert.Null(state.Observe(49));
        Assert.Equal(1, state.Observe(52));
    }

    [Fact]
    public void DetentBoundaryHysteresisPreventsChatter()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(40));

        Assert.Null(state.Observe(50));
        Assert.Null(state.Observe(51));
        Assert.Equal(1, state.Observe(52));
        Assert.Null(state.Observe(50));
        Assert.Null(state.Observe(49));
        Assert.Equal(-1, state.Observe(48));
        Assert.Null(state.Observe(50));
        Assert.Null(state.Observe(51));
        Assert.Equal(1, state.Observe(52));
    }

    [Fact]
    public void MultiDetentMovementPreservesRelativeStepCount()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(20));
        Assert.Equal(2, state.Observe(60));
        Assert.Equal(-2, state.Observe(20));
    }

    [Fact]
    public void FullTravelProvidesExactlySixLevelsAndFiveTransitions()
    {
        var state = new StarCitizenFaderPickupState();
        // The OFF zone disengages the control. Re-engage at the minimum active
        // threshold to establish level 0, then verify all five transitions.
        Assert.Null(state.Observe(0));
        Assert.Null(state.Observe(8));
        Assert.Equal(1, state.Observe(20));
        Assert.Equal(1, state.Observe(40));
        Assert.Equal(1, state.Observe(60));
        Assert.Equal(1, state.Observe(80));
        Assert.Equal(1, state.Observe(100));
        Assert.Null(state.Observe(100));
    }

    [Fact]
    public void ResetRequiresANewPickupBaseline()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(40));
        Assert.Equal(1, state.Observe(60));
        state.Reset();
        Assert.False(state.IsEngaged);
        Assert.Null(state.Observe(80));
        Assert.Equal(1, state.Observe(100));
    }
}
