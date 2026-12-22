namespace Groundwork.StateMachine
{
    /// <summary>
    /// What happens in one state, for states that deserve a class of their own. A whole state machine is one too, so machines can be
    /// put inside each other.
    /// </summary>
    public interface IState<in TContext>
    {
        void Enter(TContext context);
        void Update(TContext context, float deltaTime);
        void Exit(TContext context);
    }
}
