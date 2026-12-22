using System;
using System.Collections.Generic;
using Groundwork.Foundation;

namespace Groundwork.Pathfinding
{
    /// <summary>
    /// Finds the cheapest way through anything made of places and links: towns and roads, hex maps, rooms and doors, or even the
    /// steps of a plan.
    /// </summary>
    public sealed class GraphPathfinder<TNode> where TNode : notnull
    {
        private readonly Func<TNode, IEnumerable<(TNode to, float cost)>> _links;
        private readonly Func<TNode, TNode, float>? _guess;

        /// <summary>The most places one search may look at.</summary>
        public int NodeBudget { get; set; } = int.MaxValue;

        /// <param name="links">Where you can go from a place, and what each step costs.</param>
        /// <param name="guess">A quick guess at the cost between two places, to search in the right direction first. It must never be
        /// too high, or the way found may not be the cheapest. Without it the search spreads out evenly.</param>
        public GraphPathfinder(Func<TNode, IEnumerable<(TNode to, float cost)>> links, Func<TNode, TNode, float>? guess = null)
        {
            _links = links ?? throw new ArgumentNullException(nameof(links));
            _guess = guess;
        }

        public Path<TNode> Find(TNode start, TNode goal)
        {
            var same = EqualityComparer<TNode>.Default;
            float Guess(TNode node) => _guess?.Invoke(node, goal) ?? 0f;

            var costs = new Dictionary<TNode, float> { [start] = 0f };
            var cameFrom = new Dictionary<TNode, TNode>();
            var open = new MinHeap<(TNode node, float cost)>();
            var nearest = start;
            float nearestGuess = Guess(start);
            open.Push((start, 0f), nearestGuess);

            for (int looked = 0; open.Count > 0 && looked < NodeBudget;)
            {
                var (current, costHere) = open.Pop();
                if (same.Equals(current, goal)) return Trace(goal, true);
                if (costHere > costs[current]) continue; // a cheaper way here was found since
                looked++;
                foreach (var (to, step) in _links(current))
                {
                    if (!(step >= 0f)) throw new InvalidOperationException($"The step from {current} to {to} costs {step}, but a cost cannot be below 0.");
                    float cost = costHere + step;
                    if (costs.TryGetValue(to, out float known) && cost >= known) continue;
                    costs[to] = cost;
                    cameFrom[to] = current;
                    float left = Guess(to);
                    open.Push((to, cost), cost + left);
                    if (left < nearestGuess) { nearestGuess = left; nearest = to; }
                }
            }
            return Trace(nearest, false);

            Path<TNode> Trace(TNode end, bool reaches)
            {
                var steps = new List<TNode>();
                for (var node = end; !same.Equals(node, start); node = cameFrom[node]) steps.Add(node);
                steps.Reverse();
                return new Path<TNode>(steps, reaches, costs[end]);
            }
        }
    }
}
