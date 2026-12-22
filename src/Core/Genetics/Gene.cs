using System;
using Groundwork.Foundation;

namespace Groundwork.Genetics
{
    /// <summary>Which of a gene's two alleles shows.</summary>
    public enum Inheritance
    {
        /// <summary>A blend of both.</summary>
        CoDominant,
        /// <summary>The higher one.</summary>
        HighDominant,
        /// <summary>The lower one.</summary>
        LowDominant
    }

    /// <summary>A gene with two alleles from 0 to 1, one from each parent. It never changes.</summary>
    public sealed class Gene
    {
        public string Key { get; }
        public float AlleleA { get; }
        public float AlleleB { get; }
        public Inheritance Mode { get; }

        public Gene(string key, float a, float b, Inheritance mode = Inheritance.CoDominant)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("A gene needs a key.", nameof(key));
            Key = key;
            AlleleA = MathUtil.Clamp01(a);
            AlleleB = MathUtil.Clamp01(b);
            Mode = mode;
        }

        /// <summary>What shows, from 0 to 1.</summary>
        public float Expressed => Mode switch
        {
            Inheritance.HighDominant => AlleleA > AlleleB ? AlleleA : AlleleB,
            Inheritance.LowDominant => AlleleA < AlleleB ? AlleleA : AlleleB,
            _ => (AlleleA + AlleleB) * 0.5f,
        };

        /// <summary>What it passes on to children on average, whichever allele shows.</summary>
        public float Heritable => (AlleleA + AlleleB) * 0.5f;

        /// <summary>The allele that goes to one child, picked at random.</summary>
        public float Gamete(Rng rng) => rng.Chance(0.5f) ? AlleleA : AlleleB;

        public override string ToString() => $"{Key}={Expressed:0.00}";
    }
}
