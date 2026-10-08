namespace Game.Core.States
{
    // Only one state is current.
    // Changing it gives the old state a chance to clean up
    // before the next one starts.
    public class StateMachine
    {
        public IState CurrentState { get; private set; }

        /// <summary>
        /// Pass in null to exit the current state without starting another.
        /// </summary>
        public void ChangeState(IState state)
        {
            // Avoid restarting the same instance
            if (CurrentState == state)
                return;

            // A null current state means there is nothing to exit.
            CurrentState?.Exit();
            CurrentState = state;
            CurrentState?.Enter();
        }

        // The owner supplies elapsed time, so this class also works outside Unity.
        public void Update(float deltaTime) => CurrentState?.Update(deltaTime);
    }
}
