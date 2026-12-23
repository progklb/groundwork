# Saves

Saves an object and everything it refers to: private state, cycles and shared references included. You don't write a save class.

```csharp
var settings = new GraphSettings(typeof(World).Assembly);   // only these types are ever created
var store = SaveStore.ForGame("MyGame");

store.Save("autumn", new SaveInfo { Title = "Before the war" }, s => GraphWriter.Write(s, world, settings));

World loaded = null;
store.Load("autumn", (info, s) => loaded = GraphReader.Read<World>(s, settings), out bool fromBackup);
```

- **Nothing is lost to a crash.** A save replaces the old one only once it is complete, and the old one is kept as a backup.
- **Old saves still load.** New fields keep their starting values and removed ones are skipped. Tell it about new names:
  `settings.Renamed("Game.Hero.Might", "Game.Hero.Strength")`.
- **Moving a type to another namespace renames it.** Types inside it need their own entry, such as `Game.Map+Entry`.
- **Code cannot be saved.** Fields that hold delegates and events are left out, so connect them in constructors.
- **Dictionaries and sets keep the way they compare,** such as `StringComparer.OrdinalIgnoreCase`. Keep a comparer of your own in a
  static field, so that it can be saved by name.
- **A class whose constructor needs parameters is loaded without it.** Its `[NonSerialized]` fields then start as null or 0, whatever
  the code says. Fill them when they are first needed, or give the class a private constructor without parameters.

It relies on reflection. Unity's IL2CPP builds can strip fields that only reflection uses, and this has not been tested there.
