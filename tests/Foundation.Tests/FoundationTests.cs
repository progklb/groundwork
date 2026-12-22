using Groundwork.Foundation;
using Xunit;

namespace Groundwork.Tests;

public class FoundationTests
{
    [Fact]
    public void Rng_SameSeed_SameSequence()
    {
        var a = new Rng(42); var b = new Rng(42);
        for (int i = 0; i < 100; i++) Assert.Equal(a.NextUInt(), b.NextUInt());
    }

    [Fact]
    public void Rng_RangeIsInclusive()
    {
        var rng = new Rng(1);
        var seen = new HashSet<int>();
        for (int i = 0; i < 1000; i++) seen.Add(rng.Range(1, 6));
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, seen.OrderBy(x => x));
    }

    [Fact]
    public void Rng_Forks_AreIndependentOfTheirParent()
    {
        var a = new Rng(5); var b = new Rng(5);
        var fork = a.Fork(1); b.Fork(1);
        for (int i = 0; i < 50; i++) fork.NextUInt();
        Assert.Equal(b.NextUInt(), a.NextUInt());
    }

    [Fact]
    public void Rng_PickWeighted_NeverPicksWhatHasNoWeight()
    {
        var rng = new Rng(9);
        for (int i = 0; i < 500; i++) Assert.Equal("b", rng.PickWeighted(new[] { "a", "b", "c" }, x => x == "b" ? 1f : 0f));
    }

    [Fact]
    public void ValueNoise_IsRepeatableAndStaysInRange()
    {
        var a = new ValueNoise(3); var b = new ValueNoise(3); var other = new ValueNoise(4);
        bool differs = false;
        for (float x = -20f; x < 20f; x += 0.37f)
        {
            float v = a.Fractal(x, x * 0.5f);
            Assert.InRange(v, 0f, 1f);
            Assert.Equal(v, b.Fractal(x, x * 0.5f));
            differs |= v != other.Fractal(x, x * 0.5f);
        }
        Assert.True(differs);
    }

    [Fact]
    public void GridPoint_WalksToItsTargetInTheStepsItPromised()
    {
        var at = new GridPoint(-3, 2); var to = new GridPoint(4, -1);
        int steps = at.StepsTo(to);
        for (int i = 0; i < steps; i++) at = at.StepTowards(to);
        Assert.Equal(to, at);
    }

    [Fact]
    public void OrderedMap_IsAlwaysWalkedInTheOrderKeysWereAdded()
    {
        var map = new OrderedMap<int, string>();
        var expected = new List<int>();
        var rng = new Rng(3);
        for (int i = 0; i < 2000; i++)
        {
            map[i] = "v" + i; expected.Add(i);
            if (expected.Count > 5 && rng.Chance(0.7f)) { int gone = rng.Pick(expected); Assert.True(map.Remove(gone)); expected.Remove(gone); }
        }
        map[expected[0]] = "changed";

        Assert.Equal(expected, map.Keys);
        Assert.Equal(expected.Count, map.Count);
        Assert.Equal("changed", map.Values.First());
        foreach (var kv in map) map.Remove(kv.Key);
        Assert.Empty(map);
        map[1] = "a";
        Assert.Throws<InvalidOperationException>(() => { foreach (var kv in map) map[kv.Key + 1] = "b"; });
    }
}
