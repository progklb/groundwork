using System;
using System.Collections.Generic;
using System.Linq;

namespace Groundwork.Currency
{
    /// <summary>
    /// How much there is of each of several things, such as 5 gold and 2 wood. It is used for prices, rewards and what a wallet holds.
    /// It never changes: adding or taking away gives a new one. Anything it does not mention counts as 0.
    /// </summary>
    public sealed class Amounts<TKey> : IEquatable<Amounts<TKey>>
    {
        public static readonly Amounts<TKey> None = new Amounts<TKey>(new TKey[0], new long[0]);

        // Two short arrays, because a price rarely has more than a few parts. They stay in the order things were added in.
        private readonly TKey[] _keys;
        private readonly long[] _counts;

        private Amounts(TKey[] keys, long[] counts) { _keys = keys; _counts = counts; }

        public static Amounts<TKey> Of(TKey key, long count) => None.With(key, count);

        /// <summary>Makes amounts from pairs, adding up any that share a key.</summary>
        public static Amounts<TKey> Of(params (TKey key, long count)[] parts)
            => parts.Aggregate(None, (sum, part) => sum.With(part.key, checked(sum[part.key] + part.count)));

        public long this[TKey key]
        {
            get
            {
                int i = IndexOf(key);
                return i < 0 ? 0 : _counts[i];
            }
        }

        /// <summary>The things there are any of, in the order they were added.</summary>
        public IReadOnlyList<TKey> Keys => _keys;

        /// <summary>True when there is nothing at all.</summary>
        public bool IsEmpty => _keys.Length == 0;

        /// <summary>True when something is below 0, as when more was taken than there was.</summary>
        public bool HasDebt => _counts.Any(c => c < 0);

        /// <summary>The same, but with this much of one thing.</summary>
        public Amounts<TKey> With(TKey key, long count)
        {
            int i = IndexOf(key);
            if (i < 0) return count == 0 ? this : new Amounts<TKey>(_keys.Append(key).ToArray(), _counts.Append(count).ToArray());
            if (count == 0) return new Amounts<TKey>(_keys.Where((_, k) => k != i).ToArray(), _counts.Where((_, k) => k != i).ToArray());
            var counts = (long[])_counts.Clone();
            counts[i] = count;
            return new Amounts<TKey>(_keys, counts);
        }

        /// <summary>True when there is enough of everything the price asks for.</summary>
        public bool Covers(Amounts<TKey> price) => (this - price).Below().IsEmpty;

        /// <summary>What is still missing to pay the price. It is empty when there is enough.</summary>
        public Amounts<TKey> ShortfallFor(Amounts<TKey> price) => (this - price).Below();

        /// <summary>Only the parts above 0.</summary>
        public Amounts<TKey> Above() => Each(c => Math.Max(0, c));

        /// <summary>How far below 0 each part is, as positive counts.</summary>
        public Amounts<TKey> Below() => Each(c => checked(Math.Max(0, -c)));

        /// <summary>Multiplies every count and rounds down, for refunds, discounts and losses.</summary>
        public Amounts<TKey> Scaled(double factor) => Each(c => checked((long)Math.Floor(c * factor)));

        public static Amounts<TKey> operator +(Amounts<TKey> a, Amounts<TKey> b)
            => b._keys.Aggregate(a, (sum, key) => sum.With(key, checked(sum[key] + b[key])));

        public static Amounts<TKey> operator -(Amounts<TKey> a, Amounts<TKey> b)
            => b._keys.Aggregate(a, (sum, key) => sum.With(key, checked(sum[key] - b[key])));

        public static Amounts<TKey> operator *(Amounts<TKey> a, long times) => a.Each(c => checked(c * times));

        /// <summary>Equal when every count is the same, whatever order they were added in.</summary>
        public bool Equals(Amounts<TKey>? other)
            => other is not null && other._keys.Length == _keys.Length && _keys.All(k => other[k] == this[k]);

        public override bool Equals(object? obj) => Equals(obj as Amounts<TKey>);

        public override int GetHashCode()
        {
            int hash = 0;
            for (int i = 0; i < _keys.Length; i++) hash ^= HashCode.Combine(_keys[i], _counts[i]);
            return hash;
        }

        public override string ToString() => IsEmpty ? "nothing" : string.Join(", ", _keys.Select((k, i) => $"{_counts[i]} {k}"));

        private Amounts<TKey> Each(Func<long, long> change)
            => _keys.Aggregate(None, (sum, key) => sum.With(key, change(this[key])));

        private int IndexOf(TKey key)
        {
            var comparer = EqualityComparer<TKey>.Default;
            for (int i = 0; i < _keys.Length; i++) if (comparer.Equals(_keys[i], key)) return i;
            return -1;
        }
    }
}
