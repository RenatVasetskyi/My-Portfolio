using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Pathfinding;

namespace AStar.Tests.EditMode
{
    [TestFixture]
    public class HeapTests
    {
        [Test]
        public void RemoveFirst_ReturnsItemsFromHighestToLowest()
        {
            Random random = new(7);
            List<Item> items = Enumerable.Range(0, 200).Select(_ => new Item(random.Next(50))).ToList();
            Heap<Item> heap = new(items.Count);
            items.ForEach(heap.Add);

            List<int> removed = new();

            while (heap.Count > 0)
                removed.Add(heap.RemoveFirst().Priority);

            Assert.That(removed, Is.EqualTo(items.Select(item => item.Priority).OrderByDescending(p => p)));
        }

        [Test]
        public void UpdateItem_PriorityRose_LeavesTheHeapEarlier()
        {
            Heap<Item> heap = new(3);
            Item last = new(1);
            heap.Add(new Item(3));
            heap.Add(new Item(2));
            heap.Add(last);

            last.Priority = 10;
            heap.UpdateItem(last);

            Assert.That(heap.RemoveFirst(), Is.SameAs(last));
        }

        [Test]
        public void Contains_OnlyWhileTheItemIsInside()
        {
            Heap<Item> heap = new(2);
            Item item = new(1);

            Assert.That(heap.Contains(item), Is.False, "before it is added");

            heap.Add(item);
            Assert.That(heap.Contains(item), Is.True);

            heap.RemoveFirst();
            Assert.That(heap.Contains(item), Is.False, "after the last item is removed");
        }

        [Test]
        public void Clear_EmptiesTheHeap()
        {
            Heap<Item> heap = new(2);
            Item item = new(1);
            heap.Add(item);

            heap.Clear();

            Assert.That(heap.Count, Is.Zero);
            Assert.That(heap.Contains(item), Is.False);
        }

        [Test]
        public void RemoveFirst_EmptyHeap_Throws()
        {
            Heap<Item> heap = new(1);

            Assert.Throws<InvalidOperationException>(() => heap.RemoveFirst());
        }

        private sealed class Item : IHeapItem<Item>
        {
            public int HeapIndex { get; set; }
            public int Priority { get; set; }

            public Item(int priority)
            {
                Priority = priority;
            }

            public int CompareTo(Item other)
            {
                return Priority.CompareTo(other.Priority);
            }
        }
    }
}
