# Timing

Timers, cooldowns, schedules and fixed steps. They only move when you tell them how much time has passed, so pausing, slow motion
and tests are easy.

```csharp
var dash = new Cooldown(1.5f);
dash.Update(deltaTime);
if (dashPressed && dash.TryUse()) Dash();

var later = new Scheduler();
later.After(3f, OpenDoor);
var drip = later.Every(0.5f, Drip);
later.Update(deltaTime);
drip.Dispose();

var step = new FixedStep(stepsPerSecond: 30);
for (int i = step.Update(deltaTime); i > 0; i--) world.Tick();
```

- **`Timer`** says how often it finished, so a repeating one misses nothing after a slow frame.
- **`FixedStep.Progress`** helps to draw smoothly between two steps.
