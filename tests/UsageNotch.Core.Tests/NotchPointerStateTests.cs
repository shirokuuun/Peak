using UsageNotch.Core;

namespace UsageNotch.Core.Tests;

public sealed class NotchPointerStateTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 5, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void HoverAloneNeverDismissesPeak()
    {
        var state = new NotchPointerState();
        state.Update(true, Now);
        Assert.False(state.IsSteppedAside);
    }

    [Fact]
    public void StayingNearPeakDoesNotRevealItEvenAfterALongTime()
    {
        var state = new NotchPointerState();
        state.StepAside();
        state.Update(true, Now);
        state.Update(true, Now.AddHours(1));
        Assert.True(state.IsSteppedAside);
    }

    [Fact]
    public void RestoreWaitStartsWhenPointerLeavesRatherThanWhenClicked()
    {
        var state = new NotchPointerState();
        state.StepAside();
        state.Update(true, Now);
        var leftAt = Now.AddMinutes(1);
        state.Update(false, leftAt);
        state.Update(false, leftAt.AddMilliseconds(2499));
        Assert.True(state.IsSteppedAside);
        state.Update(false, leftAt.AddMilliseconds(2500));
        Assert.False(state.IsSteppedAside);
    }

    [Fact]
    public void ReturningToCoveredAreaRestartsTheEntireWait()
    {
        var state = new NotchPointerState();
        state.StepAside();
        state.Update(false, Now);
        state.Update(true, Now.AddSeconds(2));
        state.Update(false, Now.AddSeconds(3));
        state.Update(false, Now.AddSeconds(5));
        Assert.True(state.IsSteppedAside);
        state.Update(false, Now.AddSeconds(5.5));
        Assert.False(state.IsSteppedAside);
    }

    [Fact]
    public void RecoveryClearsDismissalAndTheNextClickStartsFresh()
    {
        var state = new NotchPointerState();
        state.StepAside();
        state.Update(false, Now);
        state.Reset();
        Assert.False(state.IsSteppedAside);
        state.StepAside();
        state.Update(false, Now.AddSeconds(10));
        Assert.True(state.IsSteppedAside);
        state.Update(false, Now.AddSeconds(12.5));
        Assert.False(state.IsSteppedAside);
    }
}
