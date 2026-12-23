using System.Reflection;
using System.Runtime.CompilerServices;
using Groundwork.Foundation;
using Groundwork.Pathfinding;
using Xunit;

namespace Groundwork.Tests;

public class PathfindingTests
{
    private static GridPoint At(int x, int y) => new(x, y);

    private static Path<GridPoint> Find(GridTerrain map, GridPoint from, GridPoint to, Action<GridPathfinder>? setUp = null)
    {
        var finder = new GridPathfinder(map.Width, map.Height);
        setUp?.Invoke(finder);
        return finder.Find(map, from, to);
    }

    [Fact]
    public void APath_GoesRoundWalls_AndLeavesOutTheStart()
    {
        var map = GridTerrain.Parse(
            "..#..",
            "..#..",
            ".....");
        var path = Find(map, At(0, 0), At(4, 0));
        Assert.True(path.ReachesGoal);
        Assert.Equal(At(4, 0), path.Steps[^1]);
        Assert.DoesNotContain(At(0, 0), path.Steps);
        Assert.All(path.Steps, p => Assert.True(map.CanEnter(p)));
        Assert.Equal(4, path.Steps.Count);
    }

    [Fact]
    public void APath_TakesTheLongWay_WhenItIsCheaper()
    {
        var map = GridTerrain.Parse(
            ".999.",
            ".....");
        Assert.DoesNotContain(At(2, 0), Find(map, At(0, 0), At(4, 0)).Steps);
    }

    [Fact]
    public void WithoutDiagonals_EveryStepIsStraight()
    {
        var path = Find(new GridTerrain(5, 5), At(0, 0), At(4, 4), f => f.Diagonals = false);
        Assert.Equal(8, path.Steps.Count);
        Assert.Equal(8f, path.Cost);
        var before = At(0, 0);
        foreach (var step in path.Steps) { Assert.Equal(1, Math.Abs(step.X - before.X) + Math.Abs(step.Y - before.Y)); before = step; }
    }

    [Fact]
    public void ADiagonalStep_CannotSqueezeBetweenTwoWalls_ButCanBrushPastOne()
    {
        Assert.False(Find(GridTerrain.Parse(".#", "#."), At(0, 0), At(1, 1)).ReachesGoal);
        Assert.Single(Find(GridTerrain.Parse(".#", ".."), At(0, 0), At(1, 1)).Steps);
    }

    [Fact]
    public void AClosedGoal_CanStillBeWalkedUpTo()
    {
        var path = Find(GridTerrain.Parse("...#"), At(0, 0), At(3, 0));
        Assert.True(path.ReachesGoal);
        Assert.Equal(3, path.Steps.Count);
    }

    [Fact]
    public void WhenThereIsNoWay_ThePathLeadsAsNearAsItCan()
    {
        var map = GridTerrain.Parse("...#.", "...#.");
        var path = Find(map, At(0, 0), At(4, 0));
        Assert.False(path.ReachesGoal);
        Assert.Equal(2, path.Steps[^1].X);
        Assert.False(Find(map, At(0, 0), At(9, 9)).ReachesGoal);
    }

    [Fact]
    public void ABudget_CutsTheSearchShort_ButStillMakesProgress()
    {
        var path = Find(new GridTerrain(50, 50), At(0, 0), At(49, 49), f => f.NodeBudget = 10);
        Assert.False(path.ReachesGoal);
        Assert.InRange(path.Steps.Count, 5, 15);
    }

    [Fact]
    public void StartingAtTheGoal_NeedsNoSteps()
    {
        var path = Find(new GridTerrain(3, 3), At(1, 1), At(1, 1));
        Assert.True(path.ReachesGoal);
        Assert.Empty(path.Steps);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EverySearch_AgreesOnTheCheapestWay(bool diagonals)
    {
        var rng = new Rng(12);
        for (int round = 0; round < 40; round++)
        {
            var map = new GridTerrain(12, 9);
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 12; x++)
                    if (rng.Chance(0.3f)) map.Block(At(x, y));
                    else map.SetCost(At(x, y), rng.Range(0.5f, 4f));
            GridPoint start = At(0, 0), goal = At(11, 8);
            map.SetCost(start, 1f);
            map.SetCost(goal, 1f);

            var grid = Find(map, start, goal, f => { f.Diagonals = diagonals; f.CheapestMove = 0.5f; });
            var field = new DistanceField(map, new[] { goal }, diagonals: diagonals);
            var graph = new GraphPathfinder<GridPoint>(p => Links(map, p, diagonals)).Find(start, goal);

            Assert.Equal(graph.ReachesGoal, grid.ReachesGoal);
            Assert.Equal(graph.ReachesGoal, field.CanReachGoal(start));
            if (!graph.ReachesGoal) continue;
            Assert.Equal(graph.Cost, grid.Cost, 0.001f);
            Assert.Equal(graph.Cost, field.DistanceFrom(start), 0.001f);

            int steps = 0;
            for (var p = start; p != goal; p = field.NextStep(p)) Assert.True(++steps < 200, "The field leads in circles.");
        }
    }

    /// <summary>The rules for a step, written again on their own to check the library against.</summary>
    private static IEnumerable<(GridPoint, float)> Links(GridTerrain map, GridPoint p, bool diagonals)
    {
        bool Open(int x, int y) => x >= 0 && y >= 0 && x < map.Width && y < map.Height && map.CanEnter(At(x, y));
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                bool slanted = dx != 0 && dy != 0;
                if ((dx == 0 && dy == 0) || !Open(p.X + dx, p.Y + dy)) continue;
                if (slanted && (!diagonals || (!Open(p.X + dx, p.Y) && !Open(p.X, p.Y + dy)))) continue;
                var to = At(p.X + dx, p.Y + dy);
                yield return (to, (slanted ? 1.414f : 1f) * map.MoveCost(to));
            }
    }

    [Fact]
    public void ADistanceField_LeadsToTheNearestOfSeveralGoals()
    {
        var field = new DistanceField(new GridTerrain(10, 1), new[] { At(0, 0), At(9, 0) });
        Assert.Equal(At(2, 0), field.NextStep(At(3, 0)));
        Assert.Equal(At(7, 0), field.NextStep(At(6, 0)));
        Assert.Equal(At(9, 0), field.NextStep(At(9, 0)));
        Assert.Equal(3f, field.DistanceFrom(At(3, 0)));
    }

    [Fact]
    public void ADistanceField_StopsAtItsLimit()
    {
        var field = new DistanceField(new GridTerrain(10, 1), new[] { At(0, 0) }, maxDistance: 4f);
        Assert.True(field.CanReachGoal(At(4, 0)));
        Assert.False(field.CanReachGoal(At(5, 0)));
        Assert.Equal(At(5, 0), field.NextStep(At(5, 0)));
        Assert.False(field.CanReachGoal(At(99, 0)));
    }

    [Fact]
    public void AGraph_CanBeAnythingWithLinks()
    {
        var roads = new Dictionary<string, (string, float)[]>
        {
            ["home"] = new[] { ("mill", 1f), ("city", 10f) },
            ["mill"] = new[] { ("bridge", 2f) },
            ["bridge"] = new[] { ("city", 3f), ("mill", 2f) },
        };
        var finder = new GraphPathfinder<string>(town => roads.TryGetValue(town, out var links) ? links : Array.Empty<(string, float)>());
        var path = finder.Find("home", "city");
        Assert.Equal(new[] { "mill", "bridge", "city" }, path.Steps);
        Assert.Equal(6f, path.Cost);
        Assert.False(finder.Find("city", "home").ReachesGoal);
    }

    [Fact]
    public void APathfinder_CanBeUsedAgain()
    {
        var map = GridTerrain.Parse("....", ".##.", "....");
        var finder = new GridPathfinder(4, 3);
        var first = finder.Find(map, At(0, 1), At(3, 1)).Steps.ToArray();
        finder.Find(map, At(3, 2), At(0, 0));
        Assert.Equal(first, finder.Find(map, At(0, 1), At(3, 1)).Steps);
        Assert.Throws<ArgumentException>(() => finder.Find(new GridTerrain(5, 5), At(0, 0), At(1, 1)));
    }

    /// <summary>Groundwork.Saves makes an object without its constructor when that needs parameters, and leaves out [NonSerialized] fields.</summary>
    [Fact]
    public void AFinder_StillWorks_WhenItComesFromASave()
    {
        var saved = new GridPathfinder(4, 1) { Diagonals = false };
        saved.Find(new GridTerrain(4, 1), At(0, 0), At(3, 0));
        var loaded = (GridPathfinder)RuntimeHelpers.GetUninitializedObject(typeof(GridPathfinder));
        foreach (var field in typeof(GridPathfinder).GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
            if (!field.IsDefined(typeof(NonSerializedAttribute))) field.SetValue(loaded, field.GetValue(saved));

        Assert.Equal(3, loaded.Find(new GridTerrain(4, 1), At(0, 0), At(3, 0)).Steps.Count);
        Assert.False(loaded.Diagonals);
    }
}
