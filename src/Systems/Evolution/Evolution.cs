using System;
using System.Collections.Generic;
using System.Linq;
using Groundwork.Foundation;

namespace Groundwork.Evolution
{
    /// <summary>One member of a population, and how well it did.</summary>
    public sealed class Candidate<T>
    {
        public T Value { get; }

        /// <summary>Higher is better. It is empty until someone has scored it.</summary>
        public float? Score { get; private set; }

        internal Candidate(T value) => Value = value;

        public void GiveScore(float score)
            => Score = float.IsNaN(score) ? throw new ArgumentException("A score has to be a number.", nameof(score)) : score;
    }

    /// <summary>
    /// A genetic algorithm. It scores a population, breeds the next one from those that did well, and so gets better at whatever you
    /// score. Score with a function, or give scores yourself when it takes a while, as when creatures have to live in the game first.
    /// </summary>
    public sealed class Evolution<T>
    {
        private readonly IBreeder<T> _breeder;
        private readonly EvolutionSettings _settings;
        private readonly Rng _rng;
        private List<Candidate<T>> _population;

        public IReadOnlyList<Candidate<T>> Population => _population;

        /// <summary>How many times the population has been replaced.</summary>
        public int Generation { get; private set; }

        public Evolution(IBreeder<T> breeder, Rng rng, EvolutionSettings? settings = null)
        {
            _breeder = breeder ?? throw new ArgumentNullException(nameof(breeder));
            _rng = rng ?? throw new ArgumentNullException(nameof(rng));
            _settings = settings ?? new EvolutionSettings();
            _population = Enumerable.Range(0, _settings.PopulationSize).Select(_ => Create()).ToList();
        }

        /// <summary>The best in this population so far, or null if none has a score.</summary>
        public Candidate<T>? Best
        {
            get
            {
                Candidate<T>? best = null;
                foreach (var c in _population) if (c.Score.HasValue && (best == null || c.Score > best.Score)) best = c;
                return best;
            }
        }

        /// <summary>Scores everyone who has no score yet.</summary>
        public void ScoreAll(Func<T, float> score)
        {
            foreach (var c in _population) if (!c.Score.HasValue) c.GiveScore(score(c.Value));
        }

        /// <summary>Replaces the population with the next generation. Everyone needs a score first.</summary>
        public void NextGeneration()
        {
            int unscored = _population.Count(c => !c.Score.HasValue);
            if (unscored > 0) throw new InvalidOperationException($"{unscored} of {_population.Count} candidates have no score yet.");

            var next = _population.OrderByDescending(c => c.Score).Take(_settings.Elites).ToList();
            while (next.Count < _settings.PopulationSize - _settings.Newcomers)
                next.Add(new Candidate<T>(_breeder.Breed(PickParent().Value, PickParent().Value, _rng)));
            while (next.Count < _settings.PopulationSize) next.Add(Create());
            _population = next;
            Generation++;
        }

        /// <summary>Evolves until something scores well enough or the generations run out, and returns the best.</summary>
        public Candidate<T> Run(Func<T, float> score, int generations, float goodEnough = float.PositiveInfinity)
        {
            ScoreAll(score);
            for (int i = 0; i < generations && Best!.Score < goodEnough; i++)
            {
                NextGeneration();
                ScoreAll(score);
            }
            return Best!;
        }

        private Candidate<T> Create() => new Candidate<T>(_breeder.Create(_rng));

        /// <summary>Lets a few random candidates compete, and picks the best of them.</summary>
        private Candidate<T> PickParent()
        {
            var winner = _rng.Pick(_population);
            for (int i = 1; i < _settings.TournamentSize; i++)
            {
                var other = _rng.Pick(_population);
                if (other.Score > winner.Score) winner = other;
            }
            return winner;
        }
    }
}
