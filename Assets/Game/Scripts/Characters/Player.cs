using Game.Core.Interaction;
using Game.Flow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Characters
{
    // PlayerInput sends actions here
    // Keeping the controls check in one place lets menus
    // block both movement and interaction.
    
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerInteraction))]
    public class Player : MonoBehaviour
    {
        private PlayerMovement movement;
        private PlayerInteraction interaction;

        private bool controlsEnabled;

        // Cache the components once, as we'll be using them with each input
        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            interaction = GetComponent<PlayerInteraction>();
            
            GameManager.Instance.SetPlayer(this);
        }

        public void Teleport(Vector3 position)
        {
            var controller = GetComponent<CharacterController>();
            
            // Temporarily release the controller so a loaded position can be applied directly.
            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
        }

        public void DisableControls()
        {
            controlsEnabled = false;
            
            // Clear any movement input
            movement.Move(Vector2.zero);
        }

        public void EnableControls()
        {
            controlsEnabled = true;
        }

        // With Send Messages, PlayerInput adds "On" to the name of the action
        // e.g. Move calls OnMove and Interact calls OnInteract
        private void OnMove(InputValue inputValue)
        {
            if (!controlsEnabled)
                return;

            var input = inputValue.Get<Vector2>();
            movement.Move(input);
        }

        private void OnInteract()
        {
            if (!controlsEnabled)
                return;

            interaction.Interact();
        }
    }
}
