using System;
using System.Collections.Generic;
using System.Linq;
using Groundwork.Foundation;
using Groundwork.Genetics;

namespace Groundwork.Evolution
{
    /// <summary>Knows how to make new candidates. Write one to evolve something other than a genome, such as a level or a tune.</summary>
    public interface IBreeder<T>
    {
        /// <summary>Makes one from nothing.</summary>
        T Create(Rng rng);

        /// <summary>Makes a child of two parents, usually with small random changes. It must leave the parents as they are.</summary>
        T Breed(T mother, T father, Rng rng);
    }

    /// <summary>Evolves genomes from the Genetics package.</summary>
    public sealed class GenomeBreeder : IBreeder<Genome>
    {
        private readonly GeneTemplate[] _templates;
        private readonly MutationSettings _mutation;

        public GenomeBreeder(IEnumerable<GeneTemplate> templates, MutationSettings? mutation = null)
        {
            _templates = (templates ?? throw new ArgumentNullException(nameof(templates))).ToArray();
            _mutation = mutation ?? MutationSettings.Default;
        }

        public Genome Create(Rng rng) => Genome.Random(rng, _templates);
        public Genome Breed(Genome mother, Genome father, Rng rng) => Genome.Cross(mother, father, rng, _mutation);
    }
}
