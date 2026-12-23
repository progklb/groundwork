using System.Runtime.InteropServices.JavaScript;
using Groundwork.StateMachine;

namespace Groundwork.Site;

/// <summary>A guard who walks up and down until something moves in front of the lantern.</summary>
public static partial class StateMachineDemo
{
    private enum Mode { Patrol, Chase, Search }

    private sealed class Guard
    {
        public float X = 0.7f, Facing = -1f, Mole = 0.1f;
        private const float Sight = 0.32f;

        public bool SeesMole => (Mole - X) * Facing is > -0.03f and < Sight;

        public void Walk(float speed, float deltaTime) => X = Math.Clamp(X + Facing * speed * deltaTime, 0.04f, 0.96f);
        public void TurnAtTheEnd() { if (X <= 0.05f) Facing = 1f; else if (X >= 0.95f) Facing = -1f; }
    }

    private static readonly Guard Bruno = new();
    private static readonly StateMachine<Mode, Guard> Brain = Think();

    private static StateMachine<Mode, Guard> Think()
    {
        var brain = new StateMachine<Mode, Guard>(Mode.Patrol);
        brain.In(Mode.Patrol)
            .OnUpdate((g, dt) => { g.TurnAtTheEnd(); g.Walk(0.13f, dt); })
            .GoTo(Mode.Chase, g => g.SeesMole);
        brain.In(Mode.Chase)
            .OnUpdate((g, dt) => { if (Math.Abs(g.Mole - g.X) > 0.05f) g.Walk(0.3f, dt); })
            .GoTo(Mode.Search, g => !g.SeesMole);
        brain.In(Mode.Search)
            .OnUpdate((g, dt) => g.Facing = MathF.Sin(brain!.TimeInState * 4f) >= 0f ? 1f : -1f)
            .GoTo(Mode.Chase, g => g.SeesMole)
            .GoToAfter(Mode.Patrol, 3f);
        return brain;
    }

    /// <summary>Moves the guard on. Returns where they are, which way they look, their state and how long they have been in it.</summary>
    [JSExport]
    internal static double[] Update(double mole, double seconds)
    {
        Bruno.Mole = (float)mole;
        Brain.Update(Bruno, (float)seconds);
        return new double[] { Bruno.X, Bruno.Facing, (int)Brain.Current, Brain.TimeInState };
    }

    [JSExport] internal static string[] Names() => Enum.GetNames<Mode>();
}
