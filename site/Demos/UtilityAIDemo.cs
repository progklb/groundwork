using System.Runtime.InteropServices.JavaScript;
using Groundwork.UtilityAI;

namespace Groundwork.Site;

/// <summary>A cat that weighs up what to do.</summary>
public static partial class UtilityAIDemo
{
    private sealed class Cat { public float Hungry, Tired, Scared, Bored; }

    private static readonly Cat Tibs = new();

    private static readonly UtilityBrain<Cat> Brain = new(
        Do("Eat").Because("hungry", c => c.Hungry, ResponseCurve.Quadratic).Because("safe", c => c.Scared, ResponseCurve.InverseQuadratic),
        Do("Sleep").Because("tired", c => c.Tired, ResponseCurve.Quadratic).Because("safe", c => c.Scared, ResponseCurve.InverseLinear),
        Do("Hide").Because("scared", c => c.Scared, ResponseCurve.Sigmoid),
        Do("Play").Because("bored", c => c.Bored).Because("awake", c => c.Tired, ResponseCurve.InverseQuadratic),
        Do("Sit and stare", 0.12f)) { RethinkInterval = 1 };

    private static QuickAction<Cat> Do(string name, float weight = 1f) => new(name, _ => ActionStatus.Running, weight);

    /// <summary>Lets the cat think once, and returns the number of what it does.</summary>
    [JSExport]
    internal static int Think(double hungry, double tired, double scared, double bored)
    {
        (Tibs.Hungry, Tibs.Tired, Tibs.Scared, Tibs.Bored) = ((float)hungry, (float)tired, (float)scared, (float)bored);
        Brain.Update(Tibs);
        return Brain.Current == null ? -1 : Brain.Actions.ToList().IndexOf(Brain.Current);
    }

    [JSExport] internal static string[] Names() => Brain.Actions.Select(a => a.Name).ToArray();
    [JSExport] internal static double[] Scores() => Brain.LastScores.Select(s => (double)s.Score).ToArray();
}
