using System;
using System.Collections.Generic;
using Groundwork.Foundation;

namespace Groundwork.Pathfinding
{
    /// <summary>A way across a map. The start is not part of it.</summary>
    public sealed class Path<TNode>
    {
        public IReadOnlyList<TNode> Steps { get; }

        /// <summary>False when there is no way to the goal, or the search gave up. The steps then lead as near to it as was found.</summary>
        public bool ReachesGoal { get; }

        public float Cost { get; }

        internal Path(IReadOnlyList<TNode> steps, bool reachesGoal, float cost) { Steps = steps; ReachesGoal = reachesGoal; Cost = cost; }
    }

    /// <summary>
    /// Finds a cheap way across a grid with A*. Keep one for each map size and use it again, as it reuses its memory.
    /// </summary>
    public sealed class GridPathfinder
    {
        private readonly int _width, _height;

        /// <summary>Notes for the search under way. They mean nothing between searches.</summary>
        private sealed class Notes
        {
            public readonly float[] Cost;
            public readonly int[] CameFrom, SeenIn;
            public readonly MinHeap<int> Open = new MinHeap<int>();
            public int Search;

            public Notes(int tiles)
            {
                Cost = new float[tiles];
                CameFrom = new int[tiles];
                SeenIn = new int[tiles];
            }

            public void Add(int index, float cost, int cameFrom)
            {
                SeenIn[index] = Search;
                Cost[index] = cost;
                CameFrom[index] = cameFrom;
            }
        }

        // Made by the first search and not by the constructor, because a finder that comes from a save has not been through it.
        [NonSerialized] private Notes? _notes;

        /// <summary>The most tiles one search may look at. This keeps a crowd of agents cheap, and a search that runs out gives a partial way.</summary>
        public int NodeBudget { get; set; } = int.MaxValue;

        /// <summary>Whether diagonal steps are allowed.</summary>
        public bool Diagonals { get; set; } = true;

        /// <summary>
        /// The lowest move cost on the map. Set it when some tiles, such as roads, cost less than 1, or the way found may not be the
        /// cheapest. A higher number searches faster and less carefully.
        /// </summary>
        public float CheapestMove { get; set; } = 1f;

        public GridPathfinder(int width, int height)
        {
            if (width < 1) throw new ArgumentOutOfRangeException(nameof(width), width, "A grid needs to be at least 1 wide.");
            if (height < 1) throw new ArgumentOutOfRangeException(nameof(height), height, "A grid needs to be at least 1 high.");
            _width = width;
            _height = height;
        }

        /// <summary>
        /// Finds the way from start to goal. The goal itself does not have to be open, so an agent can walk up to a chest or an enemy.
        /// </summary>
        public Path<GridPoint> Find(IGridTerrain terrain, GridPoint start, GridPoint goal)
        {
            if (terrain.Width != _width || terrain.Height != _height)
                throw new ArgumentException($"This pathfinder is for grids of {_width} by {_height}, not {terrain.Width} by {terrain.Height}.", nameof(terrain));
            if (start == goal) return new Path<GridPoint>(Array.Empty<GridPoint>(), true, 0f);
            if (!GridMoves.InBounds(terrain, start) || !GridMoves.InBounds(terrain, goal)) return new Path<GridPoint>(Array.Empty<GridPoint>(), false, 0f);

            var notes = _notes ??= new Notes(_width * _height);
            // Each search has a number, so the notes of the one before need no clearing.
            if (++notes.Search == int.MaxValue) { Array.Clear(notes.SeenIn, 0, notes.SeenIn.Length); notes.Search = 1; }
            notes.Open.Clear();

            int startIndex = Index(start), goalIndex = Index(goal);
            float nearest = Guess(start, goal);
            int nearestIndex = startIndex;
            notes.Add(startIndex, 0f, -1);
            notes.Open.Push(startIndex, nearest);

            for (int looked = 0; notes.Open.Count > 0 && looked < NodeBudget; looked++)
            {
                int current = notes.Open.Pop();
                if (current == goalIndex) { nearestIndex = goalIndex; break; }
                var from = Point(current);

                for (int i = 0; i < GridMoves.Directions(Diagonals); i++)
                {
                    var d = GridPoint.Directions8[i];
                    var to = from + d;
                    if (!GridMoves.InBounds(terrain, to)) continue;
                    if (to != goal && !terrain.CanEnter(to)) continue;
                    if (GridMoves.Squeezes(terrain, from, d)) continue;

                    int index = Index(to);
                    float cost = notes.Cost[current] + GridMoves.Cost(terrain, to, d);
                    if (notes.SeenIn[index] == notes.Search && cost >= notes.Cost[index]) continue;
                    notes.Add(index, cost, current);
                    float left = Guess(to, goal);
                    notes.Open.Push(index, cost + left);
                    if (left < nearest) { nearest = left; nearestIndex = index; }
                }
            }

            var steps = new List<GridPoint>();
            for (int i = nearestIndex; i != startIndex; i = notes.CameFrom[i]) steps.Add(Point(i));
            steps.Reverse();
            return new Path<GridPoint>(steps, nearestIndex == goalIndex, notes.Cost[nearestIndex]);
        }

        private float Guess(GridPoint a, GridPoint b) => GridMoves.StepsBetween(a, b, Diagonals) * CheapestMove;
        private int Index(GridPoint p) => p.Y * _width + p.X;
        private GridPoint Point(int i) => new GridPoint(i % _width, i / _width);
    }
}
