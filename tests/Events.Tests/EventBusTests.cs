using Groundwork.Events;
using Xunit;

namespace Groundwork.Tests;

public class EventBusTests
{
    private interface INews { string Text { get; } }
    private class Death : INews { public string Text { get; init; } = "death"; }
    private sealed class Murder : Death { }
    private readonly record struct Scored(int Points);

    private readonly EventBus _bus = new();
    private readonly List<string> _heard = new();

    [Fact]
    public void OnlyThoseWhoAsked_HearAnEvent()
    {
        _bus.Subscribe<Scored>(e => _heard.Add("score " + e.Points));
        _bus.Subscribe<Death>(_ => _heard.Add("death"));
        _bus.Publish(new Scored(3));
        Assert.Equal(new[] { "score 3" }, _heard);
    }

    [Fact]
    public void AskingForABaseTypeOrInterface_HearsEverythingUnderIt_TheExactTypeFirst()
    {
        _bus.Subscribe<object>(_ => _heard.Add("anything"));
        _bus.Subscribe<INews>(_ => _heard.Add("news"));
        _bus.Subscribe<Death>(_ => _heard.Add("death"));
        _bus.Subscribe<Murder>(_ => _heard.Add("murder"));
        INews declaredAsNews = new Murder();
        _bus.Publish(declaredAsNews);
        Assert.Equal(new[] { "murder", "death", "anything", "news" }, _heard);
        _heard.Clear();
        _bus.Publish(new Scored(1));
        Assert.Equal(new[] { "anything" }, _heard);
    }

    [Fact]
    public void ADisposedSubscription_HearsNothingMore_EvenDuringTheSameEvent()
    {
        IDisposable? second = null;
        _bus.Subscribe<Scored>(_ => { _heard.Add("first"); second!.Dispose(); });
        second = _bus.Subscribe<Scored>(_ => _heard.Add("second"));
        _bus.Publish(new Scored(1));
        _bus.Publish(new Scored(1));
        second.Dispose();
        Assert.Equal(new[] { "first", "first" }, _heard);
    }

    [Fact]
    public void SubscribingDuringAnEvent_StartsWithTheNextOne()
    {
        _bus.SubscribeOnce<Scored>(_ => _bus.Subscribe<Scored>(e => _heard.Add("new " + e.Points)));
        _bus.Publish(new Scored(1));
        Assert.Empty(_heard);
        _bus.Publish(new Scored(2));
        Assert.Equal(new[] { "new 2" }, _heard);
    }

    [Fact]
    public void TheSameHandler_CanSubscribeTwice_AndLeaveOnce()
    {
        void Hear(Scored _) => _heard.Add("x");
        var first = _bus.Subscribe<Scored>(Hear);
        _bus.Subscribe<Scored>(Hear);
        first.Dispose();
        first.Dispose();
        _bus.Publish(new Scored(1));
        Assert.Single(_heard);
    }

    [Fact]
    public void PendingEvents_WaitTheirTurn_AndCannotLoopForever()
    {
        _bus.Subscribe<Scored>(e => { _heard.Add("score " + e.Points); _bus.PublishLater(new Scored(e.Points + 1)); });
        _bus.PublishLater(new Scored(1));
        Assert.Empty(_heard);
        _bus.DeliverPending();
        Assert.Equal(new[] { "score 1" }, _heard);
        Assert.Equal(1, _bus.PendingCount);
        _bus.DeliverPending();
        Assert.Equal(new[] { "score 1", "score 2" }, _heard);
    }

    [Fact]
    public void NoEvent_IsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => _bus.Publish<string>(null!));
        Assert.Throws<ArgumentNullException>(() => _bus.Publish<int?>(null));
    }

    [Fact]
    public void AValueEvent_IsDeliveredWithoutCreatingGarbage()
    {
        int total = 0;
        _bus.Subscribe<Scored>(e => total += e.Points);
        _bus.Publish(new Scored(1));
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) _bus.Publish(new Scored(1));
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
        Assert.Equal(1001, total);
    }
}
