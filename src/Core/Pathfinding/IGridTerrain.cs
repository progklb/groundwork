using System;
using Groundwork.Foundation;

namespace Groundwork.Pathfinding
{
    /// <summary>What a path search needs to know about a grid. Make one for each kind of traveller, as a bird and a boat see different maps.</summary>
    public interface IGridTerrain
    {
        int Width { get; }
        int Height { get; }

        bool CanEnter(GridPoint point);

        /// <summary>What a straight step onto this tile costs. A normal tile is 1, and a diagonal step costs about 1.4 times as much.</summary>
        float MoveCost(GridPoint point);
    }

    /// <summary>A simple terrain to start with: a grid of costs, where some tiles are blocked.</summary>
    public sealed class GridTerrain : IGridTerrain
    {
        private readonly float[] _costs;

        public int Width { get; }
        public int Height { get; }

        public GridTerrain(int width, int height, float cost = 1f)
        {
            if (width < 1) throw new ArgumentOutOfRangeException(nameof(width), width, "A grid needs to be at least 1 wide.");
            if (height < 1) throw new ArgumentOutOfRangeException(nameof(height), height, "A grid needs to be at least 1 high.");
            Width = width;
            Height = height;
            _costs = new float[width * height];
            for (int i = 0; i < _costs.Length; i++) _costs[i] = cost;
        }

        /// <summary>Makes a grid from rows of text, for tests and quick levels. '#' is a wall and a digit is a cost. Anything else costs 1.</summary>
        public static GridTerrain Parse(params string[] rows)
        {
            var terrain = new GridTerrain(rows[0].Length, rows.Length);
            for (int y = 0; y < rows.Length; y++)
            {
                if (rows[y].Length != terrain.Width) throw new ArgumentException($"Row {y} is {rows[y].Length} long, but the first is {terrain.Width}.", nameof(rows));
                for (int x = 0; x < terrain.Width; x++)
                {
                    char c = rows[y][x];
                    if (c == '#') terrain.Block(new GridPoint(x, y));
                    else if (c >= '1' && c <= '9') terrain.SetCost(new GridPoint(x, y), c - '0');
                }
            }
            return terrain;
        }

        public void Block(GridPoint point) => _costs[Index(point)] = float.PositiveInfinity;

        /// <summary>Sets what it costs to enter a tile, and opens it if it was blocked.</summary>
        public void SetCost(GridPoint point, float cost)
        {
            if (!(cost > 0f)) throw new ArgumentOutOfRangeException(nameof(cost), cost, "A move has to cost more than 0.");
            _costs[Index(point)] = cost;
        }

        public bool CanEnter(GridPoint point) => !float.IsPositiveInfinity(_costs[Index(point)]);

        public float MoveCost(GridPoint point) => CanEnter(point) ? _costs[Index(point)] : 1f;

        private int Index(GridPoint p)
            => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height ? p.Y * Width + p.X : throw new ArgumentOutOfRangeException(nameof(p), $"{p} is outside the grid.");
    }
}
