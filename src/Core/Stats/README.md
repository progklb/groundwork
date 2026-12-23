# Stats

Named stats that items, buffs and wounds can change, and meters such as health.

```csharp
enum S { Strength, Agility, Speed }

var stats = new StatSheet<S>()
    .Define(S.Strength, 10)
    .Define(S.Agility, 12)
    .Define(S.Speed, s => 2f + s.Get(S.Agility) * 0.25f, min: 0f);   // follows from agility

stats.Add(S.Strength, Modifier.Flat(3, source: sword));
stats.Add(S.Speed, Modifier.Percent(0.5f, "haste", duration: 10f));
stats.Tick(deltaTime);                                                 // haste wears off
stats.RemoveFrom(sword);                                               // the sword is put down

var health = new Meter(max: 50);
health.Emptied += Die;
health.Drain(12);
```

- **A value** is (base + flat) x (1 + percents) x multipliers.
- **`Modifiers`** lists what changes a stat and why, ready for a tooltip.
- **One modifier** can go on several stats, or be used again. Each stat counts down for itself.
- **The key** can be an enum, a string or any type of your own.
- **Time** is in any unit you like, as long as `Tick` and the durations agree.
