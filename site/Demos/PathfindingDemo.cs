using System.Runtime.InteropServices.JavaScript;
using Groundwork.Foundation;
using Groundwork.Pathfinding;

namespace Groundwork.Site;

/// <summary>Finds the way for one ant, or for a whole colony.</summary>
public static partial class PathfindingDemo
{
    private static GridTerrain Map(int[] walls, int width, int height)
    {
        var map = new GridTerrain(width, height);
        foreach (int wall in walls) map.Block(At(wall, width));
        return map;
    }

    private static GridPoint At(int tile, int width) => new(tile % width, tile / width);

    /// <summary>The tiles on the way, or nothing when there is none.</summary>
    [JSExport]
    internal static int[] Find(int[] walls, int width, int height, int start, int goal, bool diagonals)
    {
        var path = new GridPathfinder(width, height) { Diagonals = diagonals }.Find(Map(walls, width, height), At(start, width), At(goal, width));
        return path.ReachesGoal ? path.Steps.Select(p => p.Y * width + p.X).ToArray() : Array.Empty<int>();
    }

    /// <summary>For every tile, the next one on the way to the goal, or -1 when there is no way.</summary>
    [JSExport]
    internal static int[] NextSteps(int[] walls, int width, int height, int goal, bool diagonals)
    {
        var field = new DistanceField(Map(walls, width, height), new[] { At(goal, width) }, diagonals: diagonals);
        return Enumerable.Range(0, width * height).Select(tile =>
        {
            if (!field.CanReachGoal(At(tile, width))) return -1;
            var next = field.NextStep(At(tile, width));
            return next.Y * width + next.X;
        }).ToArray();
    }
}
