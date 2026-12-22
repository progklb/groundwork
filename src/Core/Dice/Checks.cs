using System;
using Groundwork.Foundation;

namespace Groundwork.Dice
{
    /// <summary>How a check went.</summary>
    public readonly struct CheckResult
    {
        /// <summary>What the die showed.</summary>
        public readonly int Roll;
        /// <summary>The roll with the modifier.</summary>
        public readonly int Total;
        public readonly int Difficulty;

        public CheckResult(int roll, int total, int difficulty)
        {
            Roll = roll; Total = total; Difficulty = difficulty;
        }

        public bool IsCriticalSuccess => Roll == 20;
        public bool IsCriticalFailure => Roll == 1;
        public bool Success => IsCriticalSuccess || (!IsCriticalFailure && Total >= Difficulty);
        /// <summary>How far above the difficulty it was, or below it when negative.</summary>
        public int Margin => Total - Difficulty;
    }

    /// <summary>Whether to roll twice, and which roll counts.</summary>
    public enum Edge { None, Advantage, Disadvantage }

    /// <summary>Checks with a d20: roll, add a modifier and beat a difficulty. A 20 always succeeds and a 1 always fails.</summary>
    public static class Checks
    {
        public static CheckResult Roll(Rng rng, int modifier, int difficulty, Edge edge = Edge.None)
        {
            int roll = DiceRoll.D20.Roll(rng);
            if (edge == Edge.Advantage) roll = Math.Max(roll, DiceRoll.D20.Roll(rng));
            if (edge == Edge.Disadvantage) roll = Math.Min(roll, DiceRoll.D20.Roll(rng));
            return new CheckResult(roll, roll + modifier, difficulty);
        }

        /// <summary>Two sides roll against each other. True when A wins, and a tie goes to B, the defender.</summary>
        public static bool Opposed(Rng rng, int modifierA, int modifierB)
            => DiceRoll.D20.Roll(rng) + modifierA > DiceRoll.D20.Roll(rng) + modifierB;

        /// <summary>The chance that a check succeeds, from 0 to 1.</summary>
        public static float Probability(int modifier, int difficulty)
        {
            int needed = difficulty - modifier;
            if (needed <= 2) return 0.95f;
            if (needed > 20) return 0.05f;
            return (21 - needed) / 20f;
        }
    }
}
