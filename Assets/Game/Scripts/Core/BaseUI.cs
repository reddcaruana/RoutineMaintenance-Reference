using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Core
{
    // This abstract class waits for a panel to be ready.
    // Each subclass implements UpdateUI to connect its own controls.
    [RequireComponent(typeof(PanelRenderer))]
    public abstract class BaseUI : MonoBehaviour
    {
        private int currentVersion = -1;

        private void Awake()
        {
            var panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReady);
        }

        private void OnUIReady(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            // Registering twice on the same visual tree would make
            // one click run the handler twice.
            if (currentVersion == version)
                return;

            currentVersion = version;
            UpdateUI(rootElement);
        }

        protected abstract void UpdateUI(VisualElement rootElement);
    }
}
