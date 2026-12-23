# Names

Invents names for people, places and things, from rules or from examples.

```csharp
var names = new Grammar()
    .Add("elf", "{start}{middle?0.6}{end}")
    .Add("start", "Ae", "Cel", "Gal", "Mir")
    .Add("middle", "la", "ri", "nor")
    .Add("end", "wen", "riel", "dor")
    .Add("sword", "{Foe}bane", "the Sorrow of {foe}s");

names.Invent(rng, "elf");                        // "Celriwen"
names.Invent(rng, "sword", ("foe", "troll"));    // "Trollbane"

var stars = new NameModel(new[] { "Altair", "Antares", "Capella", "Deneb", "Rigel", "Vega" /* ... */ });
stars.Invent(rng);                               // something new that sounds like a star

var book = new NameBook();
book.Take(() => names.Invent(rng, "elf"));       // never the same one twice
```

| You have | Use |
| --- | --- |
| Pieces to combine, or whole sentences | `Grammar` |
| A list of names to imitate | `NameModel` |
| Names that must be unique | `NameBook`, with either of them |

- The same seed gives the same names.
- A `Grammar` can write more than names, such as rumours, titles or shop signs.
