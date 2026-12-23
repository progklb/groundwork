# Logging

A small log with levels and topics. It doesn't know where it writes, so the same game code can log to Unity, to Godot or to a test.

```csharp
var log = new Log();
log.Written += entry => Console.WriteLine(entry);
log.SetLevel("ai", LogLevel.Debug);                  // look closely at one system

var ai = log.For("ai");
ai.Debug("The wolf gives up the chase.");            // [Debug] ai: The wolf gives up the chase.
ai.Assert(wolf.IsAlive, "A dead wolf is hunting.");  // an error, if it's dead
```

In Unity, `GameLog` in the [Toolkit](../../../adapters/Unity/Toolkit) writes to the console, with the levels in the Inspector.
