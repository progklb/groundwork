using System.Runtime.InteropServices.JavaScript;
using Groundwork.Currency;

namespace Groundwork.Site;

/// <summary>A market stall that trades in three currencies.</summary>
public static partial class CurrencyDemo
{
    private enum Coin { Gold, Wood, Amber }

    private static readonly (string Name, Amounts<Coin> Price)[] Goods =
    {
        ("Shovel", Of(4, 2)), ("Lantern", Of(6, 0, 1)), ("Ladder", Of(0, 8)), ("Pet rock", Of(1)), ("Crown", Of(20, 0, 3)),
    };

    private static readonly int[] Owned = new int[Goods.Length];
    private static Wallet<Coin> _wallet = new();

    private static Amounts<Coin> Of(long gold = 0, long wood = 0, long amber = 0) => Amounts<Coin>.Of((Coin.Gold, gold), (Coin.Wood, wood), (Coin.Amber, amber));

    [JSExport]
    internal static void Start()
    {
        _wallet = new Wallet<Coin>(Of(18, 11, 2));
        Array.Clear(Owned);
    }

    [JSExport] internal static string[] Names() => Goods.Select(g => g.Name).ToArray();
    [JSExport] internal static int[] Held() => Enum.GetValues<Coin>().Select(c => (int)_wallet[c]).ToArray();
    [JSExport] internal static int[] Have() => Owned;

    /// <summary>The price of each thing, three numbers at a time.</summary>
    [JSExport] internal static int[] Prices() => Goods.SelectMany(g => Enum.GetValues<Coin>().Select(c => (int)g.Price[c])).ToArray();

    [JSExport]
    internal static string Buy(int item)
    {
        var (name, price) = Goods[item];
        if (!_wallet.TryPay(price)) return $"Not enough for the {name.ToLowerInvariant()}. Still missing: {_wallet.Held.ShortfallFor(price).ToString().ToLowerInvariant()}. Nothing was taken.";
        Owned[item]++;
        return $"Bought: {name.ToLowerInvariant()}.";
    }

    /// <summary>Sells something back for half its price, rounded down.</summary>
    [JSExport]
    internal static string Sell(int item)
    {
        if (Owned[item] == 0) return "You don't have one to sell.";
        Owned[item]--;
        var refund = Goods[item].Price.Scaled(0.5);
        _wallet.Add(refund);
        return $"Sold: {Goods[item].Name.ToLowerInvariant()}, for {refund.ToString().ToLowerInvariant()}.";
    }

    [JSExport]
    internal static string Dig()
    {
        _wallet.Add(Of(3, 2, 1));
        return "You dug up 3 gold, 2 wood and 1 amber.";
    }
}
