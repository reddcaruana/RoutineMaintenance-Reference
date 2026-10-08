using Game.Core;
using Game.Flow;
using UnityEngine.UIElements;

namespace Game.UI
{
    // Many panels share one Close button.
    // Adding this component alongside a keypad or repair script gives both the same way out.
    public class CloseableUI : BaseUI
    {
        protected override void UpdateUI(VisualElement rootElement)
        {
            // The name must match the button in the UXML layout.
            var close = rootElement.Q<Button>("Close");
            close.clicked += () => GameManager.Instance.ClosePanel();
        }
    }
}
