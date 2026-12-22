using Groundwork.Foundation;
using Groundwork.UtilityAI;
using Xunit;

namespace Groundwork.Tests;

public class UtilityAITests
{
    private sealed class Agent { public float Hunger, Tired; public bool Food = true; public string? Did; }

    private static QuickAction<Agent> Do(string name, Func<Agent, float> why, ActionStatus ends = ActionStatus.Running) =>
        new QuickAction<Agent>(name, a => { a.Did = name; return ends; }).Because(name, why);

    private static UtilityBrain<Agent> EatOrSleep() => new(Do("eat", a => a.Hunger).OnlyIf("food", a => a.Food), Do("sleep", a => a.Tired));

    private static string? Next(UtilityBrain<Agent> brain, Agent agent)
    {
        brain.Interrupt();
        brain.Update(agent);
        return agent.Did;
    }

    [Fact]
    public void ABrain_DoesWhatIsMostUseful_AndChangesItsMind()
    {
        var brain = EatOrSleep();
        Assert.Equal("eat", Next(brain, new Agent { Hunger = 0.9f, Tired = 0.2f }));
        Assert.Equal("sleep", Next(brain, new Agent { Hunger = 0.1f, Tired = 0.95f }));
        Assert.Equal("sleep", Next(brain, new Agent { Hunger = 0.9f, Tired = 0.2f, Food = false }));
        Assert.Equal(new[] { "eat", "sleep" }, brain.LastScores.Select(s => s.Action));
    }

    [Fact]
    public void ABrain_WithNothingWorthDoing_DoesNothing()
    {
        var agent = new Agent();
        var brain = EatOrSleep();
        brain.Update(agent);
        Assert.Null(agent.Did);
        Assert.Null(brain.Current);
    }

    [Fact]
    public void Momentum_StopsDithering_ButNotABigChange()
    {
        var brain = EatOrSleep();
        brain.Momentum = 1.3f;
        var agent = new Agent { Hunger = 0.6f, Tired = 0.5f };
        Next(brain, agent);
        agent.Tired = 0.65f;
        Assert.Equal("eat", Next(brain, agent));
        agent.Tired = 1f;
        Assert.Equal("sleep", Next(brain, agent));
    }

    [Fact]
    public void ARunningAction_IsOnlyReconsideredEveryFewUpdates_UnlessInterrupted()
    {
        var brain = EatOrSleep();
        brain.RethinkInterval = 3;
        var agent = new Agent { Hunger = 0.9f };
        brain.Update(agent);
        (agent.Hunger, agent.Tired) = (0f, 1f);
        brain.Update(agent);
        brain.Update(agent);
        Assert.Equal("eat", agent.Did);
        brain.Update(agent);
        Assert.Equal("sleep", agent.Did);
    }

    private sealed class Diary : UtilityAction<List<string>>
    {
        private readonly ActionStatus _ends;
        public override string Name { get; }
        public Diary(string name, ActionStatus ends) { Name = name; _ends = ends; }
        public override void OnEnter(List<string> log) => log.Add(Name + " starts");
        public override ActionStatus Execute(List<string> log) { log.Add(Name); return _ends; }
        public override void OnExit(List<string> log) => log.Add(Name + " ends");
    }

    [Fact]
    public void AnAction_IsStartedAndEndedOnce()
    {
        var log = new List<string>();
        var brain = new UtilityBrain<List<string>>(new Diary("wave", ActionStatus.Succeeded), new Diary("wait", ActionStatus.Running) { Weight = 0.5f });
        brain.Update(log);
        Assert.Equal(new[] { "wave starts", "wave", "wave ends" }, log);
        Assert.Null(brain.Current);

        log.Clear();
        brain = new UtilityBrain<List<string>>(new Diary("wait", ActionStatus.Running));
        brain.Update(log);
        brain.Update(log);
        brain.Stop(log);
        brain.Stop(log);
        Assert.Equal(new[] { "wait starts", "wait", "wait", "wait ends" }, log);
    }

    [Fact]
    public void HavingManyReasons_IsNotHeldAgainstAnAction()
    {
        var agent = new Agent { Hunger = 0.8f };
        var one = Do("one", a => a.Hunger);
        var three = Do("three", a => a.Hunger).Because("again", a => a.Hunger).Because("and again", a => a.Hunger);
        Assert.Equal(0.8f, one.Score(agent), 0.001f);
        Assert.InRange(three.Score(agent), 0.6f, 0.8f); // plain multiplication would give 0.51
    }

    [Fact]
    public void AVariedChooser_MixesTheBestFew_AndNeverPicksTheRest()
    {
        var brain = new UtilityBrain<Agent>(Do("good", _ => 0.9f, ActionStatus.Succeeded), Do("nearly", _ => 0.8f, ActionStatus.Succeeded),
            Do("poor", _ => 0.3f, ActionStatus.Succeeded), Do("impossible", _ => 0f, ActionStatus.Succeeded)) { Chooser = new VariedChooser(new Rng(1)) };
        var agent = new Agent();
        var counts = Enumerable.Range(0, 1000).GroupBy(_ => { brain.Update(agent); return agent.Did!; }).ToDictionary(g => g.Key, g => g.Count());
        Assert.Equal(new[] { "good", "nearly" }, counts.Keys.OrderBy(k => k));
        Assert.True(counts["good"] > counts["nearly"]);
    }

    public static IEnumerable<object[]> Curves => new[]
    {
        ResponseCurve.Linear, ResponseCurve.InverseLinear, ResponseCurve.Quadratic, ResponseCurve.InverseQuadratic, ResponseCurve.Sigmoid,
        ResponseCurve.Threshold(0.4f), ResponseCurve.Constant(0.7f), new ResponseCurve(CurveType.Logit, 5f),
    }.Select(c => new object[] { c });

    [Theory, MemberData(nameof(Curves))]
    public void ACurve_StaysBetweenZeroAndOne_AndNeverTurnsBack(ResponseCurve curve)
    {
        var points = Enumerable.Range(-5, 21).Select(i => curve.Evaluate(i / 10f)).ToArray();
        Assert.All(points, y => Assert.InRange(y, 0f, 1f));
        var steps = points.Zip(points.Skip(1), (a, b) => b - a).ToArray();
        Assert.True(steps.All(s => s >= 0f) || steps.All(s => s <= 0f));
    }

    [Fact]
    public void Curves_HaveTheShapesTheyAreNamedFor()
    {
        Assert.Equal(0.25f, ResponseCurve.Quadratic.Evaluate(0.5f), 0.001f);
        Assert.Equal(0.5f, ResponseCurve.Sigmoid.Evaluate(0.5f), 0.001f);
        Assert.Equal(0f, ResponseCurve.Threshold(0.4f).Evaluate(0.39f));
        Assert.Equal(1f, ResponseCurve.Threshold(0.4f).Evaluate(0.4f));
        Assert.Equal(0.7f, ResponseCurve.Constant(0.7f).Evaluate(0.1f), 0.001f);
    }
}
