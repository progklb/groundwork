using System.Text;
using Groundwork.Sound;
using Xunit;

namespace Groundwork.Tests;

public class SoundTests
{
    private static readonly Random Noise = new(1);

    private static SynthLayer Steady(float level = 1f) =>
        new() { Wave = SynthWave.Square, StartHz = 1f, EndHz = 1f, Level = level, Envelope = SynthEnvelope.Hold };

    [Fact]
    public void Steps_PlayTheirPitchesInEqualParts()
    {
        var layer = new SynthLayer { Wave = SynthWave.Sine, Level = 1f, Envelope = SynthEnvelope.Hold, Steps = new[] { 100f, 200f } };
        float t = 0.0025f; // a quarter cycle at 100 Hz, half a cycle at 200 Hz
        Assert.Equal(1f, layer.Sample(t, 0.2f, Noise), 1e-4f);
        Assert.Equal(0f, layer.Sample(t, 0.7f, Noise), 1e-4f);
    }

    [Fact]
    public void Envelopes_ShapeTheVolume()
    {
        var swell = Steady(); swell.Envelope = SynthEnvelope.Swell; swell.Power = 1f;
        Assert.Equal(1f, swell.Sample(0.1f, 0.5f, Noise), 1e-4f);
        Assert.Equal(0f, swell.Sample(0.1f, 0f, Noise), 1e-4f);
        var fade = Steady(); fade.FadeOut = true;
        Assert.Equal(0.25f, fade.Sample(0.1f, 0.75f, Noise), 1e-4f);
    }

    [Fact]
    public void Layers_AreMixed()
    {
        var recipe = new SynthRecipe { Layers = { [0] = Steady(0.25f) } };
        recipe.Layers.Add(Steady(0.5f));
        Assert.Equal(0.75f, recipe.Sample(0.1f, 0.5f, Noise), 1e-4f);
    }

    [Theory]
    [InlineData(0f, -1f)]
    [InlineData(0.25f, 0f)]
    [InlineData(0.5f, 1f)]
    [InlineData(0.75f, 0f)]
    [InlineData(1.5f, 1f)]
    [InlineData(-0.5f, 1f)]
    public void Triangle_RisesAndFallsOnceACycle(float t, float expected) => Assert.Equal(expected, Synth.Triangle(t, 1f), 1e-4f);

    [Fact]
    public void Render_IsRepeatable_EvenWithNoise_AndNeverClips()
    {
        var recipe = new SynthRecipe { Seconds = 0.1f, Layers = { [0] = new SynthLayer { Wave = SynthWave.Noise, Level = 5f, Envelope = SynthEnvelope.Hold } } };
        var first = recipe.Render();
        Assert.Equal(4410, first.Length);
        Assert.Equal(first, recipe.Render());
        Assert.NotEqual(first, recipe.Render(noiseSeed: 8));
        Assert.All(first, s => Assert.InRange(s, -1f, 1f));
    }

    [Fact]
    public void Render_NeedsALength() => Assert.Throws<ArgumentOutOfRangeException>(() => new SynthRecipe { Seconds = 0f }.Render());

    [Fact]
    public void WavFile_HoldsTheSamples()
    {
        var file = new MemoryStream();
        WavFile.Write(file, new[] { 0f, 1f, -1f }, 8000);
        var bytes = file.ToArray();
        Assert.Equal(44 + 6, bytes.Length);
        Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
        Assert.Equal(bytes.Length - 8, BitConverter.ToInt32(bytes, 4));
        Assert.Equal(8000, BitConverter.ToInt32(bytes, 24));
        Assert.Equal(new short[] { 0, 32767, -32767 }, new[] { 44, 46, 48 }.Select(i => BitConverter.ToInt16(bytes, i)));
    }
}
