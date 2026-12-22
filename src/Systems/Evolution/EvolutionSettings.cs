using System;

namespace Groundwork.Evolution
{
    /// <summary>How a population is bred.</summary>
    public sealed class EvolutionSettings
    {
        /// <summary>How many candidates there are in each generation.</summary>
        public int PopulationSize { get; }

        /// <summary>How many of the best go on unchanged, so that the best is never lost.</summary>
        public int Elites { get; }

        /// <summary>How many brand new ones join each generation, to keep some variety.</summary>
        public int Newcomers { get; }

        /// <summary>
        /// How many compete to become a parent. With more, the best win more often, which is quicker but gets stuck more easily.
        /// </summary>
        public int TournamentSize { get; }

        public EvolutionSettings(int populationSize = 100, int elites = 2, int newcomers = 0, int tournamentSize = 3)
        {
            if (populationSize < 2) throw new ArgumentOutOfRangeException(nameof(populationSize), populationSize, "A population needs at least 2.");
            if (elites < 0) throw new ArgumentOutOfRangeException(nameof(elites), elites, "This cannot be below 0.");
            if (newcomers < 0) throw new ArgumentOutOfRangeException(nameof(newcomers), newcomers, "This cannot be below 0.");
            if (elites + newcomers >= populationSize) throw new ArgumentException($"{elites} elites and {newcomers} newcomers leave no room for children in a population of {populationSize}.", nameof(elites));
            if (tournamentSize < 1) throw new ArgumentOutOfRangeException(nameof(tournamentSize), tournamentSize, "At least one has to compete.");
            PopulationSize = populationSize;
            Elites = elites;
            Newcomers = newcomers;
            TournamentSize = tournamentSize;
        }
    }
}
