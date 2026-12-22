# Utility AI

Lets agents choose what to do by scoring how useful each action is right now. New actions slot in without touching the others,
which makes it easy to grow.

```csharp
var brain = new UtilityBrain<Wolf>(
    new QuickAction<Wolf>("hunt", w => w.Chase())
        .Because("hunger", w => w.Hunger, ResponseCurve.Quadratic)
        .OnlyIf("sees prey", w => w.Prey != null),
    new QuickAction<Wolf>("sleep", w => w.Sleep()).Because("tired", w => w.Tiredness),
    new QuickAction<Wolf>("wander", w => w.Wander(), weight: 0.1f));

brain.Update(wolf);   // every tick
```

- **Reasons** are numbers from 0 to 1, shaped by a `ResponseCurve` and multiplied together. A 0 rules the action out.
- **Bigger actions** derive from `UtilityAction<T>`, which also has hooks for starting, ending and losing interest.
- **`Momentum`** stops an agent dithering. **`Interrupt()`** makes it think again at once.
- **`Chooser`** changes how it picks. `VariedChooser` picks at random among the best few.
- **`LastScores`** shows why it did what it did.
