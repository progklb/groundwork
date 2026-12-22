using System;
using System.Collections;
using System.Collections.Generic;

namespace Groundwork.Needs
{
    /// <summary>
    /// All the needs of one individual. It runs them down together and adds up the harm done by critical ones.
    /// </summary>
    public sealed class NeedSet : IEnumerable<Need>
    {
        private readonly Dictionary<string, Need> _needs = new Dictionary<string, Need>();
        private readonly List<Need> _ordered = new List<Need>();

        public NeedSet() { }

        public NeedSet(IEnumerable<NeedDefinition> definitions, float initial = 1f)
        {
            foreach (var d in definitions) Add(new Need(d, initial));
        }

        public void Add(Need need)
        {
            if (_needs.ContainsKey(need.Definition.Key))
                throw new InvalidOperationException($"There is already a need called '{need.Definition.Key}'.");
            _needs[need.Definition.Key] = need;
            _ordered.Add(need);
        }

        public bool Has(NeedDefinition def) => _needs.ContainsKey(def.Key);

        public Need this[NeedDefinition def] => _needs[def.Key];

        public Need? TryGet(NeedDefinition def) => _needs.TryGetValue(def.Key, out var n) ? n : null;

        /// <summary>How satisfied a need is, or 1 for one this individual does not have.</summary>
        public float Satisfaction(NeedDefinition def) => _needs.TryGetValue(def.Key, out var n) ? n.Satisfaction : 1f;

        /// <summary>How urgent a need is, or 0 for one this individual does not have.</summary>
        public float Urgency(NeedDefinition def) => _needs.TryGetValue(def.Key, out var n) ? n.Urgency : 0f;

        /// <summary>
        /// Lets time pass for every need, and returns the harm done by those that are critical. The modifier can speed up or slow
        /// down each one, for example when warmth is lost faster in the cold.
        /// </summary>
        public float Tick(float time, Func<Need, float>? modifier = null)
        {
            float harm = 0f;
            foreach (var need in _ordered)
            {
                float m = modifier == null ? 1f : modifier(need);
                need.Decay(time, m);
                if (need.IsCritical) harm += need.Definition.HarmRate * time;
            }
            return harm;
        }

        /// <summary>The need that matters most right now, by urgency and weight.</summary>
        public Need? MostUrgent()
        {
            Need? best = null;
            float bestScore = -1f;
            foreach (var n in _ordered)
            {
                float s = n.Urgency * n.Definition.Weight;
                if (s > bestScore) { best = n; bestScore = s; }
            }
            return best;
        }

        /// <summary>How well off this individual is overall, from 0 to 1: the average satisfaction, by weight.</summary>
        public float Wellbeing
        {
            get
            {
                float total = 0f, weights = 0f;
                foreach (var n in _ordered) { total += n.Satisfaction * n.Definition.Weight; weights += n.Definition.Weight; }
                return weights <= 0f ? 1f : total / weights;
            }
        }

        public IEnumerator<Need> GetEnumerator() => _ordered.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
