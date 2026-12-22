using System;
using System.Collections.Generic;

namespace Groundwork.Stats
{
    /// <summary>All the stats of one character, vehicle or building. A stat can be worked out from others, such as speed from agility.</summary>
    public sealed class StatSheet<TKey> where TKey : notnull
    {
        private readonly Dictionary<TKey, Stat> _stats = new Dictionary<TKey, Stat>();
        // Rules, not state, so they are left out of saves. Set them up again before filling a sheet from a save.
        [NonSerialized] private readonly Dictionary<TKey, Func<StatSheet<TKey>, float>> _formulas = new Dictionary<TKey, Func<StatSheet<TKey>, float>>();
        [NonSerialized] private readonly HashSet<TKey> _working = new HashSet<TKey>();

        public IReadOnlyCollection<TKey> Keys => _stats.Keys;

        public bool Has(TKey key) => _stats.ContainsKey(key);

        /// <summary>The stat behind a value, to change its base or look at its modifiers.</summary>
        public Stat this[TKey key] => _stats.TryGetValue(key, out var stat) ? stat : throw new KeyNotFoundException($"There is no stat called '{key}'.");

        public StatSheet<TKey> Define(TKey key, float baseValue, float min = float.NegativeInfinity, float max = float.PositiveInfinity)
        {
            if (Has(key)) throw new ArgumentException($"There is already a stat called '{key}'.", nameof(key));
            _stats[key] = new Stat(baseValue, min, max);
            return this;
        }

        /// <summary>Adds a stat whose base always follows from others. Modifiers still go on top.</summary>
        public StatSheet<TKey> Define(TKey key, Func<StatSheet<TKey>, float> formula, float min = float.NegativeInfinity, float max = float.PositiveInfinity)
        {
            if (formula == null) throw new ArgumentNullException(nameof(formula));
            Define(key, 0f, min, max);
            _formulas[key] = formula;
            return this;
        }

        /// <summary>What a stat is right now.</summary>
        public float Get(TKey key)
        {
            var stat = this[key];
            if (!_formulas.TryGetValue(key, out var formula)) return stat.Value;
            if (!_working.Add(key)) throw new InvalidOperationException($"The formula for '{key}' depends on itself.");
            try { return stat.ValueFrom(formula(this)); }
            finally { _working.Remove(key); }
        }

        public void Add(TKey key, Modifier modifier) => this[key].Add(modifier);

        /// <summary>Takes away everything one source did, on every stat. Returns how many modifiers there were.</summary>
        public int RemoveFrom(object source)
        {
            int removed = 0;
            foreach (var stat in _stats.Values) removed += stat.RemoveFrom(source);
            return removed;
        }

        /// <summary>Lets time pass for every modifier that does not last forever.</summary>
        public void Tick(float time)
        {
            foreach (var stat in _stats.Values) stat.Tick(time);
        }
    }
}
