using Groundwork.Timing;
using Xunit;

namespace Groundwork.Tests;

public class TimingTests
{
    private readonly List<string> _ran = new();

    [Fact]
    public void ATimer_FinishesOnce()
    {
        var timer = new Groundwork.Timing.Timer(2f);
        Assert.Equal(0, timer.Update(1f));
        Assert.Equal(0.5f, timer.Progress);
        Assert.Equal(1, timer.Update(5f));
        Assert.True(timer.IsDone);
        Assert.Equal(0f, timer.Remaining);
        Assert.Equal(0, timer.Update(5f)); // the old one in utilities-unity finished again on every update
        timer.Restart();
        Assert.Equal(1, timer.Update(2f));
    }

    [Fact]
    public void ARepeatingTimer_MissesNothing_AndKeepsTheRest()
    {
        var timer = new Groundwork.Timing.Timer(1f, repeats: true);
        Assert.Equal(3, timer.Update(3.25f));
        Assert.Equal(0.25f, timer.Elapsed, 0.001f);
        Assert.Equal(1, timer.Update(0.75f));
        Assert.False(timer.IsDone);
    }

    [Fact]
    public void ACooldown_IsReadyAtFirst_AndAgainAfterItsTime()
    {
        var dash = new Cooldown(2f);
        Assert.True(dash.TryUse());
        Assert.False(dash.TryUse());
        dash.Update(1.5f);
        Assert.Equal(0.5f, dash.Remaining);
        Assert.False(dash.IsReady);
        dash.Update(1f);
        Assert.True(dash.TryUse());
        dash.Reset();
        Assert.True(dash.IsReady);
    }

    [Fact]
    public void AScheduler_RunsThingsInOrder_EvenInOneLongStep()
    {
        var s = new Scheduler();
        s.After(2f, () => _ran.Add("two"));
        s.After(1f, () => _ran.Add("one"));
        s.After(2f, () => _ran.Add("also two"));
        s.Every(0.75f, () => _ran.Add("tick"));
        s.Update(0.5f);
        Assert.Empty(_ran);
        s.Update(1.6f);
        Assert.Equal(new[] { "tick", "one", "tick", "two", "also two" }, _ran);
        Assert.Equal(1, s.Count);
    }

    [Fact]
    public void WhatAJobSchedules_IsOnTime()
    {
        var s = new Scheduler();
        s.After(1f, () => s.After(1f, () => _ran.Add($"at {s.Now}")));
        s.Update(1.9f);
        Assert.Empty(_ran);
        s.Update(10f);
        Assert.Equal(new[] { "at 2" }, _ran);
        Assert.Equal(11.9, s.Now, 0.001);
    }

    [Fact]
    public void ADisposedJob_DoesNotRun_EvenWhenItStopsItself()
    {
        var s = new Scheduler();
        s.After(1f, () => _ran.Add("never")).Dispose();
        IDisposable? repeat = null;
        repeat = s.Every(1f, () => { _ran.Add("x"); if (_ran.Count == 2) repeat!.Dispose(); });
        s.Update(10f);
        Assert.Equal(new[] { "x", "x" }, _ran);
        Assert.Equal(0, s.Count);
    }

    [Fact]
    public void FixedSteps_AddUpToTheTimeThatPassed()
    {
        var step = new FixedStep(10f);
        int steps = 0;
        for (int i = 0; i < 100; i++) steps += step.Update(0.033f);
        Assert.InRange(steps, 32, 33);
        Assert.InRange(step.Progress, 0f, 1f);
    }

    [Fact]
    public void AFreeze_DoesNotCauseALongCatchUp()
    {
        var step = new FixedStep(10f, maxSteps: 3);
        Assert.InRange(step.Update(60f), 2, 3);
        Assert.Equal(0, step.Update(0.01f));
    }

    [Fact]
    public void ImpossibleTimes_AreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Groundwork.Timing.Timer(0f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Cooldown(-1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Scheduler().Every(0f, () => { }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Scheduler().After(-1f, () => { }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FixedStep(0f));
    }
}
