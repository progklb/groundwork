using System;
using System.Collections.Generic;
using System.Linq;

namespace Groundwork.Foundation
{
    /// <summary>
    /// Hands out items in a random order, but uses them all before any comes back, and never gives the same one twice in a row.
    /// It suits footsteps, music, hints and anything else where plain luck repeats itself too much.
    /// </summary>
    public sealed class ShuffleBag<T>
    {
        private readonly T[] _items;
        private readonly Rng _rng;
        private int _next;

        public ShuffleBag(IEnumerable<T> items, Rng rng)
        {
            _items = items.ToArray();
            if (_items.Length == 0) throw new ArgumentException("A bag needs at least one item.", nameof(items));
            _rng = rng;
            _rng.Shuffle(_items);
        }

        public int Count => _items.Length;

        public T Next()
        {
            if (_next == _items.Length)
            {
                // The one that was handed out last sits at the end. If it ends up in front, it trades places with another.
                var last = _items[_next - 1];
                _rng.Shuffle(_items);
                if (_items.Length > 1 && EqualityComparer<T>.Default.Equals(_items[0], last))
                {
                    int other = 1 + _rng.Next(_items.Length - 1);
                    (_items[0], _items[other]) = (_items[other], _items[0]);
                }
                _next = 0;
            }
            return _items[_next++];
        }
    }
}
