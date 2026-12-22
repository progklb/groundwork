using System;
using System.Collections.Generic;

namespace Groundwork.Pathfinding
{
    /// <summary>A queue that always gives back the item with the lowest priority number.</summary>
    internal sealed class MinHeap<T>
    {
        private readonly List<(T item, double priority)> _heap = new List<(T, double)>();

        public int Count => _heap.Count;

        public void Clear() => _heap.Clear();

        public void Push(T item, double priority)
        {
            _heap.Add((item, priority));
            int i = _heap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (_heap[parent].priority <= _heap[i].priority) break;
                (_heap[parent], _heap[i]) = (_heap[i], _heap[parent]);
                i = parent;
            }
        }

        /// <summary>Looks at the next item and its priority without taking it out.</summary>
        public T Peek(out double priority)
        {
            if (_heap.Count == 0) throw new InvalidOperationException("The heap is empty.");
            priority = _heap[0].priority;
            return _heap[0].item;
        }

        public T Pop() => Pop(out _);

        public T Pop(out double priority)
        {
            T top = Peek(out priority);
            int last = _heap.Count - 1;
            _heap[0] = _heap[last];
            _heap.RemoveAt(last);
            int i = 0;
            while (true)
            {
                int left = i * 2 + 1, right = left + 1, least = i;
                if (left < _heap.Count && _heap[left].priority < _heap[least].priority) least = left;
                if (right < _heap.Count && _heap[right].priority < _heap[least].priority) least = right;
                if (least == i) return top;
                (_heap[least], _heap[i]) = (_heap[i], _heap[least]);
                i = least;
            }
        }
    }
}
