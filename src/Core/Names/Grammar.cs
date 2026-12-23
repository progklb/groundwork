using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Groundwork.Foundation;

namespace Groundwork.Names
{
    /// <summary>
    /// Invents text from rules. A rule is a list of options, and an option can use other rules by putting their names in braces.
    /// <para><c>{end}</c> is replaced by an option of the rule "end". <c>{End}</c> does the same and starts with a capital.
    /// <c>{end?0.3}</c> is only there three times out of ten.</para>
    /// </summary>
    public sealed class Grammar
    {
        private const int DeepestNesting = 50;

        private readonly Dictionary<string, List<Part[]>> _rules = new Dictionary<string, List<Part[]>>();

        /// <summary>Adds options to a rule, and makes the rule if it is new. An option that is listed twice comes up twice as often.</summary>
        public Grammar Add(string rule, params string[] options)
        {
            if (string.IsNullOrEmpty(rule) || char.IsUpper(rule[0])) throw new ArgumentException($"'{rule}' can't be the name of a rule. Start it with a small letter.", nameof(rule));
            if (options.Length == 0) throw new ArgumentException($"The rule '{rule}' needs at least one option.", nameof(options));
            // All of them are read before any is added, so a mistake leaves the grammar as it was.
            var read = Array.ConvertAll(options, Read);
            if (!_rules.TryGetValue(rule, out var all)) _rules[rule] = all = new List<Part[]>();
            all.AddRange(read);
            return this;
        }

        public bool Has(string rule) => _rules.ContainsKey(rule);

        /// <summary>
        /// Invents a text by picking an option of this rule. <paramref name="given"/> fills in words that are only known now,
        /// such as the name of a town, and goes before a rule with the same name.
        /// </summary>
        public string Invent(Rng rng, string rule, params (string Name, string Text)[] given)
        {
            var text = new StringBuilder();
            Write(text, rng, rule, given, 0);
            return text.ToString();
        }

        private void Write(StringBuilder text, Rng rng, string rule, (string Name, string Text)[] given, int depth)
        {
            foreach (var (name, word) in given)
                if (name == rule) { text.Append(word); return; }
            if (!_rules.TryGetValue(rule, out var options)) throw new KeyNotFoundException($"There is no rule called '{rule}'.");
            if (depth > DeepestNesting) throw new InvalidOperationException($"The rule '{rule}' keeps using itself.");

            foreach (var part in options.Count == 1 ? options[0] : rng.Pick(options))
            {
                if (!part.IsRule) { text.Append(part.Text); continue; }
                if (part.Chance < 1f && !rng.Chance(part.Chance)) continue;
                int start = text.Length;
                Write(text, rng, part.Text, given, depth + 1);
                if (part.HasCapital && text.Length > start) text[start] = char.ToUpperInvariant(text[start]);
            }
        }

        private static Part[] Read(string option)
        {
            var parts = new List<Part>();
            int at = 0;
            while (at < option.Length)
            {
                int open = option.IndexOf('{', at);
                if (open < 0) open = option.Length;
                if (open > at) parts.Add(new Part(option.Substring(at, open - at)));
                if (open == option.Length) break;

                int close = option.IndexOf('}', open);
                if (close < 0) throw new FormatException($"'{option}' has a {{ without a }}.");
                parts.Add(ReadRule(option, option.Substring(open + 1, close - open - 1)));
                at = close + 1;
            }
            return parts.ToArray();
        }

        private static Part ReadRule(string option, string inside)
        {
            float chance = 1f;
            int mark = inside.IndexOf('?');
            if (mark >= 0)
            {
                if (!float.TryParse(inside.Substring(mark + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out chance) || !(chance >= 0f && chance <= 1f))
                    throw new FormatException($"The chance in '{option}' should be from 0 to 1, such as {{middle?0.3}}.");
                inside = inside.Substring(0, mark);
            }
            if (inside.Length == 0) throw new FormatException($"'{option}' has braces without a rule in them.");
            return new Part(char.ToLowerInvariant(inside[0]) + inside.Substring(1), chance, char.IsUpper(inside[0]));
        }

        /// <summary>Plain text, or a place where another rule goes.</summary>
        private readonly struct Part
        {
            public readonly string Text;
            public readonly bool IsRule, HasCapital;
            public readonly float Chance;

            public Part(string text) { Text = text; IsRule = HasCapital = false; Chance = 1f; }
            public Part(string rule, float chance, bool hasCapital) { Text = rule; IsRule = true; Chance = chance; HasCapital = hasCapital; }
        }
    }
}
