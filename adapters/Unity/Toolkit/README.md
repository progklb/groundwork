# Toolkit for Unity

Ready-made components for things that most games need. Add them from **Add Component > Groundwork**.

| You want | Use |
| --- | --- |
| Sounds that don't repeat themselves | A `ClipBank` asset, played by a `ClipPlayer` |
| Other footsteps on gravel | A `ClipZone` with another bank, on a trigger |
| A camera that follows, in 2D or 3D | `FollowTarget`, and `KeepInside` to stay on the map |
| A background that drifts behind the scene | `MirrorCamera` |
| Something that floats or turns | `Bob`, `Spin` |
| A tutorial, menu or cutscene without code | `StateGraph`, with a `StateNode` on a child object for each step |
| To hear about collisions or animation events | `CollisionEvents`, `AnimationEvents` |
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

## In the Tools menu

- **Layout** puts the selected objects in rows.
- **Snap To Ground** drops them onto whatever is below.
- **Time Scale** slows the game down, speeds it up or pauses it.
