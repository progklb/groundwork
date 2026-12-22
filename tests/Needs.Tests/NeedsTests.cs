using Groundwork.Needs;
using Xunit;

namespace Groundwork.Tests;

public class NeedsTests
{
    private static readonly NeedDefinition Food = new("food", "Food", decayRate: 0.1f, criticalThreshold: 0.2f, harmRate: 2f);
    private static readonly NeedDefinition Company = new("company", "Company", decayRate: 0.05f, criticalThreshold: 0f, weight: 0.5f);

    [Fact]
    public void ANeed_RunsDown_AndOnlyHarmsOnceItIsCritical()
    {
        var needs = new NeedSet(new[] { Food });
        Assert.Equal(0f, needs.Tick(1f));
        Assert.Equal(0.9f, needs.Satisfaction(Food), 0.001f);
        Assert.Equal(0f, needs.Tick(6f));
        Assert.Equal(2f, needs.Tick(1.1f) / 1.1f, 0.001f);
        Assert.True(needs[Food].IsCritical);
        needs[Food].Satisfy(0.5f);
        Assert.Equal(0f, needs.Tick(1f));
    }

    [Fact]
    public void Satisfaction_StaysBetweenZeroAndOne()
    {
        var need = new Need(Food);
        need.Satisfy(5f);
        Assert.Equal(1f, need.Satisfaction);
        need.Decay(1000f);
        Assert.Equal(0f, need.Satisfaction);
        Assert.Equal(1f, need.Urgency);
    }

    [Fact]
    public void Urgency_RisesFasterAndFaster_AndJumpsWhenCritical()
    {
        float At(float satisfaction) => new Need(Food, satisfaction).Urgency;
        Assert.True(At(0.4f) - At(0.6f) > At(0.8f) - At(1f));
        Assert.True(At(0.2f) - At(0.21f) > 0.2f);
    }

    [Fact]
    public void Decay_CanBeChangedForOneIndividual_AndForAMoment()
    {
        var needs = new NeedSet(new[] { Food, Company });
        needs[Food].DecayMultiplier = 2f;
        needs.Tick(1f, n => n.Definition == Company ? 0f : 1f);
        Assert.Equal(0.8f, needs.Satisfaction(Food), 0.001f);
        Assert.Equal(1f, needs.Satisfaction(Company));
    }

    [Fact]
    public void TheMostUrgentNeed_DependsOnWeightToo()
    {
        var needs = new NeedSet(new[] { Food, Company });
        needs[Food].Set(0.5f);
        needs[Company].Set(0.4f);
        Assert.Equal(Food, needs.MostUrgent()!.Definition);
        needs[Company].Set(0.05f);
        Assert.Equal(Company, needs.MostUrgent()!.Definition);
        Assert.Null(new NeedSet().MostUrgent());
    }

    [Fact]
    public void Wellbeing_IsTheWeightedAverage()
    {
        var needs = new NeedSet(new[] { Food, Company });
        needs[Company].Set(0.4f);
        Assert.Equal(0.8f, needs.Wellbeing, 0.001f);
        Assert.Equal(1f, new NeedSet().Wellbeing);
    }

    [Fact]
    public void ANeedNobodyGaveIt_CountsAsSatisfied()
    {
        var needs = new NeedSet(new[] { Food });
        Assert.False(needs.Has(Company));
        Assert.Equal(1f, needs.Satisfaction(Company));
        Assert.Equal(0f, needs.Urgency(Company));
        Assert.Throws<InvalidOperationException>(() => needs.Add(new Need(Food)));
    }
}
