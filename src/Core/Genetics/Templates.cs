using System;
using Groundwork.Foundation;

namespace Groundwork.Genetics
{
    /// <summary>How a gene varies in a population: used to make its first members.</summary>
    public sealed class GeneTemplate
    {
        public string Key { get; }
        public float Mean { get; }
        /// <summary>The standard deviation around the mean.</summary>
        public float Spread { get; }
        public Inheritance Mode { get; }

        public GeneTemplate(string key, float mean = 0.5f, float spread = 0.15f, Inheritance mode = Inheritance.CoDominant)
        {
            Key = key; Mean = mean; Spread = spread; Mode = mode;
        }
    }

    /// <summary>How often an allele changes when it is passed on, and by how much.</summary>
    public sealed class MutationSettings
    {
        public static readonly MutationSettings Default = new MutationSettings(0.05f, 0.1f);
        public static readonly MutationSettings None = new MutationSettings(0f, 0f);

        /// <summary>The chance for each allele, from 0 to 1.</summary>
        public float Rate { get; }
        /// <summary>The standard deviation of a change.</summary>
        public float Strength { get; }

        public MutationSettings(float rate, float strength)
        {
            if (!(rate >= 0f && rate <= 1f)) throw new ArgumentOutOfRangeException(nameof(rate), rate, "A mutation rate runs from 0 to 1.");
            if (!(strength >= 0f)) throw new ArgumentOutOfRangeException(nameof(strength), strength, "A mutation strength cannot be negative.");
            Rate = rate;
            Strength = strength;
        }

        internal float Apply(float allele, Rng rng) => rng.Chance(Rate) ? MathUtil.Clamp01(allele + rng.Gaussian(0f, Strength)) : allele;
    }
}
