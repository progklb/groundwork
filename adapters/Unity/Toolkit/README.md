# Toolkit for Unity

Ready-made components for things that most games need. Add them from **Add Component > Groundwork**.

| You want | Use |
| --- | --- |
| Sounds that don't repeat themselves | A `ClipBank` asset, played by a `ClipPlayer` |
| Footsteps that may overlap | A `ClipBank` with an interval |
| Other footsteps on gravel | A `ClipZone` with another bank, on a trigger |
| A camera that follows, in 2D or 3D | `FollowTarget`, and `KeepInside` to stay on the map |
| A background that drifts behind the scene | `MirrorCamera` |
| Something that floats or turns | `Bob`, `Spin` |
| A tutorial, menu or cutscene without code | `StateGraph`, with a `StateNode` on a child object for each step |
| An animation during one of those steps | `AnimatorBool`, beside the `StateNode` |
| To hear about collisions or animation events | `CollisionEvents`, `AnimationEvents` |
| One of something that everything can reach | `Singleton<T>`, see below |
| Puffs, splashes and sparkles | `Bursts.Create(parent, material)` |

## Settings to tune while you play

```csharp
public sealed class JumpSettings : SettingsAsset<JumpSettings>
{
    [Note("Above 12 the player can skip the second level.", isWarning: true)]
    public float Height = 8f;
}

float height = JumpSettings.Instance.Height;
```

**Tools > Groundwork > Create Missing Settings** makes the asset.

## A log you can filter

```csharp
private static readonly TopicLog Log = GameLog.For("ai");

Log.Debug("The wolf gives up the chase.");
Log.Assert(wolf.IsAlive, "A dead wolf is hunting.");
```

This is [Logging](../../../src/Core/Logging) connected to Unity's console. The `LogSettings` asset sets how much you see, for
everything and for single topics, and you can change it while the game runs. A finished game only logs warnings and errors,
unless you choose otherwise.

## One of something

```csharp
[SingletonOptions(CreatesItself = true, SurvivesScenes = true)]
public sealed class Music : Singleton<Music>
{
    protected override void Setup() { }       // instead of Awake
    protected override void Teardown() { }    // instead of OnDestroy
}

Music.Instance.Play();
if (Music.Exists) Music.Instance.Stop();      // in OnDisable and OnDestroy, where it may be gone already
```

- It is ready in any Awake, whichever object wakes up first.
- A second one removes itself, and none is made while the game closes.
- Without the options it belongs to its scene.

Use it for what there truly is one of, and hand everything else what it needs. For values to tune, use `SettingsAsset<T>`.

## In the Tools menu

- **Layout** puts the selected objects in rows or columns, for example to compare models.
- **Snap To Ground** drops them onto whatever is below.
- **Time Scale** slows the game down, speeds it up or pauses it.
