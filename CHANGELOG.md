# Changelog

## 0.19.1 (2026-12-23)

- **Events:** publishing a value type makes no garbage in Debug builds either. `dotnet test` failed on this unless it ran with `-c Release`.

## 0.19.0 (2026-12-23)

The last useful parts of utilities-unity, which can now be archived.

- **Toolkit for Unity:** `GameLog` connects Logging to Unity's console, with a `LogSettings` asset to filter it.
- **Toolkit for Unity:** `Singleton<T>`, which is ready before its Awake, removes doubles, and can create itself or survive scene changes.
- **Toolkit for Unity:** clips that overlap (`ClipBank.Interval`), `AnimatorBool`, and an Inspector field for `FloatRange`.
- **Toolkit for Unity:** the Layout window also fills by column, and from a position you type.
- **Toolkit for Unity:** the components are in groups in the Add Component menu. Components you already placed keep working.
- **Logging:** `TopicLog.Assert` and `Log.ClearLevels`.
- **Foundation:** `FloatRange`.
- **Saves:** a dictionary or set that compares in the usual way is loaded like that, even if the constructor makes one that doesn't.

## 0.18.0 (2026-12-23)

- **Toolkit and Sound for Unity** name the Unity modules they use. Toolkit didn't compile in a project without Physics 2D, such as one made from the 3D (URP) template.
- **Saves:** dictionaries and sets keep the way they compare. A set that ignored case started to care about it after loading, unless a constructor had made it. Saves from older versions still load, but older versions can't read saves from this one.
- **Saves, Breaking:** a dictionary or set with a comparer of your own is refused when saving, unless that comparer is in a static field.
- **Pathfinding:** a `GridPathfinder` that comes from a save works again. It threw a `NullReferenceException`.
- **Stats:** a `Modifier` that runs out can be on several stats, or be used again. Each stat counts down for itself, so to see how long one still lasts, look in `Stat.Modifiers` and not at the modifier you added.

## 0.17.0 (2026-12-23)

- **Toolkit for Unity:** clip banks, cameras that follow or mirror, small movement components, a state machine for the Inspector, settings assets, particle bursts, and editor tools. New. It brings together the best of utilities-unity and the Core folder of from-cells.
- **Foundation:** `ShuffleBag` hands out items in a random order without repeating itself.

## 0.16.0 (2026-12-23)

- **Names:** a grammar that builds names from rules, a model that learns from examples, and a book that keeps them unique. New. It can replace the name generators in Fantasy Sim and from-cells.

## 0.15.0 (2026-12-22)

- **Evolution:** a genetic algorithm for genomes or anything else, and the first package that combines others. New.

## 0.14.0 (2026-12-22)

- **Logging:** a log that can write anywhere. It replaces the one in utilities-unity, which could only write to Unity.

## 0.13.0 (2026-12-22)

- **Motion:** springs, easings, tweens and smooth following. The spring and two of the easings come from from-cells.

## 0.12.0 (2026-12-22)

- **Timing:** timers, cooldowns, a scheduler and fixed steps, all in game time. It replaces the timers in utilities-unity.

## 0.11.0 (2026-12-22)

- **StateMachine:** states with rules, timeouts and machines inside machines. It replaces the idea in utilities-unity, without needing Unity.

## 0.10.0 (2026-12-22)

- **Stats:** stats with timed modifiers and formulas, and meters for health, mana or fuel. New.

## 0.9.0 (2026-12-22)

- **Dice:** dice rolls, and d20 checks with advantage and odds. From Fantasy Sim, where the type is called `Dice` instead of `DiceRoll`.

## 0.8.0 (2026-12-22)

- **Events:** an event bus for any type of event, with base types, one-off subscriptions and events held for later. From Fantasy Sim.

## 0.7.0 (2026-12-22)

- **Pathfinding:** A* for grids and for any graph, and distance fields for crowds. The grid search comes from Fantasy Sim.

## 0.6.0 (2026-12-22)

- **Currency:** amounts, wallets and bills in any number of currencies. The idea comes from the nutrients in from-cells.

## 0.5.0 (2026-12-22)

- **Needs:** needs such as hunger or fuel, with urgency, harm and wellbeing. From Fantasy Sim, without its own list of needs.

## 0.4.0 (2026-12-22)

- **Genetics:** genomes that can be crossed, divided, mutated and compared, and what is typical of a population. From Fantasy Sim.

## 0.3.0 (2026-12-22)

- **UtilityAI:** agents that choose actions by scoring them, with response curves, momentum and varied choices. From Fantasy Sim.

## 0.2.0 (2026-12-22)

- **Geometry:** low-poly solids, batches of boxes and stones, faceted 2D shapes, and an .obj writer. From From Cells.
- **Geometry for Unity:** turns them into Unity meshes, and lets the batches take Unity's vectors, matrices and colours.

## 0.1.0 (2026-12-22)

The first packages.

- **Foundation:** seeded random numbers, value noise, grid points and an ordered map. From Fantasy Sim.
- **Saves:** whole object graphs, named saves, backups, and upgrades of old saves. From Fantasy Sim, where it was called Keepsake.
- **Sound:** sounds described as recipes and rendered to samples, and a .wav writer. From From Cells.
- **Sound for Unity:** recipes as AudioClips, and an Inspector with headings and tooltips.
