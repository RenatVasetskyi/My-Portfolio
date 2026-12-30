namespace Pathfinding
{
    /// <summary>One grid cell plus the working data of the last search that visited it.</summary>
    public sealed class Node : IHeapItem<Node>
    {
        public int GridX { get; }
        public int GridY { get; }
        public bool Walkable { get; }

        /// <summary>Cost of the best known way here from the start.</summary>
        internal int GCost { get; set; }

        /// <summary>Estimate of what is left to the target.</summary>
        internal int HCost { get; set; }

        internal Node Parent { get; set; }

        int IHeapItem<Node>.HeapIndex { get; set; }

        private int FCost => GCost + HCost;

        public Node(int gridX, int gridY, bool walkable)
        {
            GridX = gridX;
            GridY = gridY;
            Walkable = walkable;
        }

        // Cheaper means greater, because the heap hands out its greatest item first. On equal totals the node closer
        // to the target wins, which keeps the search from fanning out over ties.
        public int CompareTo(Node other)
        {
            int byTotal = other.FCost.CompareTo(FCost);
            return byTotal != 0 ? byTotal : other.HCost.CompareTo(HCost);
        }
    }
}
