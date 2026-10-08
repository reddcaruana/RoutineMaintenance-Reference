using Game.Core.Interaction;
using Game.Flow;
using Game.Items;
using UnityEngine;

namespace Game.World
{
    // A guard clause ends the interaction early if the required item is missing.
    // The target stays locked.
    public class Switch : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemType required;
        [SerializeField] private GameObject target;

        public bool Unlocked => target.activeSelf;
        public void Unlock() => target.SetActive(true);

        public void Interact()
        {
            if (!GameManager.Instance.Inventory.Contains(required))
                return;

            Unlock();
        }
    }
}
