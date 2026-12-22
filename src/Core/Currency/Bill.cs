namespace Groundwork.Currency
{
    /// <summary>
    /// Changes the player is still trying out, before anything is paid. Costs and refunds are kept apart, so that a shop or an
    /// editor can show both. It never changes: each call gives a new bill.
    /// </summary>
    public sealed class Bill<TKey>
    {
        public static readonly Bill<TKey> Empty = new Bill<TKey>(Amounts<TKey>.None, Amounts<TKey>.None);

        public Amounts<TKey> Cost { get; }
        public Amounts<TKey> Refund { get; }

        public Bill(Amounts<TKey> cost, Amounts<TKey> refund) { Cost = cost; Refund = refund; }

        public Bill<TKey> Plus(Amounts<TKey> cost) => new Bill<TKey>(Cost + cost, Refund);
        public Bill<TKey> Refunding(Amounts<TKey> refund) => new Bill<TKey>(Cost, Refund + refund);

        /// <summary>What is left to pay once refunds are taken off.</summary>
        public Amounts<TKey> Owed => (Cost - Refund).Above();

        /// <summary>What comes back once costs are taken off.</summary>
        public Amounts<TKey> Returned => (Refund - Cost).Above();

        public override string ToString() => $"owes {Owed}, gets back {Returned}";
    }
}
