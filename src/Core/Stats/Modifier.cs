using System;

namespace Groundwork.Stats
{
    public enum ModifierKind
    {
        /// <summary>Added to the base value.</summary>
        Flat,
        /// <summary>A share of the base, such as 0.2 for 20% more. Several are added together first.</summary>
        Percent,
        /// <summary>Multiplies the result, such as 0.5 for half. Each one counts in full.</summary>
        Multiplier
    }

    /// <summary>
    /// One thing that changes a stat, such as a sword, a potion or a broken leg. It can be added to several stats, and used again.
    /// </summary>
    public sealed class Modifier
    {
        public ModifierKind Kind { get; }
        public float Amount { get; }

        /// <summary>Where it comes from, such as an item. It is used to take the modifier away again, and to explain the stat to the player.</summary>
        public object? Source { get; }

        /// <summary>
        /// How long it lasts, or infinity. In <see cref="Stat.Modifiers"/> it is how long it still lasts there, as each stat counts down
        /// for itself.
        /// </summary>
        public float TimeLeft { get; private set; }

        /// <summary>The modifier this was started from, for one that is counting down on a stat.</summary>
        private Modifier? _original;

        private Modifier(ModifierKind kind, float amount, object? source, float duration)
        {
            if (!(duration > 0f)) throw new ArgumentOutOfRangeException(nameof(duration), duration, "A modifier has to last longer than 0.");
            Kind = kind;
            Amount = amount;
            Source = source;
            TimeLeft = duration;
        }

        public static Modifier Flat(float amount, object? source = null, float duration = float.PositiveInfinity) => new Modifier(ModifierKind.Flat, amount, source, duration);
        public static Modifier Percent(float share, object? source = null, float duration = float.PositiveInfinity) => new Modifier(ModifierKind.Percent, share, source, duration);
        public static Modifier Multiplier(float factor, object? source = null, float duration = float.PositiveInfinity) => new Modifier(ModifierKind.Multiplier, factor, source, duration);

        /// <summary>What a stat holds on to. One that runs out is copied, so that it can count down there without changing anywhere else.</summary>
        internal Modifier Started() => float.IsPositiveInfinity(TimeLeft) ? this : new Modifier(Kind, Amount, Source, TimeLeft) { _original = this };

        internal bool Is(Modifier other) => this == other || _original == other;

        /// <summary>Lets time pass, and returns false once it is over.</summary>
        internal bool Age(float time) => (TimeLeft -= time) > 0f;

        public override string ToString() => Kind switch
        {
            ModifierKind.Flat => $"{Amount:+0.##;-0.##;0}",
            ModifierKind.Percent => $"{Amount * 100f:+0.##;-0.##;0}%",
            _ => $"x{Amount:0.##}",
        } + (Source == null ? "" : $" ({Source})");
    }
}
