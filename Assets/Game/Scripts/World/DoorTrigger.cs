using UnityEngine;

namespace Game.World
{
    // Unity calls these methods when a collider enters or leaves the trigger.
    // This saves us checking distances every frame.
    [RequireComponent(typeof(BoxCollider))]
    public class DoorTrigger : MonoBehaviour
    {
        [SerializeField] private Door door;

        private void OnTriggerEnter(Collider other)
        {
            door.Open();
        }

        private void OnTriggerExit(Collider other)
        {
            door.Close();
        }

        // Reset supplies starting values when adding this component in the Editor.
        private void Reset()
        {
            var collider = GetComponent<BoxCollider>();
            collider.size = Vector3.one * 2;
            collider.center = Vector3.up;
            collider.isTrigger = true;
        }
    }
}
