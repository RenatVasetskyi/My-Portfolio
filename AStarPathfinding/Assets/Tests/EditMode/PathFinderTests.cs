using System;
using System.Collections.Generic;
using NUnit.Framework;
using Pathfinding;

namespace AStar.Tests.EditMode
{
    [TestFixture]
    public class PathFinderTests
    {
        private readonly List<Node> _path = new();

        [Test]
        public void TryFindPath_StartIsTheTarget_SucceedsWithNoSteps()
        {
            NodeGrid grid = GridMap.Parse("...", "...");

            bool found = new PathFinder(grid).TryFindPath(grid[1, 1], grid[1, 1], _path);

            Assert.That(found, Is.True);
            Assert.That(_path, Is.Empty);
        }

        [Test]
        public void TryFindPath_CornerToCorner_ReachesTheTarget()
        {
            NodeGrid grid = GridMap.Parse("....", "....", "....", "....");

            bool found = new PathFinder(grid).TryFindPath(grid[0, 0], grid[3, 3], _path);

            Assert.That(found, Is.True);
            Assert.That(_path, Is.EqualTo(new[] { grid[1, 1], grid[2, 2], grid[3, 3] }));
        }

        [Test]
        public void TryFindPath_WallAcrossTheMap_Fails()
        {
            NodeGrid grid = GridMap.Parse(
                "..#..",
                "..#..",
                "..#..");

            bool found = new PathFinder(grid).TryFindPath(grid[0, 1], grid[4, 1], _path);

            Assert.That(found, Is.False);
            Assert.That(_path, Is.Empty);
        }

        [Test]
        public void TryFindPath_TargetInsideAWall_Fails()
        {
            NodeGrid grid = GridMap.Parse("..#");

            Assert.That(new PathFinder(grid).TryFindPath(grid[0, 0], grid[2, 0], _path), Is.False);
        }

        [Test]
        public void TryFindPath_WallInTheWay_WalksAroundIt()
        {
            NodeGrid grid = GridMap.Parse(
                ".....",
                ".###.",
                ".....");

            new PathFinder(grid).TryFindPath(grid[0, 1], grid[4, 1], _path);

            Assert.That(_path, Has.All.Matches<Node>(node => node.Walkable));
            Assert.That(GridMap.GetCost(grid[0, 1], _path), Is.EqualTo(14 + 10 + 10 + 14));
        }

        // A plain relaxation over the whole map is too slow for a game but trivially correct, so it is the referee.
        [Test]
        public void TryFindPath_RandomMaps_IsAsCheapAsAnExhaustiveSearch([Range(0, 199)] int seed)
        {
            Random random = new(seed);
            NodeGrid grid = CreateRandomGrid(random, 14, 11);
            Node start = PickWalkable(grid, random);
            Node target = PickWalkable(grid, random);
            int cheapest = FindCheapestCost(grid, start, target);

            bool found = new PathFinder(grid).TryFindPath(start, target, _path);

            Assert.That(found, Is.EqualTo(cheapest != int.MaxValue));

            if (found)
                Assert.That(GridMap.GetCost(start, _path), Is.EqualTo(cheapest));
        }

        [Test]
        public void TryFindPath_ReusedForAnotherSearch_IsNotAffectedByTheFirst([Range(0, 49)] int seed)
        {
            Random random = new(seed);
            NodeGrid grid = CreateRandomGrid(random, 14, 11);
            PathFinder pathFinder = new(grid);
            pathFinder.TryFindPath(PickWalkable(grid, random), PickWalkable(grid, random), _path);
            Node start = PickWalkable(grid, random);
            Node target = PickWalkable(grid, random);

            bool found = pathFinder.TryFindPath(start, target, _path);

            Assert.That(found, Is.EqualTo(FindCheapestCost(grid, start, target) != int.MaxValue));

            if (found)
                Assert.That(GridMap.GetCost(start, _path), Is.EqualTo(FindCheapestCost(grid, start, target)));
        }

        private static NodeGrid CreateRandomGrid(Random random, int width, int height)
        {
            bool[,] walkable = new bool[width, height];

            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                walkable[x, y] = random.NextDouble() > 0.35;

            walkable[0, 0] = true;
            return new NodeGrid(walkable);
        }

        private static Node PickWalkable(NodeGrid grid, Random random)
        {
            while (true)
            {
                Node node = grid[random.Next(grid.Width), random.Next(grid.Height)];

                if (node.Walkable)
                    return node;
            }
        }

        private static int FindCheapestCost(NodeGrid grid, Node start, Node target)
        {
            Dictionary<Node, int> costs = new() { [start] = 0 };
            List<Node> neighbours = new();
            bool improved = true;

            while (improved)
            {
                improved = false;

                foreach (Node node in new List<Node>(costs.Keys))
                {
                    grid.GetNeighbours(node, neighbours);

                    foreach (Node neighbour in neighbours)
                    {
                        int cost = costs[node] + PathFinder.GetDistance(node, neighbour);

                        if (!neighbour.Walkable || costs.TryGetValue(neighbour, out int known) && known <= cost)
                            continue;

                        costs[neighbour] = cost;
                        improved = true;
                    }
                }
            }

            return costs.TryGetValue(target, out int result) ? result : int.MaxValue;
        }
    }
}
