using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Flow.States
{
    // Pause extends MenuState.
    // The base class handles the screen and this subclass also
    // stops and restarts game time.
    public class PauseState : MenuState
    {
        public PauseState(GameObject screen) : base(screen) { }

        public override void Enter()
        {
            Time.timeScale = 0f;
            base.Enter();
        }

        public override void Update(float deltaTime)
        {
            // Update still runs at time scale zero, so Escape can resume the game.
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                GameManager.Instance.Resume();
            
            // In cases like this, we can also prepare a global PlayerInput and use
            // C# delegates (Actions) to subscribe to and unsubscribe from events
        }

        public override void Exit()
        {
            Time.timeScale = 1f;
            base.Exit();
        }
    }
}
