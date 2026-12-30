using System;

namespace Pathfinding
{
    /// <summary>
    ///     Fixed-size binary heap. Adding, removing the first item and re-sorting one whose priority rose are all
    ///     O(log n); <see cref="Contains" /> is O(1).
    /// </summary>
    public sealed class Heap<T> where T : class, IHeapItem<T>
    {
        private readonly T[] _items;

        public int Count { get; private set; }

        public Heap(int maxSize)
        {
            _items = new T[maxSize];
        }

        public void Add(T item)
        {
            item.HeapIndex = Count;
            _items[Count] = item;
            Count++;
            SortUp(item);
        }

        public T RemoveFirst()
        {
            if (Count == 0)
                throw new InvalidOperationException("The heap is empty.");

            T first = _items[0];
            T last = _items[Count - 1];
            Count--;
            _items[Count] = null;

            if (Count > 0)
            {
                _items[0] = last;
                last.HeapIndex = 0;
                SortDown(last);
            }

            return first;
        }

        public bool Contains(T item)
        {
            return item.HeapIndex < Count && ReferenceEquals(_items[item.HeapIndex], item);
        }

        /// <summary>Call after an item's priority rose; the heap cannot notice the change by itself.</summary>
        public void UpdateItem(T item)
        {
            SortUp(item);
        }

        public void Clear()
        {
            Array.Clear(_items, 0, Count);
            Count = 0;
        }

        private void SortUp(T item)
        {
            while (item.HeapIndex > 0)
            {
                T parent = _items[(item.HeapIndex - 1) / 2];

                if (item.CompareTo(parent) <= 0)
                    return;

                Swap(item, parent);
            }
        }

        private void SortDown(T item)
        {
            while (true)
            {
                int left = item.HeapIndex * 2 + 1;
                int right = left + 1;

                if (left >= Count)
                    return;

                int best = right < Count && _items[right].CompareTo(_items[left]) > 0 ? right : left;

                if (item.CompareTo(_items[best]) >= 0)
                    return;

                Swap(item, _items[best]);
            }
        }

        private void Swap(T first, T second)
        {
            _items[first.HeapIndex] = second;
            _items[second.HeapIndex] = first;
            (first.HeapIndex, second.HeapIndex) = (second.HeapIndex, first.HeapIndex);
        }
    }
}
