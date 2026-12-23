using Groundwork.Foundation;
using Groundwork.Names;
using Xunit;

namespace Groundwork.Tests;

public class NamesTests
{
    private static readonly string[] Stars =
        { "Altair", "Antares", "Arcturus", "Bellatrix", "Betelgeuse", "Canopus", "Capella", "Castor", "Deneb", "Mira", "Mizar", "Pollux", "Procyon", "Regulus", "Rigel", "Sirius", "Spica", "Vega" };

    [Fact]
    public void AGrammar_CombinesItsRules()
    {
        var grammar = new Grammar().Add("name", "{a}{b}").Add("a", "Bram", "Oak").Add("b", "ford", "holm");
        var rng = new Rng(1);
        var names = Enumerable.Range(0, 200).Select(_ => grammar.Invent(rng, "name")).ToHashSet();
        Assert.Equal(new[] { "Bramford", "Bramholm", "Oakford", "Oakholm" }, names.OrderBy(n => n));
    }

    [Fact]
    public void AnOptionalPart_ComesUpAsOftenAsItSays()
    {
        var grammar = new Grammar().Add("name", "a{b?0.3}").Add("b", "b");
        var rng = new Rng(2);
        Assert.Equal(0.3, Enumerable.Range(0, 10000).Count(_ => grammar.Invent(rng, "name") == "ab") / 10000.0, 0.02);
        Assert.Equal("a", new Grammar().Add("name", "a{b?0}").Add("b", "b").Invent(rng, "name"));
    }

    [Fact]
    public void GivenWords_GoFirst_AndCanGetACapital()
    {
        var grammar = new Grammar().Add("sword", "{Foe}bane of {foe}s").Add("foe", "goblin");
        Assert.Equal("Trollbane of trolls", grammar.Invent(new Rng(1), "sword", ("foe", "troll")));
        Assert.Equal("Goblinbane of goblins", grammar.Invent(new Rng(1), "sword"));
    }

    [Fact]
    public void AGrammar_SaysWhatIsWrong()
    {
        var grammar = new Grammar().Add("loop", "{loop}").Add("lost", "{nowhere}");
        Assert.Contains("nowhere", Assert.Throws<KeyNotFoundException>(() => grammar.Invent(new Rng(1), "lost")).Message);
        Assert.Contains("loop", Assert.Throws<InvalidOperationException>(() => grammar.Invent(new Rng(1), "loop")).Message);
        Assert.Throws<ArgumentException>(() => grammar.Add("Name", "a"));
        Assert.Throws<ArgumentException>(() => grammar.Add("name"));
        foreach (var bad in new[] { "{a", "{}", "{a?}", "{a?2}", "{a?x}", "{a?NaN}", "{?0.5}" })
            Assert.Throws<FormatException>(() => grammar.Add("name", "fine", bad));
        Assert.False(grammar.Has("name"));
    }

    [Fact]
    public void AModel_InventsNewNames_InTheStyleOfTheExamples()
    {
        var model = new NameModel(Stars);
        var rng = new Rng(3);
        var known = string.Concat(Stars).ToLowerInvariant().ToHashSet();
        var names = Enumerable.Range(0, 300).Select(_ => model.Invent(rng, 4, 9)).ToArray();
        Assert.All(names, n =>
        {
            Assert.InRange(n.Length, 4, 9);
            Assert.DoesNotContain(n, Stars);
            Assert.True(char.IsUpper(n[0]) && n.ToLowerInvariant().All(known.Contains), n);
        });
        Assert.True(names.Distinct().Count() > 50);
    }

    [Fact]
    public void AModel_FallsBackToTheClosestExample()
    {
        Assert.Equal("Bo", new NameModel(new[] { "bo" }).Invent(new Rng(1)));
        Assert.Equal("Ada", new NameModel(new[] { "Bo", "Ada" }, memory: 3).Invent(new Rng(1), 3, 5));
        Assert.Throws<ArgumentException>(() => new NameModel(new[] { " " }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new NameModel(Stars, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new NameModel(Stars).Invent(new Rng(1), 5, 4));
    }

    [Fact]
    public void AModel_GivesEveryWordACapital()
        => Assert.Equal("Mary-Ann Of Kent", new NameModel(new[] { "mary-ann of kent" }).Invent(new Rng(1), 1, 20));

    [Fact]
    public void ABook_NeverGivesANameTwice()
    {
        var book = new NameBook();
        Assert.Equal(new[] { "Bram", "Bram II", "Bram III", "Bram IV" }, Enumerable.Range(0, 4).Select(_ => book.Take(() => "Bram")));
        Assert.True(book.Release("Bram II"));
        Assert.False(book.IsTaken("Bram II"));
        Assert.Equal("Bram II", book.Take(() => "Bram"));
        Assert.Equal(4, book.Count);
        Assert.False(book.TryTake("Bram"));
    }

    [Fact]
    public void TheSameSeed_GivesTheSameNames()
    {
        var model = new NameModel(Stars);
        string Ten(int seed) { var rng = new Rng(seed); return string.Join(",", Enumerable.Range(0, 10).Select(_ => model.Invent(rng))); }
        Assert.Equal(Ten(5), Ten(5));
        Assert.NotEqual(Ten(5), Ten(6));
    }
}
