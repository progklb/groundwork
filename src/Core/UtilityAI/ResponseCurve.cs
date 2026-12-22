using System;

namespace Groundwork.UtilityAI
{
    public enum CurveType { Linear, Power, Logistic, Logit, Step }

    /// <summary>
    /// Turns an input from 0 to 1, such as how hungry an agent is, into a usefulness from 0 to 1.
    /// Everything outside that range is clamped, both going in and coming out.
    /// </summary>
    public readonly struct ResponseCurve
    {
        public readonly CurveType Type;
        /// <summary>How steep it is. A negative slope falls.</summary>
        public readonly float Slope;
        /// <summary>How sharply a power curve bends.</summary>
        public readonly float Exponent;
        public readonly float XShift;
        public readonly float YShift;

        public ResponseCurve(CurveType type, float slope = 1f, float exponent = 1f, float xShift = 0f, float yShift = 0f)
        {
            Type = type; Slope = slope; Exponent = exponent; XShift = xShift; YShift = yShift;
        }

        /// <summary>As useful as the input is high.</summary>
        public static ResponseCurve Linear => new ResponseCurve(CurveType.Linear);
        public static ResponseCurve InverseLinear => new ResponseCurve(CurveType.Linear, -1f, 1f, 0f, 1f);
        /// <summary>Barely matters at first, then rises fast.</summary>
        public static ResponseCurve Quadratic => new ResponseCurve(CurveType.Power, 1f, 2f);
        public static ResponseCurve InverseQuadratic => new ResponseCurve(CurveType.Power, -1f, 2f, 0f, 1f);
        /// <summary>A soft switch around 0.5.</summary>
        public static ResponseCurve Sigmoid => new ResponseCurve(CurveType.Logistic, 10f, 1f, 0.5f);
        /// <summary>Nothing below the given input, and everything from there on.</summary>
        public static ResponseCurve Threshold(float at) => new ResponseCurve(CurveType.Step, 1f, 1f, at);
        public static ResponseCurve Constant(float value) => new ResponseCurve(CurveType.Linear, 0f, 1f, 0f, value);

        public float Evaluate(float x)
        {
            x = Clamp(x, 0f, 1f);
            return Clamp(Type switch
            {
                CurveType.Linear => Slope * (x - XShift) + YShift,
                CurveType.Power => Slope * MathF.Pow(MathF.Abs(x - XShift), Exponent) + YShift,
                CurveType.Logistic => 1f / (1f + MathF.Exp(-Slope * (x - XShift))) + YShift,
                CurveType.Logit => Logit(Clamp(x - XShift, 0.001f, 0.999f)),
                CurveType.Step => x >= XShift ? Slope + YShift : YShift,
                _ => x,
            }, 0f, 1f);
        }

        private float Logit(float p) => (MathF.Log(p / (1f - p)) / Slope + 1f) * 0.5f + YShift;

        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
    }
}
