using Game.Core;
using Game.World;
using UnityEngine.UIElements;

namespace Game.UI.Terminals
{
    // The same panel can open in different runs.
    // Reading the current code each time keeps it in sync after a load.
    public class PasscodeUI : BaseUI
    {
        private Label passcode;

        protected override void UpdateUI(VisualElement rootElement)
        {
            passcode = rootElement.Q<Label>("Passcode");
            Refresh();
        }

        private void OnEnable() => Refresh();

        private void Refresh()
        {
            if (passcode != null)
                passcode.text = PasscodeManager.Instance.Value;
        }
    }
}
