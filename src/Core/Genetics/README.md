# Genetics

Genes that are inherited, blended and mutated. It is for games where children take after their parents, or where a population
changes over time.

```csharp
var templates = new[] { new GeneTemplate("size", mean: 0.6f), new GeneTemplate("speed", mode: Inheritance.HighDominant) };
var rng = new Rng(seed);

var mother = Genome.Random(rng, templates);
var father = Genome.Random(rng, templates);
var child = Genome.Cross(mother, father, rng);

float metres = child.Get("size", min: 0.5f, max: 3f);
```

- **Two alleles for each gene**, so a trait can skip a generation. `Inheritance` decides which one shows.
- **`Cross`** makes a child of two parents, and **`Divide`** a child of one. Both take `MutationSettings`.
- **`GenePool`** measures what is typical of a population, and **`DistanceTo`** how far apart two individuals are.
- **The same seed always gives the same children.**

To evolve towards a goal, use [Evolution](../../Systems/Evolution).
