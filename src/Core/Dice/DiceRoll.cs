using System;
using System.Globalization;
using Groundwork.Foundation;

namespace Groundwork.Dice
{
    /// <summary>Dice to roll, such as 2d6+3. Set it up once and roll it as often as you like.</summary>
    public readonly struct DiceRoll : IEquatable<DiceRoll>
    {
        public static readonly DiceRoll D20 = new DiceRoll(1, 20);

        public readonly int Count;
        public readonly int Sides;
        public readonly int Bonus;

        public DiceRoll(int count, int sides, int bonus = 0)
        {
            Count = Math.Max(0, count);
            Sides = Math.Max(1, sides);
            Bonus = bonus;
        }

        public int Min => Count + Bonus;
        public int Max => Count * Sides + Bonus;
        public float Average => Count * (Sides + 1) / 2f + Bonus;

        public int Roll(Rng rng)
        {
            int total = Bonus;
            for (int i = 0; i < Count; i++) total += rng.Range(1, Sides);
            return total;
        }

        /// <summary>Rolls them all and leaves out the lowest, as when making a character with 4d6.</summary>
        public int RollDropLowest(Rng rng)
        {
            if (Count == 0) return Bonus;
            int total = Bonus, lowest = int.MaxValue;
            for (int i = 0; i < Count; i++)
            {
                int roll = rng.Range(1, Sides);
                total += roll;
                lowest = Math.Min(lowest, roll);
            }
            return total - lowest;
        }

        public DiceRoll WithBonus(int extra) => new DiceRoll(Count, Sides, Bonus + extra);

        /// <summary>Reads "2d6", "d20", "2d6+3", "2d6-1", or a plain number, which always rolls itself.</summary>
        public static DiceRoll Parse(string text)
            => TryParse(text, out var dice) ? dice : throw new FormatException($"'{text}' is not a dice roll. Write it like 2d6+3.");

        public static bool TryParse(string? text, out DiceRoll dice)
        {
            dice = default;
            string s = (text ?? "").Replace(" ", "").ToLowerInvariant();
            int d = s.IndexOf('d');
            if (d < 0)
            {
                if (!Number(s, out int constant)) return false;
                dice = new DiceRoll(0, 1, constant);
                return true;
            }

            int count = 1, bonus = 0;
            if (d > 0 && !Number(s.Substring(0, d), out count)) return false;
            string rest = s.Substring(d + 1);
            int sign = rest.IndexOfAny(new[] { '+', '-' });
            if (sign >= 0)
            {
                if (!Number(rest.Substring(sign), out bonus)) return false;
                rest = rest.Substring(0, sign);
            }
            if (!Number(rest, out int sides) || sides < 1 || count < 0) return false;
            dice = new DiceRoll(count, sides, bonus);
            return true;
        }

        private static bool Number(string s, out int value) => int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);

        public bool Equals(DiceRoll other) => Count == other.Count && Sides == other.Sides && Bonus == other.Bonus;
        public override bool Equals(object? obj) => obj is DiceRoll other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Count, Sides, Bonus);

        public override string ToString()
            => Count == 0 ? Bonus.ToString(CultureInfo.InvariantCulture)
             : Bonus == 0 ? $"{Count}d{Sides}"
             : $"{Count}d{Sides}{(Bonus > 0 ? "+" : "")}{Bonus.ToString(CultureInfo.InvariantCulture)}";
    }
}
