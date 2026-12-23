using System.Runtime.InteropServices.JavaScript;
using Groundwork.Dice;
using Groundwork.Foundation;

namespace Groundwork.Site;

/// <summary>Rolls whatever dice are typed in.</summary>
public static partial class DiceDemo
{
    private const int MostDice = 20, MostSides = 100;
    private static readonly Rng Rng = new(Environment.TickCount);

    /// <summary>The lowest, highest and average roll, or nothing when the text makes no sense.</summary>
    [JSExport]
    internal static double[] Read(string text)
        => DiceRoll.TryParse(text, out var dice) && dice.Count is > 0 and <= MostDice && dice.Sides <= MostSides
            ? new[] { dice.Min, dice.Max, (double)dice.Average } : Array.Empty<double>();

    [JSExport]
    internal static int[] Roll(string text, int times)
    {
        var dice = DiceRoll.Parse(text);
        return Enumerable.Range(0, times).Select(_ => dice.Roll(Rng)).ToArray();
    }
}
