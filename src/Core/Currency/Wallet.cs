using System;

namespace Groundwork.Currency
{
    /// <summary>What someone holds. It can never go below 0: a payment happens in full or not at all.</summary>
    public sealed class Wallet<TKey>
    {
        public Amounts<TKey> Held { get; private set; }

        /// <summary>Raised after every change, with what was held before and what is held now.</summary>
        public event Action<Amounts<TKey>, Amounts<TKey>>? Changed;

        public Wallet() : this(Amounts<TKey>.None) { }

        public Wallet(Amounts<TKey> held)
        {
            if (held.HasDebt) throw new ArgumentException($"A wallet cannot start with a debt ({held}).", nameof(held));
            Held = held;
        }

        public long this[TKey key] => Held[key];

        public void Add(TKey key, long count) => Add(Amounts<TKey>.Of(key, count));

        /// <summary>Puts something in. To take something out, use <see cref="TryPay(Amounts{TKey})"/>.</summary>
        public void Add(Amounts<TKey> amounts)
        {
            if (amounts.HasDebt) throw new ArgumentException($"Only amounts above 0 can be added ({amounts}). Use TryPay to take something out.", nameof(amounts));
            Set(Held + amounts);
        }

        public bool CanPay(Amounts<TKey> price) => Held.Covers(Price(price));

        /// <summary>Whether the bill can be paid. Its refunds count towards its costs.</summary>
        public bool CanPay(Bill<TKey> bill) => !After(bill).HasDebt;

        /// <summary>Pays the whole price, or changes nothing and returns false.</summary>
        public bool TryPay(Amounts<TKey> price)
        {
            if (!CanPay(price)) return false;
            Set(Held - price);
            return true;
        }

        /// <summary>Settles the whole bill, or changes nothing and returns false.</summary>
        public bool TryPay(Bill<TKey> bill)
        {
            if (!CanPay(bill)) return false;
            Set(After(bill));
            return true;
        }

        /// <summary>Takes up to this much of one thing, and returns how much that was. Useful for theft and leaks.</summary>
        public long TakeUpTo(TKey key, long count)
        {
            long taken = Math.Min(Held[key], Math.Max(0, count));
            Set(Held.With(key, Held[key] - taken));
            return taken;
        }

        /// <summary>What would be held after the bill. A part can be below 0 when the bill cannot be paid.</summary>
        public Amounts<TKey> After(Bill<TKey> bill) => Held + bill.Refund - bill.Cost;

        private void Set(Amounts<TKey> held)
        {
            var before = Held;
            if (held.Equals(before)) return;
            Held = held;
            Changed?.Invoke(before, held);
        }

        private static Amounts<TKey> Price(Amounts<TKey> price)
            => price.HasDebt ? throw new ArgumentException($"A price cannot be below 0 ({price}).", nameof(price)) : price;

        public override string ToString() => Held.ToString();
    }
}
