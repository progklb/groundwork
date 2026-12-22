# Sound

Describes sounds in plain terms and renders them to samples, so a game needs no audio files.

```csharp
var pop = new SynthRecipe
{
    Seconds = 0.12f,
    Layers = { [0] = new SynthLayer { Level = 0.6f, StartHz = 420f, EndHz = 980f, Attack = 0.05f } },
};

float[] samples = pop.Render();          // one channel, -1 to 1, 44,100 a second
using var file = File.Create("pop.wav");
WavFile.Write(file, samples);
```

A recipe mixes layers. Each is a waveform (sine, triangle, square, noise or mallet) whose pitch can slide, step or wobble,
shaped by a volume envelope. The same recipe always gives the same samples, noise included.

In Unity, use [Sound for Unity](../../../adapters/Unity/Sound) to get an `AudioClip`.
