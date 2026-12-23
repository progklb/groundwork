using System.Runtime.InteropServices.JavaScript;
using Groundwork.Needs;

namespace Groundwork.Site;

/// <summary>A mole to look after.</summary>
public static partial class NeedsDemo
{
    private static readonly NeedDefinition[] Kinds =
    {
        new("food", "Food", decayRate: 1f / 26f, criticalThreshold: 0.15f, harmRate: 1f),
        new("warmth", "Warmth", decayRate: 1f / 38f, criticalThreshold: 0.15f, harmRate: 1f),
        new("company", "Company", decayRate: 1f / 55f, criticalThreshold: 0.1f, weight: 0.6f),
    };

    private static NeedSet _needs = new();

    [JSExport]
    internal static void Start()
    {
        _needs = new NeedSet(Kinds);
        for (int i = 0; i < Kinds.Length; i++) _needs[Kinds[i]].Set(0.75f - i * 0.17f);
    }

    [JSExport] internal static string[] Names() => Kinds.Select(k => k.DisplayName).ToArray();

    [JSExport] internal static void Give(int kind) => _needs[Kinds[kind]].Satisfy(0.35f);

    /// <summary>Lets time pass. Returns the wellbeing, whether it is being harmed, the most urgent need, and then the satisfaction and urgency of each.</summary>
    [JSExport]
    internal static double[] Tick(double seconds)
    {
        float harm = _needs.Tick((float)seconds);
        var state = new List<double> { _needs.Wellbeing, harm > 0f ? 1 : 0, Array.IndexOf(Kinds, _needs.MostUrgent()!.Definition) };
        foreach (var need in _needs) { state.Add(need.Satisfaction); state.Add(need.Urgency); }
        return state.ToArray();
    }
}
