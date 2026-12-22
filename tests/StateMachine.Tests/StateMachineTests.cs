using Groundwork.StateMachine;
using Xunit;

namespace Groundwork.Tests;

public class StateMachineTests
{
    private enum Mode { Patrol, Chase, Search, Dead }

    private sealed class Guard { public bool SeesPlayer; public float Health = 1f; public readonly List<string> Did = new(); }

    private readonly Guard _guard = new();

    private static StateMachine<Mode, Guard> Brain()
    {
        var brain = new StateMachine<Mode, Guard>(Mode.Patrol);
        foreach (Mode mode in Enum.GetValues(typeof(Mode)))
            brain.In(mode).OnEnter(g => g.Did.Add("+" + mode)).OnUpdate((g, _) => g.Did.Add(mode.ToString())).OnExit(g => g.Did.Add("-" + mode));
        brain.In(Mode.Patrol).GoTo(Mode.Chase, g => g.SeesPlayer);
        brain.In(Mode.Chase).GoTo(Mode.Search, g => !g.SeesPlayer);
        brain.In(Mode.Search).GoTo(Mode.Chase, g => g.SeesPlayer).GoToAfter(Mode.Patrol, 5f);
        return brain.FromAny(Mode.Dead, g => g.Health <= 0f);
    }

    [Fact]
    public void AMachine_EntersUpdatesAndLeavesInOrder()
    {
        var brain = Brain();
        brain.Update(_guard, 1f);
        _guard.SeesPlayer = true;
        brain.Update(_guard, 1f);
        Assert.Equal(new[] { "+Patrol", "Patrol", "-Patrol", "+Chase", "Chase" }, _guard.Did);
    }

    [Fact]
    public void TimeInAState_CountsFromEnteringIt()
    {
        var brain = Brain();
        brain.Update(_guard, 100f);
        brain.GoTo(Mode.Search, _guard);
        brain.Update(_guard, 4f);
        Assert.Equal(Mode.Search, brain.Current);
        Assert.Equal(4f, brain.TimeInState);
        brain.Update(_guard, 1f);
        Assert.Equal(Mode.Patrol, brain.Current);
    }

    [Fact]
    public void ARuleForAnyState_GoesFirst_AndDoesNotRepeatItself()
    {
        var brain = Brain();
        brain.Update(_guard, 1f);
        (_guard.SeesPlayer, _guard.Health) = (true, 0f);
        for (int i = 0; i < 3; i++) brain.Update(_guard, 1f);
        Assert.Equal(Mode.Dead, brain.Current);
        Assert.Equal(1, _guard.Did.Count(d => d == "+Dead"));
    }

    [Fact]
    public void StatesThatSendYouToEachOther_ChangeOncePerUpdate()
    {
        var machine = new StateMachine<int, object>(0);
        machine.In(0).GoTo(1, _ => true);
        machine.In(1).GoTo(0, _ => true);
        var seen = new List<string>();
        machine.Changed += (from, to) => seen.Add($"{from}>{to}");
        machine.Update(this, 1f);
        machine.Update(this, 1f);
        Assert.Equal(new[] { "0>1", "1>0" }, seen);
    }

    [Fact]
    public void AStateThatMovesOnItself_DoesNothingMoreThatUpdate()
    {
        var machine = new StateMachine<string, Guard>("jump");
        machine.In("jump").OnUpdate((g, _) => machine.GoTo("land", g)).OnUpdate((g, _) => g.Did.Add("still jumping"));
        machine.In("land").OnEnter(g => g.Did.Add("landed"));
        machine.Update(_guard, 1f);
        Assert.Equal(new[] { "landed" }, _guard.Did);
    }

    [Fact]
    public void AMachineInsideAnother_StartsAfresh_AndStopsWithItsState()
    {
        var attack = new StateMachine<string, Guard>("aim");
        attack.In("aim").OnEnter(g => g.Did.Add("aims")).GoToAfter("fire", 2f);
        attack.In("fire").OnEnter(g => g.Did.Add("fires")).OnExit(g => g.Did.Add("lowers gun"));
        var brain = new StateMachine<Mode, Guard>(Mode.Patrol);
        brain.In(Mode.Patrol).GoTo(Mode.Chase, g => g.SeesPlayer);
        brain.In(Mode.Chase).Run(attack).GoTo(Mode.Patrol, g => !g.SeesPlayer);

        for (int round = 0; round < 2; round++)
        {
            _guard.SeesPlayer = true;
            for (int i = 0; i < 3; i++) brain.Update(_guard, 1f);
            _guard.SeesPlayer = false;
            brain.Update(_guard, 1f);
        }
        Assert.Equal(new[] { "aims", "fires", "lowers gun", "aims", "fires", "lowers gun" }, _guard.Did);
        Assert.False(attack.IsRunning);
    }

    [Fact]
    public void Stopping_LeavesTheState_AndTheNextUpdateStartsOver()
    {
        var brain = Brain();
        brain.Update(_guard, 1f);
        brain.GoTo(Mode.Search, _guard);
        brain.Stop(_guard);
        brain.Stop(_guard);
        Assert.Equal(1, _guard.Did.Count(d => d == "-Search"));
        brain.Update(_guard, 1f);
        Assert.Equal(Mode.Patrol, brain.Current);
    }

    [Fact]
    public void Resuming_CarriesOnWithoutEntering()
    {
        var brain = Brain();
        brain.Resume(Mode.Search, 4.5f);
        brain.Update(_guard, 0.1f);
        Assert.Equal(new[] { "Search" }, _guard.Did);
        brain.Update(_guard, 0.5f);
        Assert.Equal(Mode.Patrol, brain.Current);
    }

    [Fact]
    public void ChangingStateWhileLeavingOne_IsAnError()
    {
        var machine = new StateMachine<int, object>(0);
        machine.In(0).OnExit(c => machine.GoTo(2, c)).GoTo(1, _ => true);
        Assert.Throws<InvalidOperationException>(() => machine.Update(this, 1f));
    }

    [Fact]
    public void Updating_CreatesNoGarbage()
    {
        var machine = new StateMachine<int, Guard>(0).FromAny(2, g => g.Health <= 0f);
        machine.In(0).OnUpdate((_, _) => { }).GoTo(1, g => g.SeesPlayer);
        machine.Update(_guard, 1f);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) machine.Update(_guard, 1f);
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }
}
