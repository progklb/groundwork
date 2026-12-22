# Evolution

A genetic algorithm. Say how to breed something and how good each one is, and it gets better at it.

```csharp
var genes = new[] { new GeneTemplate("legs"), new GeneTemplate("weight") };
var evolution = new Evolution<Genome>(new GenomeBreeder(genes), new Rng(seed));

var best = evolution.Run(genome => DistanceWalked(genome), generations: 50);
```

- **To score in the game itself,** give each candidate a score when its life ends, and then call `NextGeneration()`:

  ```csharp
  foreach (var candidate in evolution.Population) Spawn(candidate.Value, onDeath: age => candidate.GiveScore(age));
  ```

- **To evolve something other than genomes,** such as levels or tunes, implement `IBreeder<T>`.
- **`EvolutionSettings`** decides how strict the selection is, and how much variety stays.

For creatures that simply have children, [Genetics](../../Core/Genetics) alone is enough.
