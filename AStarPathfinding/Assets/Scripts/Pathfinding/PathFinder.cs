using System;
using System.Collections.Generic;

namespace Pathfinding
{
    /// <summary>
    ///     A* over a <see cref="NodeGrid" /> with eight directions. Costs are integers, 10 for a straight step and 14
    ///     for a diagonal one, and the octile heuristic never overestimates them, so the path found is the cheapest.
    ///     One instance reuses its buffers between searches and is therefore not thread-safe.
    /// </summary>
    public sealed class PathFinder
    {
        public const int StraightCost = 10;
        public const int DiagonalCost = 14;

        private readonly HashSet<Node> _closed = new();
        private readonly NodeGrid _grid;
        private readonly List<Node> _neighbours = new(8);
        private readonly Heap<Node> _open;

        public PathFinder(NodeGrid grid)
        {
            _grid = grid;
            _open = new Heap<Node>(grid.Count);
        }

        /// <summary>
        ///     Writes the steps from <paramref name="start" /> (not included) to <paramref name="target" /> (included)
        ///     into <paramref name="path" />. Returns false, with an empty path, when the target cannot be reached.
        /// </summary>
        public bool TryFindPath(Node start, Node target, List<Node> path)
        {
            path.Clear();

            if (!target.Walkable)
                return false;

            _open.Clear();
            _closed.Clear();
            start.GCost = 0;
            start.HCost = GetDistance(start, target);
            _open.Add(start);

            while (_open.Count > 0)
            {
                Node current = _open.RemoveFirst();

                if (current == target)
                {
                    WritePath(start, target, path);
                    return true;
                }

                _closed.Add(current);
                VisitNeighbours(current, target);
            }

            return false;
        }

        /// <summary>The cost of walking between two cells with nothing in the way.</summary>
        public static int GetDistance(Node from, Node to)
        {
            int distanceX = Math.Abs(from.GridX - to.GridX);
            int distanceY = Math.Abs(from.GridY - to.GridY);
            int diagonal = Math.Min(distanceX, distanceY);
            int straight = Math.Max(distanceX, distanceY) - diagonal;
            return DiagonalCost * diagonal + StraightCost * straight;
        }

        private void VisitNeighbours(Node current, Node target)
        {
            _grid.GetNeighbours(current, _neighbours);

            foreach (Node neighbour in _neighbours)
            {
                if (!neighbour.Walkable || _closed.Contains(neighbour))
                    continue;

                int cost = current.GCost + GetDistance(current, neighbour);
                bool isOpen = _open.Contains(neighbour);

                if (isOpen && cost >= neighbour.GCost)
                    continue;

                neighbour.GCost = cost;
                neighbour.HCost = GetDistance(neighbour, target);
                neighbour.Parent = current;

                if (isOpen)
                    _open.UpdateItem(neighbour);
                else
                    _open.Add(neighbour);
            }
        }

        private static void WritePath(Node start, Node target, List<Node> path)
        {
            for (Node node = target; node != start; node = node.Parent)
                path.Add(node);

            path.Reverse();
        }
    }
}
