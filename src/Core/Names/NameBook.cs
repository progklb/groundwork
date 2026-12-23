using System;
using System.Collections.Generic;

namespace Groundwork.Names
{
    /// <summary>Remembers which names are taken, so that no two people or places get the same one.</summary>
    public sealed class NameBook
    {
        private const int Tries = 20;

        private readonly HashSet<string> _taken = new HashSet<string>();

        public int Count => _taken.Count;
        public bool IsTaken(string name) => _taken.Contains(name);

        /// <summary>Takes this name, or returns false when somebody already has it.</summary>
        public bool TryTake(string name) => _taken.Add(name);

        /// <summary>Makes a name free again.</summary>
        public bool Release(string name) => _taken.Remove(name);

        /// <summary>
        /// Takes the first invented name that is free. When it keeps getting taken ones, it numbers the last one, as in "Bram II".
        /// </summary>
        public string Take(Func<string> invent)
        {
            string name = "";
            for (int i = 0; i < Tries; i++)
            {
                name = invent();
                if (TryTake(name)) return name;
            }
            for (int number = 2; ; number++)
            {
                var numbered = $"{name} {Roman(number)}";
                if (TryTake(numbered)) return numbered;
            }
        }

        private static readonly (int Value, string Text)[] Numerals =
        {
            (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"), (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
        };

        private static string Roman(int number)
        {
            string text = "";
            foreach (var (value, letters) in Numerals)
                for (; number >= value; number -= value) text += letters;
            return text;
        }
    }
}
