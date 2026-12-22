# State machine

For anything that is in one state at a time: a guard, a door, a menu or the game itself.

```csharp
enum Mode { Patrol, Chase, Search, Dead }

var brain = new StateMachine<Mode, Guard>(Mode.Patrol);

brain.In(Mode.Patrol)
    .OnUpdate((guard, dt) => guard.WalkRound(dt))
    .GoTo(Mode.Chase, guard => guard.SeesPlayer);

brain.In(Mode.Chase)
    .OnEnter(guard => guard.Shout())
    .OnUpdate((guard, dt) => guard.RunAtPlayer(dt))
    .GoTo(Mode.Search, guard => !guard.SeesPlayer);

brain.In(Mode.Search).GoTo(Mode.Chase, guard => guard.SeesPlayer).GoToAfter(Mode.Patrol, 5f);
brain.FromAny(Mode.Dead, guard => guard.Health <= 0);

brain.Update(guard, deltaTime);   // every frame
```

- **Bigger states** can be classes that implement `IState<T>`. Add them with `Run(state)`.
- **Machines inside machines:** `brain.In(Mode.Chase).Run(attackMachine)`. The inner one starts afresh each time.
- **One change per update,** so two states that send you to each other cannot hang the game.
- **After loading,** `Resume(state, time)` carries on without entering the state again.

When what to do depends on many reasons at once, [Utility AI](../UtilityAI) fits better.
