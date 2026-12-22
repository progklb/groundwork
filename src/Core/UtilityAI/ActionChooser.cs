using System;
using System.Collections.Generic;
using Groundwork.Foundation;

namespace Groundwork.UtilityAI
{
    /// <summary>Picks one action once they all have scores. Without one, a brain takes the best.</summary>
    public interface IActionChooser
    {
        /// <summary>The index of the choice, or -1 for none. Actions that score 0 are not possible.</summary>
        int Choose(IReadOnlyList<ActionScore> scores);
    }

    /// <summary>
    /// Picks at random among the actions that are nearly as good as the best, better ones more often, so that agents in the
    /// same situation do not all do the same thing.
    /// </summary>
    public sealed class VariedChooser : IActionChooser
    {
        private readonly Rng _rng;
        private readonly float _within;

        /// <summary>With 0.2, everything that scores at least 80% of the best is in the running.</summary>
        public VariedChooser(Rng rng, float within = 0.2f)
        {
            _rng = rng ?? throw new ArgumentNullException(nameof(rng));
            _within = MathUtil.Clamp01(within);
        }

        public int Choose(IReadOnlyList<ActionScore> scores)
        {
            float best = 0f, total = 0f;
            foreach (var s in scores) best = Math.Max(best, s.Score);
            if (best <= 0f) return -1;
            bool InTheRunning(float score) => score > 0f && score >= best * (1f - _within);

            foreach (var s in scores) if (InTheRunning(s.Score)) total += s.Score;
            float roll = _rng.NextFloat() * total;
            int last = -1;
            for (int i = 0; i < scores.Count; i++)
            {
                if (!InTheRunning(scores[i].Score)) continue;
                last = i;
                roll -= scores[i].Score;
                if (roll < 0f) break;
            }
            return last;
        }
    }
}
