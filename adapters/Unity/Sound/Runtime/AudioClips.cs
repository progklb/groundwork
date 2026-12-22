using UnityEngine;

namespace Groundwork.Sound.Unity
{
    /// <summary>Turns rendered sounds into Unity's AudioClips.</summary>
    public static class AudioClips
    {
        /// <summary>Renders a recipe into a clip that is ready to play.</summary>
        public static AudioClip ToClip(this SynthRecipe recipe, string name) => FromSamples(name, recipe.Render());

        /// <summary>Wraps one channel of samples in a clip.</summary>
        public static AudioClip FromSamples(string name, float[] samples, int sampleRate = Synth.SampleRate)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
