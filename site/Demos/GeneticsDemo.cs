using System.Runtime.InteropServices.JavaScript;
using Groundwork.Foundation;
using Groundwork.Genetics;

namespace Groundwork.Site;

/// <summary>Beetles that take after their parents.</summary>
public static partial class GeneticsDemo
{
    // Big is dominant, so two big parents can still have a small child. Few spots are dominant too.
    private static readonly GeneTemplate[] Templates =
    {
        new("hue", 0.5f, 0.35f), new("size", 0.5f, 0.3f, Inheritance.HighDominant),
        new("spots", 0.5f, 0.35f, Inheritance.LowDominant), new("legs", 0.5f, 0.3f),
    };

    private static readonly MutationSettings Mutation = new(0.08f, 0.15f);
    private static readonly Genome[] Parents = new Genome[2];
    private static Genome[] _young = Array.Empty<Genome>();
    private static Rng _rng = new(1);

    [JSExport]
    internal static void Start(int seed)
    {
        _rng = new Rng(seed);
        for (int i = 0; i < 2; i++) Parents[i] = Genome.Random(_rng, Templates);
        Breed();
    }

    [JSExport]
    internal static void Breed() => _young = Enumerable.Range(0, 8).Select(_ => Genome.Cross(Parents[0], Parents[1], _rng, Mutation)).ToArray();

    /// <summary>Makes two of the young the next parents.</summary>
    [JSExport]
    internal static void Choose(int first, int second)
    {
        (Parents[0], Parents[1]) = (_young[first], _young[second]);
        Breed();
    }

    /// <summary>Four numbers from 0 to 1 for each beetle: hue, size, spots and legs. The parents come first.</summary>
    [JSExport]
    internal static double[] Looks() => Parents.Concat(_young).SelectMany(g => Templates.Select(t => (double)g.Get(t.Key))).ToArray();
}
