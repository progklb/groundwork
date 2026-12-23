using System.Runtime.InteropServices.JavaScript;
using Groundwork.Events;

namespace Groundwork.Site;

/// <summary>A switchboard that shows who hears what.</summary>
public static partial class EventsDemo
{
    private interface IBattleNews { }
    private readonly struct GoblinFell : IBattleNews { }
    private readonly struct DragonWoke : IBattleNews { }
    private readonly struct DoorOpened { }

    private static readonly EventBus Bus = new();
    private static readonly List<string> Heard = new();

    private static readonly (string Name, Func<Action, IDisposable> Join)[] Listeners =
    {
        ("Score", hear => Bus.Subscribe<GoblinFell>(_ => hear())),
        ("Creaky hinge", hear => Bus.Subscribe<DoorOpened>(_ => hear())),
        ("War drums", hear => Bus.Subscribe<IBattleNews>(_ => hear())),
        ("Diary", hear => Bus.Subscribe<object>(_ => hear())),
    };

    private static readonly IDisposable?[] Subscriptions = Listeners.Select(l => (IDisposable?)Listen(l)).ToArray();

    private static IDisposable Listen((string Name, Func<Action, IDisposable> Join) listener) => listener.Join(() => Heard.Add(listener.Name));

    [JSExport] internal static string[] Names() => Listeners.Select(l => l.Name).ToArray();

    /// <summary>Starts or stops one listener, and returns whether it listens now.</summary>
    [JSExport]
    internal static bool Toggle(int listener)
    {
        if (Subscriptions[listener] is { } subscription) { subscription.Dispose(); Subscriptions[listener] = null; }
        else Subscriptions[listener] = Listen(Listeners[listener]);
        return Subscriptions[listener] != null;
    }

    [JSExport] internal static bool Listens(int listener) => Subscriptions[listener] != null;

    /// <summary>Makes something happen, and returns who heard it, in order.</summary>
    [JSExport]
    internal static string[] Publish(int what)
    {
        Heard.Clear();
        if (what == 0) Bus.Publish(new GoblinFell());
        else if (what == 1) Bus.Publish(new DragonWoke());
        else Bus.Publish(new DoorOpened());
        return Heard.ToArray();
    }
}
