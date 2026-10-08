using Game.Core.States;
using Game.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Flow.States
{
    // The constructor receives the player and checklist.
    // Keeping their on and off switches together prevents input leaking into menus.
    public class PlayingState : IState
    {
        private readonly Player player;
        private readonly GameObject checklist;

        public PlayingState(Player player, GameObject checklist)
        {
            this.player = player;
            this.checklist = checklist;
        }

        public void Enter()
        {
            checklist.SetActive(true);
            player.EnableControls();
        }

        public void Update(float deltaTime)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                GameManager.Instance.Pause();
        }

        public void Exit()
        {
            player.DisableControls();
            checklist.SetActive(false);
        }
    }
}
