using System;
using System.Collections.Generic;
using Groundwork.Foundation;

namespace Groundwork.Pathfinding
{
    /// <summary>
    /// How far every tile is from the nearest of some goals. Work it out once, and any number of agents can follow it, which makes it
    /// much cheaper than a path each when a whole horde heads for the same place. It also answers "how far is the nearest well?".
    /// </summary>
    public sealed class DistanceField
    {
        private readonly IGridTerrain _terrain;
        private readonly bool _diagonals;
        private readonly float[] _distance;

        /// <param name="terrain">The map. If it changes, make a new field.</param>
        /// <param name="goals">Where to go. Goals do not have to be open.</param>
        /// <param name="maxDistance">Leaves out anything farther away than this, which is quicker.</param>
        /// <param name="diagonals">Whether diagonal steps are allowed.</param>
        public DistanceField(IGridTerrain terrain, IEnumerable<GridPoint> goals, float maxDistance = float.PositiveInfinity, bool diagonals = true)
        {
            _terrain = terrain;
            _diagonals = diagonals;
            _distance = new float[terrain.Width * terrain.Height];
            for (int i = 0; i < _distance.Length; i++) _distance[i] = float.PositiveInfinity;

            var open = new MinHeap<GridPoint>();
            foreach (var goal in goals)
            {
                if (!GridMoves.InBounds(terrain, goal)) continue;
                _distance[Index(goal)] = 0f;
                open.Push(goal, 0d);
            }

            // It spreads out from the goals, so every step is looked at backwards: agents walk from "from" to "to".
            while (open.Count > 0)
            {
                var to = open.Pop(out double found);
                float here = _distance[Index(to)];
                if (found > here) continue; // a shorter way was found since
                for (int i = 0; i < GridMoves.Directions(diagonals); i++)
                {
                    var d = GridPoint.Directions8[i];
                    var from = to - d;
                    if (!GridMoves.InBounds(terrain, from) || !terrain.CanEnter(from) || GridMoves.Squeezes(terrain, from, d)) continue;
                    float distance = here + GridMoves.Cost(terrain, to, d);
                    if (distance > maxDistance || distance >= _distance[Index(from)]) continue;
                    _distance[Index(from)] = distance;
                    open.Push(from, distance);
                }
            }
        }

        /// <summary>The cost of walking to the nearest goal, or infinity if there is no way.</summary>
        public float DistanceFrom(GridPoint point) => GridMoves.InBounds(_terrain, point) ? _distance[Index(point)] : float.PositiveInfinity;

        public bool CanReachGoal(GridPoint point) => !float.IsPositiveInfinity(DistanceFrom(point));

        /// <summary>The next tile on the way to the nearest goal. It is the same tile when already there, or when there is no way.</summary>
        public GridPoint NextStep(GridPoint from)
        {
            if (!CanReachGoal(from) || DistanceFrom(from) == 0f) return from;
            var best = from;
            float least = float.PositiveInfinity;
            for (int i = 0; i < GridMoves.Directions(_diagonals); i++)
            {
                var d = GridPoint.Directions8[i];
                var to = from + d;
                if (!CanReachGoal(to) || GridMoves.Squeezes(_terrain, from, d)) continue;
                float total = DistanceFrom(to) + GridMoves.Cost(_terrain, to, d);
                if (total < least) { least = total; best = to; }
            }
            return best;
        }

        private int Index(GridPoint p) => p.Y * _terrain.Width + p.X;
    }
}
