using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Groundwork.Sound
{
    /// <summary>
    /// A sound described in plain terms: a length, and one or more layers mixed together. Each layer is a waveform at a pitch
    /// that can slide or step, shaped by a volume envelope, with optional wobble and flutter.
    /// </summary>
    /// <remarks>
    /// The fields are public and the types [Serializable] so that Unity can store and edit them. [Category] and [Description]
    /// are ordinary .NET attributes that an editor can turn into headings and tooltips.
    /// </remarks>
    [Serializable]
    public sealed class SynthRecipe
    {
        [Description("Length of the sound in seconds.")]
        public float Seconds = 0.2f;
        public List<SynthLayer> Layers = new List<SynthLayer> { new SynthLayer() };

        /// <summary>Renders the sound as one channel of samples from -1 to 1. The same recipe and seed always give the same samples.</summary>
        public float[] Render(int sampleRate = Synth.SampleRate, int noiseSeed = 7)
        {
            var noise = new Random(noiseSeed);
            return Synth.Render(Seconds, (t, n) => Sample(t, n, noise), sampleRate);
        }

        /// <summary>The mixed value at t seconds, n being t as a share of the length.</summary>
        public float Sample(float t, float n, Random noise)
        {
            float sum = 0f;
            foreach (var layer in Layers) sum += layer.Sample(t, n, noise);
            return sum;
        }
    }

    public enum SynthWave
    {
        Sine,
        Triangle,
        Square,
        /// <summary>White noise; pitch is ignored.</summary>
        Noise,
        /// <summary>A struck bar with its own decay; the envelope is usually left at Hold.</summary>
        Mallet,
    }

    public enum PitchSlide
    {
        /// <summary>Slides evenly from start to end.</summary>
        Even,
        /// <summary>Starts slowly and speeds up towards the end pitch.</summary>
        Accelerating,
    }

    public enum SynthEnvelope
    {
        /// <summary>Full volume throughout.</summary>
        Hold,
        /// <summary>A quick rise over Attack, then a fall; a higher Power falls faster.</summary>
        Pluck,
        /// <summary>Rises to the middle and falls away again; Power below 1 makes it fuller.</summary>
        Swell,
    }

    [Serializable]
    public sealed class SynthLayer
    {
        public SynthWave Wave = SynthWave.Sine;
        [Description("Loudness of this layer, 0 to 1.")]
        public float Level = 0.5f;

        [Category("Pitch"), Description("Pitch at the start, in Hz (440 is the A above middle C).")]
        public float StartHz = 440f;
        [Description("Pitch at the end, in Hz. The same as Start for a steady note.")]
        public float EndHz = 440f;
        public PitchSlide Slide = PitchSlide.Even;
        [Description("If set, the sound plays these pitches in turn, in equal parts, instead of sliding.")]
        public float[] Steps = new float[0];
        [Description("Pitch wobble: how far the pitch swings, in Hz...")]
        public float VibratoHz;
        [Description("...and how many times a second.")]
        public float VibratoRate;
        [Description("A wobble in time rather than pitch, in seconds; makes a liquid, warbling sound...")]
        public float Warble;
        [Description("...and how many times a second.")]
        public float WarbleRate;

        [Category("Volume")]
        public SynthEnvelope Envelope = SynthEnvelope.Pluck;
        [Description("Pluck only: the share of the sound spent rising to full volume, 0 to 1.")]
        public float Attack = 0.02f;
        [Description("How sharply the volume falls (Pluck) or how full the swell is (Swell, where 1 is a plain arch).")]
        public float Power = 2f;
        [Description("Also fade steadily to silence over the whole sound.")]
        public bool FadeOut;
        [Description("Flutter: volume swings around this level...")]
        public float FlutterCentre = 1f;
        [Description("...by this much (negative turns it upside down)...")]
        public float FlutterDepth;
        [Description("...this many times a second...")]
        public float FlutterRate;
        [Description("...as a smooth wave, or an on/off chop.")]
        public bool FlutterChops;

        /// <summary>This layer's value at t seconds, n being t as a share of the length.</summary>
        public float Sample(float t, float n, Random noise)
        {
            float hz;
            if (Steps != null && Steps.Length > 0) hz = Steps[Math.Min(Steps.Length - 1, (int)(n * Steps.Length))];
            else hz = StartHz + (EndHz - StartHz) * (Slide == PitchSlide.Accelerating ? n * n : n);
            if (VibratoHz != 0f) hz += VibratoHz * Synth.Sine(t, VibratoRate);
            float warped = Warble != 0f ? t + Warble * Synth.Sine(t, WarbleRate) : t;

            float value = Wave switch
            {
                SynthWave.Triangle => Synth.Triangle(warped, hz),
                SynthWave.Square => Synth.Square(warped, hz),
                SynthWave.Noise => Synth.Noise(noise),
                SynthWave.Mallet => Synth.Mallet(warped, n, hz),
                _ => Synth.Sine(warped, hz),
            };

            float gain = Level;
            if (Envelope == SynthEnvelope.Pluck) gain *= Synth.Envelope(n, Attack, Power);
            else if (Envelope == SynthEnvelope.Swell) gain *= MathF.Pow(MathF.Sin(n * MathF.PI), Power);
            if (FadeOut) gain *= 1f - n;
            float flutter = FlutterDepth == 0f ? 0f : FlutterDepth * (FlutterChops ? Synth.Square(t, FlutterRate) : Synth.Sine(t, FlutterRate));
            return value * gain * (FlutterCentre + flutter);
        }
    }
}
