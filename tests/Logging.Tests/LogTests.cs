using Groundwork.Logging;
using Xunit;

namespace Groundwork.Tests;

public class LogTests
{
    private readonly Log _log = new();
    private readonly List<string> _lines = new();

    [Fact]
    public void OnlyWhatIsImportantEnough_IsWritten()
    {
        _log.Written += e => _lines.Add(e.ToString());
        var audio = _log.For("audio");
        audio.Debug("a");
        audio.Info("b");
        audio.Error("c");
        Assert.Equal(new[] { "[Info] audio: b", "[Error] audio: c" }, _lines);
    }

    [Fact]
    public void ATopic_CanHaveALevelOfItsOwn()
    {
        _log.Written += e => _lines.Add(e.Topic);
        _log.MinimumLevel = LogLevel.Warning;
        _log.SetLevel("ai", LogLevel.Debug);
        _log.SetLevel("noisy", LogLevel.Error);
        _log.For("ai").Debug("x");
        _log.For("noisy").Warning("x");
        _log.For("other").Warning("x");
        Assert.Equal(new[] { "ai", "other" }, _lines);
    }

    [Fact]
    public void WithNobodyListening_NothingIsOn() => Assert.False(_log.For("ai").IsOn(LogLevel.Error));
}
