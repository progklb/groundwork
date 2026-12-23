using Groundwork.Stats;
using Xunit;

namespace Groundwork.Tests;

public class StatsTests
{
    private enum S { Strength, Agility, Speed }

    [Fact]
    public void AStat_AddsFlatThenPercentsThenMultipliers_WhateverTheOrder()
    {
        var modifiers = new[] { Modifier.Multiplier(0.5f), Modifier.Percent(0.2f), Modifier.Flat(10f), Modifier.Percent(0.3f) };
        foreach (var order in new[] { modifiers, modifiers.Reverse().ToArray() })
        {
            var stat = new Stat(10f);
            foreach (var m in order) stat.Add(m);
            Assert.Equal(15f, stat.Value, 0.001f); // (10 + 10) x 1.5 x 0.5
        }
    }

    [Fact]
    public void AStat_StaysWithinItsLimits_ButRemembersTheRest()
    {
        var stat = new Stat(10f, min: 0f, max: 20f);
        var curse = Modifier.Flat(-50f);
        stat.Add(curse);
        Assert.Equal(0f, stat.Value);
        stat.Remove(curse);
        stat.Base = 99f;
        Assert.Equal(20f, stat.Value);
    }

    [Fact]
    public void AModifier_WearsOff()
    {
        var stat = new Stat(1f);
        stat.Add(Modifier.Flat(5f, "potion", duration: 2f));
        stat.Add(Modifier.Flat(1f, "ring"));
        stat.Tick(1.5f);
        Assert.Equal(7f, stat.Value);
        stat.Tick(0.5f);
        Assert.Equal(2f, stat.Value);
        Assert.Equal("+1 (ring)", Assert.Single(stat.Modifiers).ToString());
    }

    [Fact]
    public void TakingAnItemOff_UndoesEverythingItDid_AndNothingElse()
    {
        var sheet = new StatSheet<S>().Define(S.Strength, 10f).Define(S.Agility, 10f);
        var armour = new object();
        sheet.Add(S.Strength, Modifier.Flat(5f, armour));
        sheet.Add(S.Agility, Modifier.Percent(-0.5f, armour));
        sheet.Add(S.Agility, Modifier.Flat(1f, "boots"));
        Assert.Equal(2, sheet.RemoveFrom(armour));
        Assert.Equal(10f, sheet.Get(S.Strength));
        Assert.Equal(11f, sheet.Get(S.Agility));
    }

    [Fact]
    public void AFormula_FollowsTheStatsItUses()
    {
        var sheet = new StatSheet<S>().Define(S.Agility, 12f).Define(S.Speed, s => 2f + s.Get(S.Agility) / 4f, max: 8f);
        Assert.Equal(5f, sheet.Get(S.Speed));
        sheet.Add(S.Agility, Modifier.Flat(4f));
        sheet.Add(S.Speed, Modifier.Multiplier(0.5f));
        Assert.Equal(3f, sheet.Get(S.Speed));
        sheet[S.Agility].Base = 1000f;
        Assert.Equal(8f, sheet.Get(S.Speed));
    }

    [Fact]
    public void MistakesInASheet_AreExplained()
    {
        var sheet = new StatSheet<S>().Define(S.Strength, s => s.Get(S.Agility)).Define(S.Agility, s => s.Get(S.Strength));
        Assert.Contains("depends on itself", Assert.Throws<InvalidOperationException>(() => sheet.Get(S.Strength)).Message);
        Assert.Throws<KeyNotFoundException>(() => sheet.Get(S.Speed));
        Assert.Throws<ArgumentException>(() => sheet.Define(S.Agility, 1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => Modifier.Flat(1f, duration: 0f));
    }

    [Fact]
    public void AMeter_StaysBetweenEmptyAndFull_AndSaysHowMuchChanged()
    {
        var health = new Meter(10f);
        Assert.Equal(4f, health.Drain(4f));
        Assert.Equal(4f, health.Refill(100f));
        Assert.Equal(10f, health.Drain(100f));
        Assert.True(health.IsEmpty);
        Assert.Throws<ArgumentOutOfRangeException>(() => health.Drain(-1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => health.Refill(float.NaN));
    }

    [Fact]
    public void AMeter_RaisesEmptied_OncePerDeath()
    {
        var health = new Meter(10f);
        int deaths = 0;
        var changes = new List<string>();
        health.Emptied += () => deaths++;
        health.Changed += (before, now) => changes.Add($"{before}>{now}");
        health.Drain(10f);
        health.Drain(5f);
        Assert.Equal(1, deaths);
        health.Fill();
        health.Drain(20f);
        Assert.Equal(2, deaths);
        Assert.Equal(new[] { "10>0", "0>10", "10>0" }, changes);
    }

    [Fact]
    public void Spending_IsAllOrNothing()
    {
        var mana = new Meter(10f, 5f);
        Assert.False(mana.TrySpend(6f));
        Assert.Equal(5f, mana.Current);
        Assert.True(mana.TrySpend(5f));
        Assert.True(mana.IsEmpty);
    }

    [Fact]
    public void ChangingTheMaximum_CanKeepTheAmountOrTheFraction()
    {
        var meter = new Meter(10f, 5f);
        meter.SetMax(20f);
        Assert.Equal(5f, meter.Current);
        meter.SetMax(40f, keepFraction: true);
        Assert.Equal(10f, meter.Current);
        meter.SetMax(4f);
        Assert.Equal(1f, meter.Fraction);
    }

    [Fact]
    public void OneModifierOnTwoStats_LastsAsLongOnBoth_AndCanBeUsedAgain()
    {
        var poison = Modifier.Flat(-5f, "poison", duration: 10f);
        var sheet = new StatSheet<S>().Define(S.Strength, 10f).Define(S.Agility, 10f);
        sheet.Add(S.Strength, poison);
        sheet.Add(S.Agility, poison);

        sheet.Tick(6f);
        Assert.Equal((5f, 5f), (sheet.Get(S.Strength), sheet.Get(S.Agility)));
        Assert.Equal(4f, Assert.Single(sheet[S.Agility].Modifiers).TimeLeft);

        sheet.Tick(4f);
        Assert.Equal((10f, 10f), (sheet.Get(S.Strength), sheet.Get(S.Agility)));

        sheet.Add(S.Strength, poison);
        sheet.Tick(9f);
        Assert.Equal(5f, sheet.Get(S.Strength));
    }

    [Fact]
    public void ATimedModifier_CanBeTakenAwayEarly()
    {
        var stat = new Stat(10f);
        var haste = Modifier.Percent(1f, duration: 3f);
        stat.Add(haste);
        stat.Tick(1f);
        Assert.True(stat.Remove(haste));
        Assert.False(stat.Remove(haste));
        stat.Add(haste);
        Assert.True(stat.Remove(stat.Modifiers[0]));
        Assert.Equal(10f, stat.Value);
    }
}
