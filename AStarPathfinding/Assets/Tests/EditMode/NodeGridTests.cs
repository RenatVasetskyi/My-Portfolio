using System.Collections.Generic;
using NUnit.Framework;
using Pathfinding;

namespace AStar.Tests.EditMode
{
    [TestFixture]
    public class NodeGridTests
    {
        [TestCase(1, 1, 8, Description = "Middle")]
        [TestCase(0, 0, 3, Description = "Corner")]
        [TestCase(3, 2, 3, Description = "Opposite corner")]
        [TestCase(0, 1, 5, Description = "Left edge")]
        [TestCase(3, 1, 5, Description = "Right edge")]
        [TestCase(1, 0, 5, Description = "Bottom edge")]
        [TestCase(1, 2, 5, Description = "Top edge")]
        public void GetNeighbours_NeverLeavesTheGrid(int x, int y, int expectedCount)
        {
            NodeGrid grid = GridMap.Parse("....", "....", "....");
            List<Node> neighbours = new();

            grid.GetNeighbours(grid[x, y], neighbours);

            Assert.That(neighbours, Has.Count.EqualTo(expectedCount));
            Assert.That(neighbours, Is.Unique);
            Assert.That(neighbours, Has.No.Member(grid[x, y]));
        }

        [Test]
        public void GetNeighbours_ReusedList_ForgetsThePreviousCell()
        {
            NodeGrid grid = GridMap.Parse("....", "....", "....");
            List<Node> neighbours = new();

            grid.GetNeighbours(grid[1, 1], neighbours);
            grid.GetNeighbours(grid[0, 0], neighbours);

            Assert.That(neighbours, Has.Count.EqualTo(3));
        }

        [Test]
        public void GetNeighbours_SingleCellGrid_HasNone()
        {
            NodeGrid grid = GridMap.Parse(".");
            List<Node> neighbours = new();

            grid.GetNeighbours(grid[0, 0], neighbours);

            Assert.That(neighbours, Is.Empty);
        }
    }
}
