using System;
using System.Collections.Generic;
using System.Linq;
using Groundwork.Foundation;

namespace Groundwork.Genetics
{
    /// <summary>
    /// A set of named genes that can be made at random, crossed with another, or copied with mutations.
    /// It knows nothing about what the genes mean. The game decides what each one does.
    /// </summary>
    public sealed class Genome
    {
        private readonly Dictionary<string, Gene> _genes = new Dictionary<string, Gene>();

        public IEnumerable<Gene> Genes => _genes.Values;
        public int Count => _genes.Count;

        public Genome() { }

        public Genome(IEnumerable<Gene> genes) { foreach (var gene in genes) Set(gene); }

        /// <summary>Adds a gene, or replaces the one with the same key.</summary>
        public void Set(Gene gene) => _genes[gene.Key] = gene;

        public bool Remove(string key) => _genes.Remove(key);

        public bool Has(string key) => _genes.ContainsKey(key);

        /// <summary>What a gene shows, from 0 to 1, or the fallback if it is missing.</summary>
        public float Get(string key, float fallback = 0.5f)
            => _genes.TryGetValue(key, out var g) ? g.Expressed : fallback;

        /// <summary>What a gene shows, stretched to run from min to max. A missing gene counts as halfway.</summary>
        public float Get(string key, float min, float max)
            => min + (max - min) * Get(key);

        public Gene? GetGene(string key) => _genes.TryGetValue(key, out var g) ? g : null;

        /// <summary>Makes a member of a population, with alleles spread around each template's mean.</summary>
        public static Genome Random(Rng rng, IEnumerable<GeneTemplate> templates)
        {
            var genome = new Genome();
            foreach (var t in templates)
                genome.Set(new Gene(t.Key, rng.Gaussian(t.Mean, t.Spread), rng.Gaussian(t.Mean, t.Spread), t.Mode));
            return genome;
        }

        /// <summary>
        /// Makes a child of two parents. It gets one allele of each gene from each of them. A gene that only one parent has
        /// comes from that parent alone, so crossing two species keeps what is new in both.
        /// </summary>
        public static Genome Cross(Genome mother, Genome father, Rng rng, MutationSettings? mutation = null)
        {
            var m = mutation ?? MutationSettings.Default;
            var child = new Genome();
            // Sorted, so that the result depends on the parents and not on the order their genes were added in.
            foreach (var key in mother._genes.Keys.Union(father._genes.Keys).OrderBy(k => k, StringComparer.Ordinal))
            {
                var gm = mother.GetGene(key);
                var gf = father.GetGene(key);
                float a = (gm ?? gf!).Gamete(rng);
                float b = (gf ?? gm!).Gamete(rng);
                a = m.Apply(a, rng);
                b = m.Apply(b, rng);
                child.Set(new Gene(key, a, b, (gm ?? gf!).Mode));
            }
            return child;
        }

        /// <summary>Makes a child of one parent: a copy with mutations, as when a cell divides.</summary>
        public Genome Divide(Rng rng, MutationSettings? mutation = null)
        {
            var m = mutation ?? MutationSettings.Default;
            return new Genome(_genes.Values.OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => new Gene(g.Key, m.Apply(g.AlleleA, rng), m.Apply(g.AlleleB, rng), g.Mode)));
        }

        public Genome Clone() => new Genome(_genes.Values);

        /// <summary>
        /// How different two genomes are, from 0 to 1: the average difference in what shows, over the genes they share.
        /// With none in common it is 1.
        /// </summary>
        public float DistanceTo(Genome other)
        {
            float total = 0f;
            int shared = 0;
            foreach (var g in _genes.Values)
            {
                var o = other.GetGene(g.Key);
                if (o == null) continue;
                total += Math.Abs(g.Expressed - o.Expressed);
                shared++;
            }
            return shared == 0 ? 1f : total / shared;
        }

        public override string ToString() => string.Join(", ", _genes.Values.Select(g => g.ToString()));
    }
}
