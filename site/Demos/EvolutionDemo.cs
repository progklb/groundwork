using System.Runtime.InteropServices.JavaScript;
using Groundwork.Evolution;
using Groundwork.Foundation;
using Groundwork.Genetics;

namespace Groundwork.Site;

/// <summary>Beetles that evolve to match the ground they live on.</summary>
public static partial class EvolutionDemo
{
    private const int Beetles = 24;

    private static readonly GeneTemplate[] Colours = { new("red", 0.5f, 0.35f), new("green", 0.5f, 0.35f), new("blue", 0.5f, 0.35f) };

    private static Evolution<Genome> _evolution = null!;

    [JSExport]
    internal static void Start(int seed)
        // No elites: they keep the score they once got, and that is wrong as soon as the ground changes.
        => _evolution = new Evolution<Genome>(new GenomeBreeder(Colours, new MutationSettings(0.15f, 0.08f)), new Rng(seed), new EvolutionSettings(Beetles, elites: 0));

    /// <summary>Breeds the next generation from those that blend in best with this colour.</summary>
    [JSExport]
    internal static void Next(double red, double green, double blue)
    {
        _evolution.ScoreAll(g => 1f - (float)Difference(g, red, green, blue));
        _evolution.NextGeneration();
    }

    [JSExport] internal static int Generation() => _evolution.Generation;

    /// <summary>How well the beetles are hidden on average, from 0 to 1.</summary>
    [JSExport]
    internal static double Hidden(double red, double green, double blue) => 1 - _evolution.Population.Average(c => Difference(c.Value, red, green, blue));

    /// <summary>Red, green and blue from 0 to 1 for each beetle.</summary>
    [JSExport]
    internal static double[] Shells() => _evolution.Population.SelectMany(c => Colours.Select(t => (double)c.Value.Get(t.Key))).ToArray();

    private static double Difference(Genome g, double red, double green, double blue)
        => (Math.Abs(g.Get("red") - red) + Math.Abs(g.Get("green") - green) + Math.Abs(g.Get("blue") - blue)) / 3;
}
