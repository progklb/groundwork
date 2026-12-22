using Groundwork.Motion;
using Xunit;

namespace Groundwork.Tests;

public class MotionTests
{
    public static IEnumerable<object[]> Eases => typeof(Ease).GetMethods().Where(m => m.IsStatic).Select(m => new object[] { m.Name });

    [Theory, MemberData(nameof(Eases))]
    public void EveryEase_StartsAtZero_EndsAtOne_AndNeverJumps(string name)
    {
        var ease = (Func<float, float>)Delegate.CreateDelegate(typeof(Func<float, float>), typeof(Ease).GetMethod(name)!);
        Assert.Equal(0f, ease(0f), 0.001f);
        Assert.Equal(1f, ease(1f), 0.001f);
        Assert.Equal(ease(0f), ease(-3f), 0.001f);
        Assert.Equal(ease(1f), ease(3f), 0.001f);
        for (int i = 0; i < 1000; i++) Assert.InRange(Math.Abs(ease((i + 1) / 1000f) - ease(i / 1000f)), 0f, 0.03f);
    }

    [Fact]
    public void InIsSlowAtFirst_AndOutIsFast()
    {
        Assert.True(Ease.InCubic(0.2f) < 0.2f && Ease.OutCubic(0.2f) > 0.2f);
        Assert.Equal(0.5f, Ease.InOutSine(0.5f), 0.001f);
        Assert.True(Ease.OutBack(0.7f) > 1f);
    }

    [Theory]
    [InlineData(1f / 144f)]
    [InlineData(1f / 30f)]
    [InlineData(1f / 15f)]
    public void ASpring_SettlesAtItsTarget_AtAnyFrameRate(float deltaTime)
    {
        var spring = new Spring(5f);
        float highest = 0f;
        for (float t = 0f; t < 3f; t += deltaTime)
        {
            spring.Update(10f, 170f, 11f, deltaTime);
            highest = Math.Max(highest, spring.Value);
        }
        Assert.True(spring.IsSettled(10f, 0.01f));
        Assert.InRange(highest, 10.1f, 15f); // it bounces past, but not wildly
    }

    [Fact]
    public void APause_DoesNotUpsetASpring()
    {
        var spring = new Spring(5f) { Velocity = 1f };
        spring.Update(10f, 170f, 11f, 0f);
        Assert.Equal(5f, spring.Value);
        Assert.Equal(1f, spring.Velocity);
    }

    [Fact]
    public void ATween_EndsExactlyOnTime()
    {
        var tween = new Tween(2f, 6f, 1f, Ease.Linear);
        Assert.Equal(3f, tween.Update(0.25f), 0.001f);
        Assert.False(tween.IsDone);
        Assert.Equal(6f, tween.Update(5f));
        Assert.True(tween.IsDone);
        tween.Restart();
        Assert.Equal(2f, tween.Value);
        Assert.Equal(6f, new Tween(2f, 6f, 0f).Value);
    }

    [Fact]
    public void FollowingSmoothly_IsTheSameAtAnyFrameRate()
    {
        float slow = Follow.Smoothly(0f, 10f, 0.5f, 1f), fast = 0f;
        for (int i = 0; i < 100; i++) fast = Follow.Smoothly(fast, 10f, 0.5f, 0.01f);
        Assert.Equal(7.5f, slow, 0.001f);
        Assert.Equal(slow, fast, 0.01f);
    }

    [Fact]
    public void FollowingSteadily_StopsAtTheTarget()
    {
        Assert.Equal(3f, Follow.Steadily(5f, 0f, 2f, 1f));
        Assert.Equal(0f, Follow.Steadily(1f, 0f, 2f, 1f));
    }
}
