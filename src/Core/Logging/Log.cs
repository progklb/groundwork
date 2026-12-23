using System;
using System.Collections.Generic;

namespace Groundwork.Logging
{
    public enum LogLevel { Debug, Info, Warning, Error }

    /// <summary>One line in the log.</summary>
    public readonly struct LogEntry
    {
        public readonly LogLevel Level;
        /// <summary>The part of the game it is about, such as "audio".</summary>
        public readonly string Topic;
        public readonly string Message;

        public LogEntry(LogLevel level, string topic, string message) { Level = level; Topic = topic; Message = message; }

        public override string ToString() => $"[{Level}] {Topic}: {Message}";
    }

    /// <summary>
    /// Collects what the parts of a game have to say, and passes on what you want to see. It writes nowhere by itself: listen to
    /// <see cref="Written"/> and send it to a console, a file or an engine.
    /// </summary>
    public sealed class Log
    {
        private readonly Dictionary<string, LogLevel> _levels = new Dictionary<string, LogLevel>();

        /// <summary>Anything below this is left out, unless its topic has a level of its own.</summary>
        public LogLevel MinimumLevel { get; set; } = LogLevel.Info;

        /// <summary>Raised for each entry that passes.</summary>
        public event Action<LogEntry>? Written;

        /// <summary>Shows more or less of one topic than of the rest, for example to look closely at one system.</summary>
        public void SetLevel(string topic, LogLevel minimum) => _levels[topic] = minimum;

        /// <summary>Makes every topic use <see cref="MinimumLevel"/> again.</summary>
        public void ClearLevels() => _levels.Clear();

        /// <summary>Whether an entry would go anywhere. Ask first when the message takes work to make.</summary>
        public bool IsOn(LogLevel level, string topic)
            => Written != null && level >= (_levels.TryGetValue(topic, out var own) ? own : MinimumLevel);

        public void Write(LogLevel level, string topic, string message)
        {
            if (IsOn(level, topic)) Written?.Invoke(new LogEntry(level, topic, message));
        }

        /// <summary>A log for one part of the game, so that it does not have to repeat its topic.</summary>
        public TopicLog For(string topic) => new TopicLog(this, topic);
    }

    /// <summary>Writes to a log about one topic. Hand it to the system that uses it.</summary>
    public sealed class TopicLog
    {
        private readonly Log _log;

        public string Topic { get; }

        internal TopicLog(Log log, string topic) { _log = log; Topic = topic; }

        public void Debug(string message) => _log.Write(LogLevel.Debug, Topic, message);
        public void Info(string message) => _log.Write(LogLevel.Info, Topic, message);
        public void Warning(string message) => _log.Write(LogLevel.Warning, Topic, message);
        public void Error(string message) => _log.Write(LogLevel.Error, Topic, message);

        /// <summary>Writes an error when something that should be true is not.</summary>
        public void Assert(bool condition, string message) { if (!condition) Error(message); }

        /// <inheritdoc cref="Log.IsOn"/>
        public bool IsOn(LogLevel level) => _log.IsOn(level, Topic);
    }
}
