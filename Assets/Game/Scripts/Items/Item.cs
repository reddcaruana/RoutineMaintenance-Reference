using Game.Core.Interaction;
using Game.Flow;
using UnityEngine;

namespace Game.Items
{
    // A pickup links an object in the room to an ItemType.
    // Several prefabs can share this behaviour.
    public class Item : MonoBehaviour, IInteractable
    {
        [Header("References")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Item Type")]
        [SerializeField] private ItemType type;

        public ItemType Type => type;

        private void Start()
        {
            if (!ItemManager.Instance.TryGetItem(type, out var itemInfo))
            {
                Destroy(gameObject);
                return;
            }

            spriteRenderer.sprite = itemInfo.colored;
        }

        public void Interact()
        {
            // Only hide a successful pickup. Keeping the object lets a new run show it again.
            if (GameManager.Instance.Inventory.TryAdd(type))
                gameObject.SetActive(false);
        }

        // Use the component menu to preview the chosen sprite in the Editor.
        [ContextMenu("Update Graphic")]
        private void UpdateGraphic()
        {
            if (!spriteRenderer)
                return;

            var itemManager = FindAnyObjectByType<ItemManager>();
            if (!itemManager)
                return;

            if (!itemManager.TryGetItem(type, out var itemInfo))
            {
                spriteRenderer.sprite = itemManager.NullSprite;
                return;
            }

            spriteRenderer.sprite = itemInfo.colored;
        }
    }
}
