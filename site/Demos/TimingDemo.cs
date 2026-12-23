using System.Runtime.InteropServices.JavaScript;
using Groundwork.Sound;
using Groundwork.Timing;

namespace Groundwork.Site;

/// <summary>A drum machine that runs on game time. The drums themselves come from the Sound package.</summary>
public static partial class TimingDemo
{
    private const float Beat = 0.5f;

    private static readonly (string Name, float Every, SynthRecipe Sound)[] Drums =
    {
        ("Kick", Beat, Drum(SynthWave.Sine, 0.25f, 150f, 45f, 0.9f)),
        ("Snare", Beat * 2f, Drum(SynthWave.Noise, 0.16f, 200f, 200f, 0.35f)),
        ("Hat", Beat / 2f, Drum(SynthWave.Noise, 0.05f, 200f, 200f, 0.16f)),
        ("Marimba", Beat * 0.75f, Drum(SynthWave.Mallet, 0.5f, 523f, 523f, 0.4f)),
    };

    private static readonly Cooldown Cymbal = new(3f);
    private static readonly List<int> Hits = new();
    private static readonly IDisposable?[] Playing = new IDisposable?[Drums.Length];
    private static Scheduler _scheduler = new();

    private static SynthRecipe Drum(SynthWave wave, float seconds, float startHz, float endHz, float level) => new()
    {
        Seconds = seconds,
        Layers = { [0] = new() { Wave = wave, StartHz = startHz, EndHz = endHz, Level = level, Attack = 0.01f } },
    };

    [JSExport]
    internal static void Start()
    {
        _scheduler = new Scheduler();
        Array.Clear(Playing);
        Cymbal.Reset();
        for (int i = 0; i < Drums.Length - 1; i++) Toggle(i);
    }

    [JSExport] internal static string[] Names() => Drums.Select(d => d.Name).ToArray();
    [JSExport] internal static double[] Render(int drum) => Array.ConvertAll((drum < Drums.Length ? Drums[drum].Sound : Drum(SynthWave.Noise, 1.2f, 200f, 200f, 0.4f)).Render(), s => (double)s);
    [JSExport] internal static bool Plays(int drum) => Playing[drum] != null;

    [JSExport]
    internal static void Toggle(int drum)
    {
        if (Playing[drum] is { } job) { job.Dispose(); Playing[drum] = null; return; }
        // Joins on the beat, so that everything stays in time.
        double untilBeat = Beat - _scheduler.Now % Beat;
        Playing[drum] = _scheduler.After((float)untilBeat, () =>
        {
            Hits.Add(drum);
            Playing[drum] = _scheduler.Every(Drums[drum].Every, () => Hits.Add(drum));
        });
    }

    [JSExport] internal static bool Crash() => Cymbal.TryUse();

    /// <summary>What is left of the cymbal's cooldown, from 1 to 0.</summary>
    [JSExport] internal static double CrashLeft() => Cymbal.Remaining / Cymbal.Duration;

    /// <summary>Lets time pass for the cymbal alone, while the music is off.</summary>
    [JSExport] internal static void Cool(double seconds) => Cymbal.Update((float)seconds);

    /// <summary>Lets game time pass, and returns which drums were hit.</summary>
    [JSExport]
    internal static int[] Update(double seconds)
    {
        Hits.Clear();
        _scheduler.Update((float)seconds);
        Cymbal.Update((float)seconds);
        return Hits.ToArray();
    }
}
