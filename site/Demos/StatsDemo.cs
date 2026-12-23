using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using Groundwork.Stats;

namespace Groundwork.Site;

/// <summary>A hero to dress up.</summary>
public static partial class StatsDemo
{
    private enum S { Strength, Agility, Speed, Damage }

    private static readonly (string Name, (S Stat, Func<Modifier> Make)[] Effects)[] Gear =
    {
        ("Iron sword", new (S, Func<Modifier>)[] { (S.Damage, () => Modifier.Flat(6, "Iron sword")), (S.Agility, () => Modifier.Flat(-1, "Iron sword")) }),
        ("Swift boots", new (S, Func<Modifier>)[] { (S.Speed, () => Modifier.Percent(0.3f, "Swift boots")) }),
        ("Giant's belt", new (S, Func<Modifier>)[] { (S.Strength, () => Modifier.Flat(8, "Giant's belt")) }),
        ("Frog curse", new (S, Func<Modifier>)[] { (S.Damage, () => Modifier.Multiplier(0.5f, "Frog curse")), (S.Agility, () => Modifier.Flat(5, "Frog curse")) }),
    };

    private const float PotionTime = 8f;

    private static StatSheet<S> _sheet = new();
    private static Meter _health = new(40f);

    [JSExport]
    internal static void Start()
    {
        _sheet = new StatSheet<S>()
            .Define(S.Strength, 10)
            .Define(S.Agility, 12)
            .Define(S.Speed, s => 2f + s.Get(S.Agility) * 0.25f, min: 0f)
            .Define(S.Damage, s => s.Get(S.Strength) * 0.5f, min: 0f);
        _health = new Meter(40f, 29f);
    }

    [JSExport] internal static string[] Names() => Gear.Select(g => g.Name).ToArray();

    [JSExport]
    internal static void Wear(int item, bool on)
    {
        _sheet.RemoveFrom(Gear[item].Name);
        if (on) foreach (var (stat, make) in Gear[item].Effects) _sheet.Add(stat, make());
    }

    /// <summary>Doubles strength for a while. Another one starts the time again.</summary>
    [JSExport]
    internal static void Drink()
    {
        _sheet.RemoveFrom("Potion");
        _sheet.Add(S.Strength, Modifier.Percent(1f, "Potion", PotionTime));
    }

    [JSExport] internal static void Hurt() => _health.Drain(7f);
    [JSExport] internal static void Heal() => _health.Refill(5f);
    [JSExport] internal static double[] Health() => new double[] { _health.Current, _health.Max };

    /// <summary>For each stat its name, its value and what changes it, separated by a bar.</summary>
    [JSExport]
    internal static string[] Tick(double seconds)
    {
        _sheet.Tick((float)seconds);
        return _sheet.Keys.Select(k => string.Join("|", new[] { k.ToString(), _sheet.Get(k).ToString("0.#", CultureInfo.InvariantCulture) }
            .Concat(_sheet[k].Modifiers.Select(m => m.ToString())))).ToArray();
    }
}
