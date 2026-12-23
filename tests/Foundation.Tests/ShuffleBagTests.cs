using Groundwork.Foundation;
using Xunit;

namespace Groundwork.Tests;

public class ShuffleBagTests
{
    [Fact]
    public void EveryRound_UsesEachItemOnce_AndNeverRepeatsTheLastOne()
    {
        var bag = new ShuffleBag<int>(Enumerable.Range(0, 4), new Rng(1));
        int last = -1;
        for (int round = 0; round < 500; round++)
        {
            var items = Enumerable.Range(0, 4).Select(_ => bag.Next()).ToArray();
            Assert.Equal(new[] { 0, 1, 2, 3 }, items.OrderBy(i => i));
            Assert.NotEqual(last, items[0]);
            last = items[3];
        }
    }

    [Fact]
    public void OneItem_KeepsComingBack_AndNoneIsRejected()
    {
        var bag = new ShuffleBag<string>(new[] { "step" }, new Rng(1));
        Assert.Equal("step", bag.Next());
        Assert.Equal("step", bag.Next());
        Assert.Throws<ArgumentException>(() => new ShuffleBag<string>(Array.Empty<string>(), new Rng(1)));
    }
}
