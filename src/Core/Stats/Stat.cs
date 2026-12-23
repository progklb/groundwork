using System;
using System.Collections.Generic;

namespace Groundwork.Stats
{
    /// <summary>
    /// A number with modifiers on top, such as strength or speed. The value is (base + flat) x (1 + percents) x multipliers, kept
    /// between a lowest and a highest.
    /// </summary>
    public sealed class Stat
    {
        private readonly List<Modifier> _modifiers = new List<Modifier>();
        private float _base;

        public float Min { get; }
        public float Max { get; }

        /// <summary>The value without any modifiers. Change it for lasting progress, such as going up a level.</summary>
        public float Base
        {
            get => _base;
            set => _base = float.IsNaN(value) ? throw new ArgumentException("A stat has to be a number.", nameof(value)) : value;
        }

        public IReadOnlyList<Modifier> Modifiers => _modifiers;

        public Stat(float baseValue = 0f, float min = float.NegativeInfinity, float max = float.PositiveInfinity)
        {
            if (!(min <= max)) throw new ArgumentException($"The lowest value ({min}) is above the highest ({max}).", nameof(min));
            Min = min;
            Max = max;
            Base = baseValue;
        }

        public float Value => ValueFrom(_base);

        /// <summary>What the value would be with another base.</summary>
        internal float ValueFrom(float baseValue)
        {
            float flat = 0f, percent = 1f, factor = 1f;
            foreach (var m in _modifiers)
            {
                if (m.Kind == ModifierKind.Flat) flat += m.Amount;
                else if (m.Kind == ModifierKind.Percent) percent += m.Amount;
                else factor *= m.Amount;
            }
            return Math.Min(Max, Math.Max(Min, (baseValue + flat) * percent * factor));
        }

        public void Add(Modifier modifier) => _modifiers.Add((modifier ?? throw new ArgumentNullException(nameof(modifier))).Started());

        /// <summary>Takes away a modifier that was added, or one from <see cref="Modifiers"/>. Returns false if it isn't there.</summary>
        public bool Remove(Modifier modifier)
        {
            int at = _modifiers.FindIndex(m => m.Is(modifier));
            if (at >= 0) _modifiers.RemoveAt(at);
            return at >= 0;
        }

        /// <summary>Takes away everything that came from one source, such as an item that is put down. Returns how many there were.</summary>
        public int RemoveFrom(object source) => _modifiers.RemoveAll(m => Equals(m.Source, source));

        /// <summary>Lets time pass, and takes away what has run out.</summary>
        public void Tick(float time)
        {
            for (int i = _modifiers.Count - 1; i >= 0; i--)
                if (!_modifiers[i].Age(time)) _modifiers.RemoveAt(i);
        }

        public override string ToString() => $"{Value:0.##}";
    }
}
