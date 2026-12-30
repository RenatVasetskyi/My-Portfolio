using Demo;
using NUnit.Framework;
using UnityEngine;

namespace AStar.Tests.EditMode
{
    [TestFixture]
    public class GridAreaTests
    {
        private static readonly Vector3 Center = new(5f, 0f, -3f);

        [TestCase(0.5f)]
        [TestCase(1f)]
        [TestCase(2f)]
        public void GetCell_OfEveryCellCenter_IsThatCell(float cellSize)
        {
            GridArea area = new(Center, new Vector2(10f, 6f), cellSize);

            for (int x = 0; x < area.Width; x++)
            for (int y = 0; y < area.Height; y++)
                Assert.That(area.GetCell(area.GetCellCenter(x, y)), Is.EqualTo(new Vector2Int(x, y)));
        }

        [TestCase(0.5f)]
        [TestCase(2f)]
        public void FirstCell_StartsAtTheCornerOfTheArea(float cellSize)
        {
            GridArea area = new(Center, new Vector2(10f, 6f), cellSize);
            Vector3 corner = area.GetCellCenter(0, 0) - new Vector3(cellSize, 0f, cellSize) * 0.5f;

            Assert.That(corner, Is.EqualTo(new Vector3(0f, 0f, -6f)));
        }

        [Test]
        public void GetCell_OutsideTheArea_ClampsToTheEdge()
        {
            GridArea area = new(Vector3.zero, new Vector2(4f, 4f), 1f);

            Assert.That(area.GetCell(new Vector3(-100f, 0f, 100f)), Is.EqualTo(new Vector2Int(0, 3)));
        }
    }
}
