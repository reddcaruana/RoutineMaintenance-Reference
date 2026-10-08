namespace Game.Core.States
{
    // This interface gives every state the same three steps.
    // The machine can run them without knowing about menus or players.
    public interface IState
    {
        /// <summary>
        /// Called once when the state starts.
        /// </summary>
        void Enter();

        /// <summary>
        /// Called while this state is active.
        /// </summary>
        void Update(float deltaTime);

        /// <summary>
        /// Called once when leaving the state.
        /// </summary>
        void Exit();
    }
}
