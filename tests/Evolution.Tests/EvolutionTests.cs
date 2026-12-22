using Groundwork.Evolution;
using Groundwork.Foundation;
using Groundwork.Genetics;
using Xunit;

namespace Groundwork.Tests;

public class EvolutionTests
{
    private static readonly GeneTemplate[] Genes = Enumerable.Range(0, 6).Select(i => new GeneTemplate("g" + i)).ToArray();

    /// <summary>Best when every gene shows 0.9, which the starting population is far from.</summary>
    private static float Score(Genome genome) => -genome.Genes.Sum(g => Math.Abs(g.Expressed - 0.9f));

    private static Evolution<Genome> Start(int seed, EvolutionSettings? settings = null) => new(new GenomeBreeder(Genes), new Rng(seed), settings);

    [Fact]
    public void APopulation_GetsMuchBetterAtWhatIsScored()
    {
        for (int seed = 1; seed <= 5; seed++)
        {
            var evolution = Start(seed);
            evolution.ScoreAll(Score);
            float first = evolution.Best!.Score!.Value;
            var best = evolution.Run(Score, 40);
            Assert.True(best.Score > first / 4f, $"Seed {seed} went from {first} to {best.Score}.");
            Assert.Equal(40, evolution.Generation);
            Assert.Equal(100, evolution.Population.Count);
        }
    }

    [Fact]
    public void WithElites_TheBestIsNeverLost()
    {
        var evolution = Start(3, new EvolutionSettings(20, elites: 1, newcomers: 5));
        float best = float.NegativeInfinity;
        for (int i = 0; i < 30; i++)
        {
            evolution.ScoreAll(Score);
            Assert.True(evolution.Best!.Score >= best);
            best = evolution.Best.Score!.Value;
            evolution.NextGeneration();
        }
    }

    [Fact]
    public void TheSameSeed_EvolvesTheSameWay()
        => Assert.Equal(Start(7).Run(Score, 10).Value.ToString(), Start(7).Run(Score, 10).Value.ToString());

    [Fact]
    public void ItStops_WhenTheResultIsGoodEnough()
    {
        var evolution = Start(1);
        Assert.True(evolution.Run(Score, 1000, goodEnough: -0.5f).Score >= -0.5f);
        Assert.InRange(evolution.Generation, 1, 100);
    }

    [Fact]
    public void ScoresCanComeFromOutside_ButEveryoneNeedsOne()
    {
        var evolution = Start(1, new EvolutionSettings(4, elites: 1));
        Assert.Null(evolution.Best);
        evolution.Population[2].GiveScore(5f);
        Assert.Contains("3 of 4", Assert.Throws<InvalidOperationException>(() => evolution.NextGeneration()).Message);
        foreach (var candidate in evolution.Population) if (candidate.Score == null) candidate.GiveScore(1f);
        var champion = evolution.Best;
        evolution.NextGeneration();
        Assert.Same(champion, evolution.Population[0]);
        Assert.Throws<ArgumentException>(() => evolution.Population[0].GiveScore(float.NaN));
    }

    private sealed class WordBreeder : IBreeder<string>
    {
        private static char Letter(Rng rng) => (char)('a' + rng.Next(26));
        public string Create(Rng rng) => new(Enumerable.Range(0, 5).Select(_ => Letter(rng)).ToArray());
        public string Breed(string a, string b, Rng rng) => new(a.Select((c, i) => rng.Chance(0.1f) ? Letter(rng) : rng.Chance(0.5f) ? c : b[i]).ToArray());
    }

    [Fact]
    public void AnythingThatCanBeBred_CanEvolve()
    {
        var evolution = new Evolution<string>(new WordBreeder(), new Rng(2));
        Assert.Equal("robin", evolution.Run(word => word.Where((c, i) => c == "robin"[i]).Count(), 500, goodEnough: 5f).Value);
    }

    [Fact]
    public void SettingsWithNoRoomForChildren_AreRejected()
        => Assert.Throws<ArgumentException>(() => new EvolutionSettings(10, elites: 5, newcomers: 5));
}
