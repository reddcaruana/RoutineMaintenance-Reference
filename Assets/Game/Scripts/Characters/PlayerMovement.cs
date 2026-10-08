using UnityEngine;

namespace Game.Characters
{
    // A Vector2 describes a direction on the floor.
    // Speed and frame time turn that direction into a distance.
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Tooltip("The movement speed.")]
        private float speed = 5f;

        [SerializeField, Tooltip("Gravity value.")]
        private float gravity = -20f;

        private CharacterController controller;

        // Keep the last input as Update may run several times before it changes
        private Vector2 direction;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            var movement = new Vector3(direction.x, 0f, direction.y) * speed;

            if (movement.sqrMagnitude > 0f)
            {
                var forward = Quaternion.LookRotation(movement.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, forward, 720f * Time.deltaTime);
            }

            // CharacterController.Move doesn't apply gravity for us
            // A small downward velocity keeps the player in contact with the floor
            if (controller.isGrounded)
                verticalVelocity = -2f;
            else
                verticalVelocity += gravity * Time.deltaTime;

            movement.y = verticalVelocity;
            
            // Convert the velocity to the distance traveled this frame
            controller.Move(movement * Time.deltaTime);
        }

        public void Move(Vector2 input)
        {
            // Clamp the length so diagonal movement is no faster than moving straight ahead.
            direction = Vector2.ClampMagnitude(input, 1f);
        }
    }
}
