using Groundwork.Dice;
using Groundwork.Foundation;
using Xunit;

namespace Groundwork.Tests;

public class DiceTests
{
    [Theory]
    [InlineData("2d6+3", 2, 6, 3)]
    [InlineData("d20", 1, 20, 0)]
    [InlineData(" 1D8 - 1 ", 1, 8, -1)]
    [InlineData("5", 0, 1, 5)]
    [InlineData("-2", 0, 1, -2)]
    public void Dice_CanBeReadFromText(string text, int count, int sides, int bonus)
    {
        var dice = DiceRoll.Parse(text);
        Assert.Equal(new DiceRoll(count, sides, bonus), dice);
        Assert.Equal(dice, DiceRoll.Parse(dice.ToString()));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("2d")]
    [InlineData("2d0")]
    [InlineData("-1d6")]
    [InlineData("xd6")]
    [InlineData("2d6+")]
    [InlineData("2d6+1+1")]
    public void NonsenseDice_AreRejected(string? text)
    {
        Assert.False(DiceRoll.TryParse(text, out _));
        Assert.Throws<FormatException>(() => DiceRoll.Parse(text!));
    }

    [Fact]
    public void Rolls_CoverTheWholeRange_AndAverageOut()
    {
        var dice = new DiceRoll(2, 6, 3);
        var rng = new Rng(1);
        var rolls = Enumerable.Range(0, 5000).Select(_ => dice.Roll(rng)).ToArray();
        Assert.Equal(dice.Min, rolls.Min());
        Assert.Equal(dice.Max, rolls.Max());
        Assert.Equal(dice.Average, rolls.Average(), 0.15);
    }

    [Fact]
    public void DroppingTheLowest_RaisesTheAverage()
    {
        var rng = new Rng(2);
        var rolls = Enumerable.Range(0, 5000).Select(_ => new DiceRoll(4, 6).RollDropLowest(rng)).ToArray();
        Assert.All(rolls, r => Assert.InRange(r, 3, 18));
        Assert.Equal(12.24, rolls.Average(), 0.15);
        Assert.Equal(7, new DiceRoll(0, 6, 7).RollDropLowest(rng));
    }

    [Theory]
    [InlineData(0, 11)]
    [InlineData(5, 15)]
    [InlineData(30, 5)]
    [InlineData(-30, 5)]
    public void Probability_MatchesWhatIsRolled(int modifier, int difficulty)
    {
        var rng = new Rng(3);
        double rate = Enumerable.Range(0, 20000).Count(_ => Checks.Roll(rng, modifier, difficulty).Success) / 20000.0;
        Assert.Equal(Checks.Probability(modifier, difficulty), rate, 0.015);
    }

    [Fact]
    public void Advantage_HelpsAndDisadvantageHurts()
    {
        double Rate(Edge edge) { var rng = new Rng(4); return Enumerable.Range(0, 20000).Count(_ => Checks.Roll(rng, 0, 11, edge).Success) / 20000.0; }
        Assert.Equal(0.75, Rate(Edge.Advantage), 0.015);
        Assert.Equal(0.25, Rate(Edge.Disadvantage), 0.015);
    }

    [Fact]
    public void ATie_GoesToTheDefender()
    {
        var rng = new Rng(5);
        double rate = Enumerable.Range(0, 20000).Count(_ => Checks.Opposed(rng, 2, 2)) / 20000.0;
        Assert.Equal(0.475, rate, 0.015);
    }
}
