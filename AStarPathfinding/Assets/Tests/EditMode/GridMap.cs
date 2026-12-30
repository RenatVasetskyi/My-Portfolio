using System.Collections.Generic;
using Pathfinding;

namespace AStar.Tests.EditMode
{
    /// <summary>Lets a test draw its map as text: '#' is a wall, anything else is floor, the first row is y = 0.</summary>
    internal static class GridMap
    {
        public static NodeGrid Parse(params string[] rows)
        {
            bool[,] walkable = new bool[rows[0].Length, rows.Length];

            for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                walkable[x, y] = rows[y][x] != '#';

            return new NodeGrid(walkable);
        }

        public static int GetCost(Node start, List<Node> path)
        {
            int cost = 0;
            Node previous = start;

            foreach (Node node in path)
            {
                cost += PathFinder.GetDistance(previous, node);
                previous = node;
            }

            return cost;
        }
    }
}
