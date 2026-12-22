# Logging

A small log with levels and topics. It doesn't know where it writes, so the same game code can log to Unity, to Godot or to a test.

```csharp
var log = new Log();
log.Written += entry => Console.WriteLine(entry);    // or Debug.Log(entry.ToString()) in Unity
log.SetLevel("ai", LogLevel.Debug);                  // look closely at one system

var ai = log.For("ai");
ai.Debug("The wolf gives up the chase.");            // [Debug] ai: The wolf gives up the chase.
```
