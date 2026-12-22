using System;
using System.IO;
using System.Text;

namespace Groundwork.Sound
{
    /// <summary>Writes samples as a 16-bit mono .wav file, so a sound can be heard without a game engine.</summary>
    public static class WavFile
    {
        public static void Write(Stream to, float[] samples, int sampleRate = Synth.SampleRate)
        {
            const int BytesPerSample = 2;
            int bytes = samples.Length * BytesPerSample;
            using var w = new BinaryWriter(to, Encoding.ASCII, leaveOpen: true);
            w.Write(Encoding.ASCII.GetBytes("RIFF"));
            w.Write(36 + bytes);
            w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16);
            w.Write((short)1); // plain samples
            w.Write((short)1); // one channel
            w.Write(sampleRate);
            w.Write(sampleRate * BytesPerSample);
            w.Write((short)BytesPerSample);
            w.Write((short)(BytesPerSample * 8));
            w.Write(Encoding.ASCII.GetBytes("data"));
            w.Write(bytes);
            foreach (float s in samples) w.Write((short)MathF.Round(Math.Clamp(s, -1f, 1f) * short.MaxValue));
        }
    }
}
