using Game.Core;
using Game.Flow;
using UnityEngine.UIElements;

namespace Game.UI.Menus
{
    // A button click calls one method.
    // The save result determines which message the player sees while time is stopped.
    public class PauseUI : BaseUI
    {
        private Label status;

        protected override void UpdateUI(VisualElement rootElement)
        {
            status = rootElement.Q<Label>("SaveStatus");

            var resumeGame = rootElement.Q<Button>("ResumeGame");
            resumeGame.clicked += GameManager.Instance.Resume;

            var saveGame = rootElement.Q<Button>("SaveGame");
            saveGame.clicked += Save;

            var returnToTitle = rootElement.Q<Button>("ReturnToTitle");
            returnToTitle.clicked += GameManager.Instance.ReturnToTitle;
        }

        private void OnEnable()
        {
            if (status != null)
                status.text = "> AWAITING INPUT _";
        }

        private void Save()
        {
            status.text = GameManager.Instance.SaveGame() ? "> PROGRESS SAVED" : "> SAVE FAILED";
        }
    }
}
