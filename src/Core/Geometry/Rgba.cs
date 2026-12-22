using System;

namespace Groundwork.Geometry
{
    /// <summary>A colour as a colour picker shows it (sRGB), with each part from 0 to 1.</summary>
    public readonly struct Rgba : IEquatable<Rgba>
    {
        public static readonly Rgba White = new Rgba(1f, 1f, 1f);

        public readonly float R, G, B, A;

        public Rgba(float r, float g, float b, float a = 1f) { R = r; G = g; B = b; A = a; }

        public bool Equals(Rgba other) => R == other.R && G == other.G && B == other.B && A == other.A;
        public override bool Equals(object? obj) => obj is Rgba other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(R, G, B, A);
        public override string ToString() => $"({R}, {G}, {B}, {A})";
        public static bool operator ==(Rgba a, Rgba b) => a.Equals(b);
        public static bool operator !=(Rgba a, Rgba b) => !a.Equals(b);
    }
}
