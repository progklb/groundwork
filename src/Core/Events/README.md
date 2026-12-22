# Events

Lets parts of a game tell each other what happened without knowing each other. The fight publishes "someone died", and the score,
the sound and the quest log each react in their own way.

```csharp
readonly struct Died { public readonly string Name; public Died(string name) { Name = name; } }

var events = new EventBus();
var subscription = events.Subscribe<Died>(e => hud.Say($"{e.Name} has fallen."));

events.Publish(new Died("Bram"));
subscription.Dispose();              // stop listening
```

- **An event can be of any type.** Small structs are cheapest.
- **Base types and interfaces work too.** `Subscribe<IQuestEvent>` hears every quest event, and `Subscribe<object>` hears everything.
- **`PublishLater` and `DeliverPending`** hold events back until a safe moment, such as the end of a turn.
- **Make one bus for each game or level** and pass it in. There is no shared global one, so tests and restarts stay clean.
