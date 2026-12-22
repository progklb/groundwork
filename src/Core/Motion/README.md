# Motion

Springs, easing and tweens that make things feel alive.

```csharp
Spring squash = new Spring(0f);

squash.Velocity += 18f;                                   // something hit it
squash.Update(target: 0f, stiffness: 170f, damping: 11f, deltaTime);
SetScale(1f + squash.Value);

var pop = new Tween(0f, 1f, duration: 0.35f, Ease.OutBack);
SetSize(pop.Update(deltaTime));

cameraX = Follow.Smoothly(cameraX, player.X, halfLife: 0.15f, deltaTime);
```

| You want | Use |
| --- | --- |
| Bounce, and a target that keeps moving | `Spring` |
| A set time from start to end | `Tween` with an `Ease` |
| To trail after something | `Follow` |

They all work on single numbers. For a position, use one for each axis.
