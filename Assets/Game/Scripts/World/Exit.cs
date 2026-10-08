using Game.Flow;
using Game.Characters;
using Game.Objectives;
using Game.UI.Terminals;
using UnityEngine;

namespace Game.World
{
    // The exit remembers a successful keypad entry.
    // The player still needs every item and must cross the doorway.
    public class Exit : MonoBehaviour
    {
        [SerializeField] private Door door;
        [SerializeField] private KeypadUI keypad;

        public bool Unlocked { get; private set; }

        private void OnEnable() => keypad.Success += OnSuccess;
        
        private void OnDisable()
        {
            if (keypad)
                keypad.Success -= OnSuccess;
        }

        private void OnSuccess() => SetUnlocked(true);

        public void SetUnlocked(bool unlocked)
        {
            Unlocked = unlocked;
            keypad.SetUnlocked(unlocked);
            
            if (unlocked && AreObjectivesComplete())
                door.Open();
        }

        // The last requirement might be met while the player is already standing in the trigger.
        private void OnTriggerStay(Collider other)
        {
            if (!other.TryGetComponent<Player>(out var player))
                return;

            if (!Unlocked || !AreObjectivesComplete())
                return;

            door.Open();

            // The trigger straddles the north door. Only finish on the outside.
            if (transform.InverseTransformPoint(player.transform.position).z > 0f)
                GameManager.Instance.ClearGame();
        }

        private static bool AreObjectivesComplete()
        {
            // One missing item is enough to return false. Reaching the end means all were found.
            foreach (var item in ObjectiveManager.Instance.Objectives)
                if (!GameManager.Instance.Inventory.Contains(item))
                    return false;

            return true;
        }
    }
}
