using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Groundwork.Foundation;

namespace Groundwork.Names
{
    /// <summary>
    /// Learns what names sound like from examples, and invents new ones in the same style. Give it at least twenty or so,
    /// because with only a few it mostly repeats them.
    /// </summary>
    public sealed class NameModel
    {
        private const char End = '\0';
        private const int Tries = 100;

        private readonly int _memory;
        private readonly HashSet<string> _examples = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        /// <summary>For each few letters, every letter that came next in the examples.</summary>
        private readonly Dictionary<string, List<char>> _next = new Dictionary<string, List<char>>();

        /// <param name="memory">How many letters it looks back. 1 is wild, 2 sounds right for most names, and 3 stays close to the examples.</param>
        public NameModel(IEnumerable<string> examples, int memory = 2)
        {
            if (memory < 1) throw new ArgumentOutOfRangeException(nameof(memory), memory, "It has to look back at least one letter.");
            _memory = memory;
            foreach (var example in examples)
            {
                var name = example.Trim();
                if (name.Length > 0 && _examples.Add(name)) Learn(name.ToLowerInvariant());
            }
            if (_examples.Count == 0) throw new ArgumentException("It needs at least one example.", nameof(examples));
        }

        private void Learn(string name)
        {
            for (int i = 0; i <= name.Length; i++)
            {
                var before = Before(name, i);
                if (!_next.TryGetValue(before, out var letters)) _next[before] = letters = new List<char>();
                letters.Add(i < name.Length ? name[i] : End);
            }
        }

        private string Before(string name, int at) => name.Substring(Math.Max(0, at - _memory), Math.Min(at, _memory)).PadLeft(_memory);

        /// <summary>
        /// Invents a name that is not one of the examples. When the examples leave no room for a new one of this length, it
        /// returns the example that comes closest, so there is always a name.
        /// </summary>
        public string Invent(Rng rng, int minLength = 3, int maxLength = 12)
        {
            if (minLength < 1 || maxLength < minLength) throw new ArgumentOutOfRangeException(nameof(maxLength), $"{minLength} to {maxLength} is not a range of lengths.");
            for (int i = 0; i < Tries; i++)
            {
                var name = Write(rng, maxLength);
                if (name != null && name.Length >= minLength && !_examples.Contains(name)) return Capitals(name);
            }
            return Capitals(rng.Pick(_examples.GroupBy(e => Math.Max(0, minLength - e.Length) + Math.Max(0, e.Length - maxLength)).OrderBy(g => g.Key).First().ToList()));
        }

        /// <summary>One attempt, or null when it gets too long.</summary>
        private string? Write(Rng rng, int maxLength)
        {
            var name = new StringBuilder();
            while (true)
            {
                char letter = rng.Pick(_next[Before(name.ToString(), name.Length)]);
                if (letter == End) return name.ToString();
                if (name.Length == maxLength) return null;
                name.Append(letter);
            }
        }

        /// <summary>A capital at the start of every word, and after a hyphen.</summary>
        private static string Capitals(string name)
        {
            var letters = name.ToCharArray();
            for (int i = 0; i < letters.Length; i++)
                if (i == 0 || letters[i - 1] == ' ' || letters[i - 1] == '-') letters[i] = char.ToUpperInvariant(letters[i]);
            return new string(letters);
        }
    }
}
