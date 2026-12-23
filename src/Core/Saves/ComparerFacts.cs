using System;
using System.Collections.Generic;
using System.Reflection;

namespace Groundwork.Saves
{
    /// <summary>
    /// How the dictionaries or sets of one type tell their keys apart. That is code, so a save only holds its name: one of the
    /// ordinary ways to compare text, or a constant of the program.
    /// </summary>
    internal sealed class ComparerFacts
    {
        // Constants have a dot in their name, so these can't be mistaken for one.
        private static readonly (string Name, object Comparer)[] Ordinary =
        {
            ("Ordinal", StringComparer.Ordinal), ("OrdinalIgnoreCase", StringComparer.OrdinalIgnoreCase),
            ("InvariantCulture", StringComparer.InvariantCulture), ("InvariantCultureIgnoreCase", StringComparer.InvariantCultureIgnoreCase),
        };

        private readonly PropertyInfo _comparer;
        private readonly ConstructorInfo _constructor;
        private readonly object _default;

        public ComparerFacts(Type collection, Type key)
        {
            _comparer = collection.GetProperty("Comparer")!;
            _constructor = collection.GetConstructor(new[] { typeof(IEqualityComparer<>).MakeGenericType(key) })!;
            _default = typeof(EqualityComparer<>).MakeGenericType(key).GetProperty("Default")!.GetValue(null)!;
        }

        /// <summary>What to save, or null for a collection that compares in the usual way.</summary>
        public string? NameOf(object collection, GraphSettings settings)
        {
            var comparer = _comparer.GetValue(collection)!;
            if (comparer.Equals(_default)) return null;
            foreach (var (name, ordinary) in Ordinary) if (comparer.Equals(ordinary)) return name;
            if (settings.TryName(comparer, out var constant)) return constant;
            throw new SaveException($"A collection that compares with {comparer.GetType().Name} cannot be saved. Keep that comparer in a static field, so that it can be saved by name.");
        }

        public static object Find(string name, GraphSettings settings)
        {
            foreach (var (known, comparer) in Ordinary) if (known == name) return comparer;
            return settings.Constant(name);
        }

        /// <summary>Whether a collection compares like this, where null is the usual way.</summary>
        public bool Uses(object collection, object? comparer) => _comparer.GetValue(collection)!.Equals(comparer ?? _default);

        public object Create(object comparer) => _constructor.Invoke(new[] { comparer });
    }
}
