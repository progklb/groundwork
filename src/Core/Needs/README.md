# Needs

Needs such as hunger, warmth or fuel that run down over time, become urgent, and do harm when they are ignored.

```csharp
static readonly NeedDefinition Food = new NeedDefinition("food", "Food", decayRate: 1f / 60f, harmRate: 0.2f);
static readonly NeedDefinition Rest = new NeedDefinition("rest", "Rest", decayRate: 1f / 20f, weight: 0.8f);

var needs = new NeedSet(new[] { Food, Rest });

health -= needs.Tick(deltaTime, need => need.Definition == Rest && asleep ? 0f : 1f);
if (needs.MostUrgent()?.Definition == Food) FindFood();
needs[Food].Satisfy(0.5f);
```

- **The game picks the unit of time**, such as seconds, hours or turns. All rates use it.
- **`Urgency`** rises slowly at first and then fast. It is a good input for [Utility AI](../UtilityAI).
- **`Wellbeing`** sums up how someone is doing, for a face or a mood.
