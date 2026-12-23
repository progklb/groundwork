using System.Runtime.InteropServices.JavaScript;
using Groundwork.Sound;

namespace Groundwork.Site;

/// <summary>Renders the sound that the sliders describe.</summary>
public static partial class SoundDemo
{
    [JSExport]
    internal static double[] Render(int wave, int envelope, double seconds, double startHz, double endHz, double wobble)
        => Array.ConvertAll(Recipe(wave, envelope, seconds, startHz, endHz, wobble).Render(), s => (double)s);

    [JSExport]
    internal static byte[] Wav(int wave, int envelope, double seconds, double startHz, double endHz, double wobble)
    {
        using var file = new MemoryStream();
        WavFile.Write(file, Recipe(wave, envelope, seconds, startHz, endHz, wobble).Render());
        return file.ToArray();
    }

    [JSExport] internal static string[] Waves() => Enum.GetNames<SynthWave>();
    [JSExport] internal static string[] Envelopes() => Enum.GetNames<SynthEnvelope>();

    private static SynthRecipe Recipe(int wave, int envelope, double seconds, double startHz, double endHz, double wobble) => new()
    {
        Seconds = (float)seconds,
        Layers =
        {
            [0] = new()
            {
                Wave = (SynthWave)wave, Envelope = (SynthEnvelope)envelope, Level = 0.5f,
                StartHz = (float)startHz, EndHz = (float)endHz, VibratoHz = (float)wobble, VibratoRate = 7f,
            },
        },
    };
}
