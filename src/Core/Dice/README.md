# Dice

Dice rolls and d20 checks for games with tabletop rules.

```csharp
var rng = new Rng(seed);
var sword = DiceRoll.Parse("1d8+2");

if (Checks.Roll(rng, modifier: 3, difficulty: 15, Edge.Advantage).Success)
    goblin.Hurt(sword.Roll(rng));
```

- **`DiceRoll`** knows its `Min`, `Max` and `Average`, which helps with balancing and tooltips.
- **`Checks.Probability`** gives the chance of success, so an AI or a player can weigh a risk.
