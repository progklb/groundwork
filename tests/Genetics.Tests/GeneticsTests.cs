using Groundwork.Foundation;
using Groundwork.Genetics;
using Xunit;

namespace Groundwork.Tests;

public class GeneticsTests
{
    private static readonly GeneTemplate[] Templates = { new("size", 0.5f, 0.2f), new("speed", 0.5f, 0.2f, Inheritance.HighDominant), new("fur", 0.8f, 0.05f) };

    private static Genome One(params Gene[] genes) => new(genes);

    [Theory]
    [InlineData(Inheritance.CoDominant, 0.5f)]
    [InlineData(Inheritance.HighDominant, 0.8f)]
    [InlineData(Inheritance.LowDominant, 0.2f)]
    public void AGene_ShowsTheRightAllele_ButPassesOnBoth(Inheritance mode, float shows)
    {
        var gene = new Gene("g", 0.2f, 0.8f, mode);
        Assert.Equal(shows, gene.Expressed, 0.001f);
        Assert.Equal(0.5f, gene.Heritable, 0.001f);
        var rng = new Rng(1);
        Assert.Equal(2, Enumerable.Range(0, 50).Select(_ => gene.Gamete(rng)).Distinct().Count());
    }

    [Fact]
    public void AChild_GetsOneAlleleFromEachParent()
    {
        var mother = One(new Gene("a", 0.1f, 0.2f));
        var father = One(new Gene("a", 0.8f, 0.9f));
        var rng = new Rng(3);
        for (int i = 0; i < 20; i++)
        {
            var gene = Genome.Cross(mother, father, rng, MutationSettings.None).GetGene("a")!;
            Assert.Contains(gene.AlleleA, new[] { 0.1f, 0.2f });
            Assert.Contains(gene.AlleleB, new[] { 0.8f, 0.9f });
        }
    }

    [Fact]
    public void AHiddenAllele_CanComeBackInAGrandchild()
    {
        var tall = One(new Gene("height", 1f, 1f, Inheritance.HighDominant));
        var small = One(new Gene("height", 0f, 0f, Inheritance.HighDominant));
        var rng = new Rng(5);
        var children = Enumerable.Range(0, 10).Select(_ => Genome.Cross(tall, small, rng, MutationSettings.None)).ToArray();
        Assert.All(children, c => Assert.Equal(1f, c.Get("height")));
        var grandchildren = Enumerable.Range(0, 400).Select(_ => Genome.Cross(children[0], children[1], rng, MutationSettings.None)).ToArray();
        Assert.InRange(grandchildren.Count(g => g.Get("height") == 0f), 70, 130); // about a quarter
    }

    [Fact]
    public void AHybrid_KeepsTheGenesOnlyOneParentHas()
    {
        var child = Genome.Cross(One(new Gene("wings", 0.9f, 0.9f)), One(new Gene("fins", 0.7f, 0.7f)), new Rng(1), MutationSettings.None);
        Assert.Equal(0.9f, child.Get("wings"), 0.001f);
        Assert.Equal(0.7f, child.Get("fins"), 0.001f);
    }

    [Fact]
    public void TheSameSeed_GivesTheSameChild_WhateverOrderTheGenesWereAddedIn()
    {
        Gene a = new("a", 0.1f, 0.9f), b = new("b", 0.3f, 0.7f);
        string Child(Genome mother) => string.Join(" ", Genome.Cross(mother, One(a, b), new Rng(9)).Genes.Select(g => $"{g.Key}{g.AlleleA}{g.AlleleB}"));
        Assert.Equal(Child(One(a, b)), Child(One(b, a)));
        Assert.Equal(One(a, b).Divide(new Rng(9)).ToString(), One(b, a).Divide(new Rng(9)).ToString());
    }

    [Fact]
    public void Mutation_ChangesAboutAsManyAllelesAsAsked_AndStaysInRange()
    {
        var parent = One(Enumerable.Range(0, 500).Select(i => new Gene("g" + i, 0.5f, 0.98f)).ToArray());
        var child = parent.Divide(new Rng(2), new MutationSettings(0.2f, 0.3f));
        int changed = child.Genes.Sum(g => (g.AlleleA != 0.5f ? 1 : 0) + (g.AlleleB != 0.98f ? 1 : 0));
        Assert.InRange(changed, 150, 250);
        Assert.All(child.Genes, g => Assert.True(g.AlleleA is >= 0f and <= 1f && g.AlleleB is >= 0f and <= 1f));
        Assert.Equal(0f, parent.DistanceTo(parent.Divide(new Rng(2), MutationSettings.None)));
    }

    [Fact]
    public void AClone_DoesNotShareChanges()
    {
        var original = One(new Gene("a", 0.5f, 0.5f));
        var clone = original.Clone();
        clone.Set(new Gene("a", 1f, 1f));
        Assert.Equal(0.5f, original.Get("a"));
    }

    [Fact]
    public void Distance_IsZeroToItself_AndOneWithNothingInCommon()
    {
        var rng = new Rng(5);
        var a = Genome.Random(rng, Templates);
        Assert.Equal(0f, a.DistanceTo(a));
        Assert.InRange(a.DistanceTo(Genome.Random(rng, Templates)), 0.001f, 0.8f);
        Assert.Equal(1f, a.DistanceTo(One(new Gene("other", 0.5f, 0.5f))));
    }

    [Fact]
    public void AGenePool_FindsTheMeansThePopulationWasMadeFrom()
    {
        var rng = new Rng(7);
        var pool = GenePool.Of(Enumerable.Range(0, 500).Select(_ => Genome.Random(rng, Templates)));
        Assert.Equal(500, pool.Count);
        Assert.Equal(0.8f, pool.Mean("fur"), 0.02f);
        Assert.Equal(0.5f, pool.Mean("speed"), 0.03f); // what is passed on, not the higher allele that shows
        Assert.Equal(0.5f, pool.Mean("unknown"));
    }

    [Fact]
    public void AMissingGene_CountsAsItsFallback()
    {
        var empty = new Genome();
        Assert.Equal(0.3f, empty.Get("x", fallback: 0.3f));
        Assert.Equal(15f, empty.Get("x", min: 10f, max: 20f));
    }

    [Fact]
    public void ImpossibleMutationSettings_AreRejected() => Assert.Throws<ArgumentOutOfRangeException>(() => new MutationSettings(1.5f, 0.1f));
}
