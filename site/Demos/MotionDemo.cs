using System.Runtime.InteropServices.JavaScript;
using Groundwork.Motion;

namespace Groundwork.Site;

/// <summary>A jelly ball on two springs, and a race between easings.</summary>
public static partial class MotionDemo
{
    private static Spring _x = new(0.5f), _y = new(0.5f);

    private static readonly (string Name, Tween Tween)[] Race = new (string, Func<float, float>)[]
    {
        ("Linear", Ease.Linear), ("InOutCubic", Ease.InOutCubic), ("OutBack", Ease.OutBack), ("OutElastic", Ease.OutElastic), ("OutBounce", Ease.OutBounce),
    }.Select(e => (e.Item1, new Tween(0f, 1f, 1.6f, e.Item2))).ToArray();

    /// <summary>Moves the ball towards a point. Returns where it is and how fast it goes.</summary>
    [JSExport]
    internal static double[] Step(double x, double y, double stiffness, double damping, double seconds)
    {
        _x.Update((float)x, (float)stiffness, (float)damping, (float)seconds);
        _y.Update((float)y, (float)stiffness, (float)damping, (float)seconds);
        return new double[] { _x.Value, _y.Value, _x.Velocity, _y.Velocity };
    }

    [JSExport] internal static string[] Names() => Race.Select(r => r.Name).ToArray();
    [JSExport] internal static void Restart() { foreach (var (_, tween) in Race) tween.Restart(); }
    [JSExport] internal static double[] Run(double seconds) => Race.Select(r => (double)r.Tween.Update((float)seconds)).ToArray();
}
