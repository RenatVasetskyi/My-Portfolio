using System.Collections.Generic;

namespace Pathfinding
{
    /// <summary>A rectangular map of walkable and blocked cells. Knows nothing about the scene it was built from.</summary>
    public sealed class NodeGrid
    {
        private readonly Node[,] _nodes;

        public int Count => Width * Height;
        public int Height { get; }
        public Node this[int x, int y] => _nodes[x, y];
        public int Width { get; }

        public NodeGrid(bool[,] walkable)
        {
            Width = walkable.GetLength(0);
            Height = walkable.GetLength(1);
            _nodes = new Node[Width, Height];

            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                _nodes[x, y] = new Node(x, y, walkable[x, y]);
        }

        /// <summary>
        ///     Fills <paramref name="neighbours" /> with the up to eight cells around <paramref name="node" />. The
        ///     caller owns the list, so a search over thousands of cells allocates nothing here.
        /// </summary>
        public void GetNeighbours(Node node, List<Node> neighbours)
        {
            neighbours.Clear();

            for (int x = node.GridX - 1; x <= node.GridX + 1; x++)
            for (int y = node.GridY - 1; y <= node.GridY + 1; y++)
            {
                bool isNodeItself = x == node.GridX && y == node.GridY;

                if (!isNodeItself && IsInside(x, y))
                    neighbours.Add(_nodes[x, y]);
            }
        }

        private bool IsInside(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }
    }
}
