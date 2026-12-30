using System;

namespace Pathfinding
{
    /// <summary>
    ///     An item that remembers its own place in the heap, so <see cref="Heap{T}" /> can find it without a search.
    ///     Comparing greater means "leaves the heap earlier".
    /// </summary>
    public interface IHeapItem<T> : IComparable<T>
    {
        int HeapIndex { get; set; }
    }
}
