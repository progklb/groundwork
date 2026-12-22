using System;
using Groundwork.Foundation;

namespace Groundwork.Pathfinding
{
    /// <summary>The rules for one step on a grid, shared by every search so that they always agree.</summary>
    internal static class GridMoves
    {
        private const float DiagonalCost = 1.414f;

        /// <summary>How many of <see cref="GridPoint.Directions8"/> to try. The four straight ones come first.</summary>
        public static int Directions(bool diagonals) => diagonals ? 8 : 4;

        public static bool InBounds(IGridTerrain terrain, GridPoint p) => p.X >= 0 && p.Y >= 0 && p.X < terrain.Width && p.Y < terrain.Height;

        /// <summary>A diagonal step may brush past one blocked corner, but not squeeze between two.</summary>
        public static bool Squeezes(IGridTerrain terrain, GridPoint from, GridPoint d)
            => IsDiagonal(d) && !terrain.CanEnter(new GridPoint(from.X + d.X, from.Y)) && !terrain.CanEnter(new GridPoint(from.X, from.Y + d.Y));

        public static float Cost(IGridTerrain terrain, GridPoint to, GridPoint d) => (IsDiagonal(d) ? DiagonalCost : 1f) * terrain.MoveCost(to);

        public static int StepsBetween(GridPoint a, GridPoint b, bool diagonals)
            => diagonals ? a.StepsTo(b) : Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

        private static bool IsDiagonal(GridPoint d) => d.X != 0 && d.Y != 0;
    }
}
