using Game.Flow;
using Game.Items;
using Game.Objectives;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI
{
    // The checklist listens for changes.
    // It redraws when items change instead of checking the inventory every frame.
    [RequireComponent(typeof(PanelRenderer))]
    public class InventoryUI : MonoBehaviour
    {
        private VisualElement contentsElement;
        private int currentVersion = -1;

        private void Awake()
        {
            var panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReady);

            ObjectiveManager.Instance.Initialized += OnObjectiveInitialized;
        }

        private void OnEnable()
        {
            GameManager.Instance.Inventory.Changed += Refresh;

            // The player may have collected items while the UI was disabled
            Refresh();
        }

        private void OnDisable()
        {
            if (!GameManager.Instance)
                return;

            // Unsubscribe from the same inventory we used in OnEnable
            GameManager.Instance.Inventory.Changed -= Refresh;
        }

        // The initial list may arrive after Awake.
        // Later runs refresh when the checklist is enabled again.
        private void OnObjectiveInitialized()
        {
            Refresh();
            ObjectiveManager.Instance.Initialized -= OnObjectiveInitialized;
        }

        private void OnUIReady(PanelRenderer panel, VisualElement root, int version)
        {
            if (currentVersion == version)
                return;

            // Reloading the panel replaces its visual elements
            currentVersion = version;
            contentsElement = root.Q<VisualElement>("InventoryContents");
            Refresh();
        }

        private void Refresh()
        {
            // The panel and the inventory can become available in either order
            if (contentsElement == null || ObjectiveManager.Instance.Objectives == null)
                return;

            contentsElement.Clear();

            foreach (var itemType in ObjectiveManager.Instance.Objectives)
            {
                var image = new Image();
                image.AddToClassList("inventory__image");

                if (!ItemManager.Instance.TryGetItem(itemType, out var itemInfo))
                {
                    image.sprite = ItemManager.Instance.NullSprite;
                    continue;
                }

                // The conditional operator picks the colored sprite for a collected item
                // and the white one otherwise.
                image.sprite = GameManager.Instance.Inventory.Contains(itemType)
                    ? itemInfo.colored
                    : itemInfo.white;

                contentsElement.Add(image);
            }
        }
    }
}
