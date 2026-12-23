using System.Runtime.InteropServices.JavaScript;
using Groundwork.Foundation;
using Groundwork.Logging;

namespace Groundwork.Site;

/// <summary>A busy dungeon that has a lot to say.</summary>
public static partial class LoggingDemo
{
    private static readonly string[] Topics = { "goblins", "traps", "music" };

    private static readonly (int Topic, LogLevel Level, string Text)[] Chatter =
    {
        (0, LogLevel.Debug, "Grub picks a new spot to stand."), (0, LogLevel.Debug, "Path to the kitchen: 14 steps."), (0, LogLevel.Info, "Snik found a shiny button."),
        (0, LogLevel.Info, "Two goblins started a card game."), (0, LogLevel.Warning, "Grub has nowhere to sleep."), (0, LogLevel.Error, "Snik is stuck in a wall."),
        (1, LogLevel.Debug, "Spike trap re-armed."), (1, LogLevel.Info, "A pressure plate clicked."), (1, LogLevel.Warning, "The boulder is low on momentum."), (1, LogLevel.Error, "A trap door opened onto nothing."),
        (2, LogLevel.Debug, "Bar 12, strings fade in."), (2, LogLevel.Info, "Now playing: Mushroom Waltz."), (2, LogLevel.Warning, "Two drummers on one drum."), (2, LogLevel.Error, "Missing tune: Boss Battle."),
    };

    private static readonly Log Log = new() { MinimumLevel = LogLevel.Debug };
    private static readonly TopicLog[] Logs = Topics.Select(Log.For).ToArray();
    private static readonly List<string> Lines = new();
    private static readonly Rng Rng = new(5);

    static LoggingDemo() => Log.Written += e => Lines.Add($"{e.Level}|{e.Topic}|{e.Message}");

    [JSExport] internal static string[] TopicNames() => Topics;
    [JSExport] internal static string[] Levels() => Enum.GetNames<LogLevel>();
    [JSExport] internal static void SetLevel(int topic, int level) => Log.SetLevel(Topics[topic], (LogLevel)level);

    /// <summary>Lets something happen in the dungeon, and returns the lines that got through.</summary>
    [JSExport]
    internal static string[] Step()
    {
        Lines.Clear();
        var (topic, level, text) = Rng.PickWeighted(Chatter, c => 4 - (int)c.Level);
        var log = Logs[topic];
        if (level == LogLevel.Debug) log.Debug(text);
        else if (level == LogLevel.Info) log.Info(text);
        else if (level == LogLevel.Warning) log.Warning(text);
        else log.Error(text);
        return Lines.ToArray();
    }
}
