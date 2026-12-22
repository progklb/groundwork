# Currency

Prices, wallets and bills in any number of currencies. It works just as well for wood and stone, nutrients, mana or ammunition.

```csharp
enum Coin { Gold, Wood }

var wallet = new Wallet<Coin>(Amounts<Coin>.Of(Coin.Gold, 20));
var house = Amounts<Coin>.Of((Coin.Gold, 10), (Coin.Wood, 5));

wallet.TryPay(house);                 // false, and nothing was taken
wallet.Held.ShortfallFor(house);      // 5 Wood
wallet.Changed += (before, now) => hud.Show(now);
```

- **`Amounts`** never change and use whole numbers, so nothing is lost to rounding. An overflow is an error, not a wrong number.
- **`Wallet`** pays in full or not at all, so it can never go below 0.
- **`Bill`** collects costs and refunds while the player is still deciding, as in a shop or a creature editor.
- **The key** can be an enum, a string or any type of your own.
