using Game.Core;
using Game.Flow;
using UnityEngine.UIElements;

namespace Game.UI.Menus
{
    // The two buttons reuse actions from GameManager.
    // A replay starts a fresh run while returning to the title waits for a choice.
    public class ClearUI : BaseUI
    {
        protected override void UpdateUI(VisualElement rootElement)
        {
            var playAgain = rootElement.Q<Button>("PlayAgain");
            playAgain.clicked += GameManager.Instance.NewGame;
            
            var returnToTitle = rootElement.Q<Button>("ReturnToTitle");
            returnToTitle.clicked += GameManager.Instance.ReturnToTitle;
        }
    }
}
