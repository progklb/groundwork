using Groundwork.Currency;
using Xunit;

namespace Groundwork.Tests;

public class CurrencyTests
{
    private enum Coin { Gold, Wood, Gem }

    private static Amounts<Coin> Some(long gold = 0, long wood = 0, long gem = 0) => Amounts<Coin>.Of((Coin.Gold, gold), (Coin.Wood, wood), (Coin.Gem, gem));

    [Fact]
    public void Amounts_AddTakeAwayAndMultiply()
    {
        Assert.Equal(Some(5, 7), Some(2, 3) + Some(3, 4));
        Assert.Equal(Some(-1, 3), Some(2, 3) - Some(3));
        Assert.Equal(Some(6, 9), Some(2, 3) * 3);
        Assert.Equal(Some(2, 1), Some(5, 3).Scaled(0.5));
        Assert.Equal(3, Amounts<Coin>.Of((Coin.Gem, 1), (Coin.Gem, 2))[Coin.Gem]);
        Assert.Equal(0, Some(1)[Coin.Gem]);
    }

    [Fact]
    public void Amounts_AreEqual_WhateverOrderTheyWereAddedIn()
    {
        var a = Amounts<string>.Of(("gold", 1), ("wood", 2));
        var b = Amounts<string>.Of(("wood", 2), ("stone", 0), ("gold", 1));
        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, a.With("gold", 2));
        Assert.True((a - b).IsEmpty);
        Assert.Equal("1 gold, 2 wood", a.ToString());
    }

    [Fact]
    public void Amounts_NeverChange()
    {
        var price = Some(5);
        _ = price.With(Coin.Gold, 9) + Some(1);
        Assert.Equal(5, price[Coin.Gold]);
    }

    [Fact]
    public void AnOverflow_IsAnError() => Assert.Throws<OverflowException>(() => Some(long.MaxValue) + Some(1));

    [Fact]
    public void Covers_NeedsEnoughOfEverything()
    {
        Assert.True(Some(5, 5).Covers(Some(5, 1)));
        Assert.False(Some(100, 1).Covers(Some(1, 2)));
        Assert.Equal(Some(0, 1), Some(100, 1).ShortfallFor(Some(1, 2)));
        Assert.True(Some(1).Covers(Amounts<Coin>.None));
    }

    [Fact]
    public void AWallet_PaysInFull_OrNotAtAll()
    {
        var wallet = new Wallet<Coin>(Some(10, 1));
        Assert.False(wallet.TryPay(Some(5, 2)));
        Assert.Equal(Some(10, 1), wallet.Held);
        Assert.True(wallet.TryPay(Some(10, 1)));
        Assert.True(wallet.Held.IsEmpty);
    }

    [Fact]
    public void AWallet_SaysWhenItChanges_AndOnlyThen()
    {
        var wallet = new Wallet<Coin>();
        var seen = new List<string>();
        wallet.Changed += (before, now) => seen.Add($"{before} > {now}");
        wallet.Add(Coin.Gold, 5);
        wallet.Add(Coin.Gold, 0);
        wallet.TryPay(Some(9));
        wallet.TryPay(Some(2));
        Assert.Equal(new[] { "nothing > 5 Gold", "5 Gold > 3 Gold" }, seen);
    }

    [Fact]
    public void AWallet_CannotBeTrickedWithNegativeAmounts()
    {
        var wallet = new Wallet<Coin>(Some(5));
        Assert.Throws<ArgumentException>(() => wallet.TryPay(Some(-5)));
        Assert.Throws<ArgumentException>(() => wallet.Add(Some(-5)));
        Assert.Throws<ArgumentException>(() => new Wallet<Coin>(Some(-1)));
        Assert.Equal(0, wallet.TakeUpTo(Coin.Gold, -3));
        Assert.Equal(5, wallet.TakeUpTo(Coin.Gold, 8));
        Assert.True(wallet.Held.IsEmpty);
    }

    [Fact]
    public void ABill_LetsRefundsPayForCosts()
    {
        var wallet = new Wallet<Coin>(Some(3));
        var bill = Bill<Coin>.Empty.Plus(Some(5)).Refunding(Some(2, 4));
        Assert.Equal(Some(3), bill.Owed);
        Assert.Equal(Some(0, 4), bill.Returned);
        Assert.True(wallet.CanPay(bill));
        Assert.False(wallet.CanPay(bill.Plus(Some(1))));
        Assert.Equal(-1, wallet.After(bill.Plus(Some(1)))[Coin.Gold]);
        Assert.True(wallet.TryPay(bill));
        Assert.Equal(Some(0, 4), wallet.Held);
    }
}
