using Groundwork.Foundation;
using Xunit;

namespace Groundwork.Tests;

public class FloatRangeTests
{
    private readonly FloatRange _range = new(2f, 6f);

    [Fact]
    public void ItKnows_ItsLengthMiddleAndEnds()
    {
        Assert.Equal(4f, _range.Length);
        Assert.Equal(4f, _range.Middle);
        Assert.Equal(3f, _range.At(0.25f));
        Assert.True(_range.Contains(2f) && _range.Contains(6f));
        Assert.False(_range.Contains(1.99f) || _range.Contains(6.01f));
    }

    [Fact]
    public void AValueOutside_IsBroughtToTheNearestEnd()
    {
        Assert.Equal(2f, _range.Clamp(-1f));
        Assert.Equal(6f, _range.Clamp(9f));
        Assert.Equal(5f, _range.Clamp(5f));
    }

    [Fact]
    public void Picks_StayInside_AndReachMostOfIt()
    {
        var rng = new Rng(3);
        var picks = Enumerable.Range(0, 1000).Select(_ => _range.Pick(rng)).ToArray();
        Assert.All(picks, p => Assert.True(_range.Contains(p)));
        Assert.True(picks.Min() < 2.1f && picks.Max() > 5.9f);
    }

    [Fact]
    public void ARangeThatEndsBeforeItStarts_IsRejected() => Assert.Throws<ArgumentException>(() => new FloatRange(2f, 1f));
}
