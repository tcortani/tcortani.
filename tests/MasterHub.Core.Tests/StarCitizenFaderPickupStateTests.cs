using MasterHub.Core.StarCitizen;

namespace MasterHub.Core.Tests;

public sealed class StarCitizenFaderPickupStateTests
{
    [Fact]
    public void FirstSampleOnlyEstablishesPickupBaseline()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(50));
        Assert.True(state.IsEngaged);
        Assert.Null(state.Observe(50));
        Assert.Equal(1, state.Observe(60));
    }

    [Fact]
    public void OffZoneDisengagesWithoutWritingZero()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(60));
        Assert.Equal(1, state.Observe(70));
        Assert.Null(state.Observe(5));
        Assert.False(state.IsEngaged);
        Assert.Null(state.Observe(0));
        Assert.Null(state.Observe(5));
    }

    [Fact]
    public void ReengagementUsesPickupAndHysteresis()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(50));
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
        Assert.Null(state.Observe(50));
        Assert.Null(state.Observe(51));
        Assert.Null(state.Observe(53));
        Assert.Null(state.Observe(54));
        Assert.Equal(1, state.Observe(60));
    }

    [Fact]
    public void DetentBoundaryHysteresisPreventsChatter()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(50));

        Assert.Null(state.Observe(55));
        Assert.Null(state.Observe(56));
        Assert.Equal(1, state.Observe(57));
        Assert.Null(state.Observe(55));
        Assert.Null(state.Observe(54));
        Assert.Equal(-1, state.Observe(53));
        Assert.Null(state.Observe(55));
        Assert.Null(state.Observe(56));
        Assert.Equal(1, state.Observe(57));
    }

    [Fact]
    public void MultiDetentMovementPreservesRelativeStepCount()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(20));
        Assert.Equal(4, state.Observe(60));
        Assert.Equal(-2, state.Observe(40));
    }

    [Fact]
    public void ResetRequiresANewPickupBaseline()
    {
        var state = new StarCitizenFaderPickupState();
        Assert.Null(state.Observe(40));
        Assert.Equal(1, state.Observe(50));
        state.Reset();
        Assert.False(state.IsEngaged);
        Assert.Null(state.Observe(90));
        Assert.Equal(1, state.Observe(100));
    }
}
