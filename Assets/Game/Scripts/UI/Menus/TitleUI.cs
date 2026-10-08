using Game.Core;
using Game.Flow;
using Game.Saving;
using UnityEngine.UIElements;

namespace Game.UI.Menus
{
    // The title screen connects buttons to game actions.
    // Continue is available only when a save file exists.
    public class TitleUI : BaseUI
    {
        private Button continueButton;
        private Label details;

        protected override void UpdateUI(VisualElement rootElement)
        {
            details = rootElement.Q<Label>("Details");

            continueButton = rootElement.Q<Button>("ContinueGame");
            continueButton.SetEnabled(SaveSystem.HasSave);
            continueButton.clicked += Continue;

            var startGame = rootElement.Q<Button>("StartGame");
            startGame.clicked += GameManager.Instance.NewGame;

            var quitGame = rootElement.Q<Button>("QuitGame");
            quitGame.clicked += Quit;
        }

        // A save may have been created since the previous visit to the title screen.
        private void OnEnable()
        {
            continueButton?.SetEnabled(SaveSystem.HasSave);
        }

        private void Continue()
        {
            if (!GameManager.Instance.ContinueGame())
                details.text = "Could not load save. Start a new game.";
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
