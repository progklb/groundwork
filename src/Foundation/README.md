# Foundation

The few small things that most other packages need. It uses nothing itself.

```csharp
var rng = new Rng(42);
var loot = rng.PickWeighted(items, i => i.Rarity);
var weather = rng.Fork(1);               // its own sequence, still decided by the seed

float height = new ValueNoise(42).Fractal(x * 0.05f, y * 0.05f);
```

- `Rng`: seeded random numbers (xoshiro128**). The same seed gives the same numbers on every platform.
- `FloatRange`: a smallest and a largest value, to pick from, clamp to or check against.
- `ShuffleBag`: hands out items in a random order, each one once before any comes back.
- `ValueNoise`: smooth 2D noise.
- `GridPoint`: a whole-number position, with neighbours, distances and steps.
- `OrderedMap`: a dictionary that is always walked in the order its keys were added.
- `MathUtil`: clamping and interpolation.
