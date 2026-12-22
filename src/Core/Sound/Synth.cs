using System;

namespace Groundwork.Sound
{
    /// <summary>The waveforms and envelopes that sounds are built from. Times are in seconds and pitches in Hz.</summary>
    public static class Synth
    {
        public const int SampleRate = 44100;

        /// <summary>Renders one channel. sample(t, n) returns the value at t seconds, n being t as a share of the length.</summary>
        public static float[] Render(float seconds, Func<float, float, float> sample, int sampleRate = SampleRate)
        {
            if (sample == null) throw new ArgumentNullException(nameof(sample));
            if (!(seconds > 0f)) throw new ArgumentOutOfRangeException(nameof(seconds), "A sound needs a length.");
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate));
            var data = new float[(int)MathF.Ceiling(seconds * sampleRate)];
            for (int i = 0; i < data.Length; i++)
                data[i] = Math.Clamp(sample(i / (float)sampleRate, i / (float)data.Length), -1f, 1f);
            return data;
        }

        public static float Sine(float t, float hz) => MathF.Sin(t * hz * MathF.PI * 2f);

        public static float Triangle(float t, float hz)
        {
            float x = t * hz * 4f;
            x -= MathF.Floor(x / 4f) * 4f;
            return 1f - MathF.Abs(x - 2f);
        }

        public static float Square(float t, float hz) => Sine(t, hz) >= 0f ? 1f : -1f;

        public static float Noise(Random random) => (float)random.NextDouble() * 2f - 1f;

        /// <summary>A soft struck bar, for music boxes and calls. It carries its own decay.</summary>
        public static float Mallet(float t, float n, float hz) =>
            (Sine(t, hz) * 0.75f + Sine(t, hz * 2.01f) * 0.2f + Sine(t, hz * 3.98f) * 0.08f * (1f - n)) * Envelope(n, 0.01f, 2.6f);

        /// <summary>A quick rise and then a fall, n being the share of the sound that has passed.</summary>
        public static float Envelope(float n, float attack = 0.02f, float power = 2f) =>
            n < attack ? n / attack : MathF.Pow(1f - (n - attack) / (1f - attack), power);
    }
}
