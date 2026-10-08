using Game.Core;
using Game.Core.States;
using Game.Flow.States;
using Game.Characters;
using Game.Items;
using Game.Saving;
using Game.UI;
using UnityEngine;

namespace Game.Flow
{
    // This is the starting point for the game loop.
    // Menus request a change here and the state machine carries it out.
    [DefaultExecutionOrder(-100)]
    public class GameManager : Singleton<GameManager>
    {
        private readonly Inventory inventory = new();
        public IInventory Inventory => inventory;

        private readonly StateMachine machine = new();
        private MenuState title;
        private PlayingState playing;
        private PauseState paused;
        private MenuState cleared;

        private Player player;
        private GameObject currentFocus;
        private GameSession session;

        private void Start()
        {
            // These names match the three children under GameManager in S_Gameplay.
            var titleScreen = transform.Find("TitleScreen").gameObject;
            var pauseScreen = transform.Find("PauseScreen").gameObject;
            var clearScreen = transform.Find("GameClear").gameObject;
            var checklist = FindAnyObjectByType<InventoryUI>().gameObject;

            // Two screens share the same behaviour, so they can use the same class.
            title = new MenuState(titleScreen);
            paused = new PauseState(pauseScreen);
            cleared = new MenuState(clearScreen);
            playing = new PlayingState(player, checklist);
            session = new GameSession(player);

            player.DisableControls();
            checklist.SetActive(false);
            machine.ChangeState(title);
        }

        // Plain C# states get their frame updates through this MonoBehaviour.
        private void Update() => machine.Update(Time.deltaTime);

        public void SetPlayer(Player value) => player = value;

        public void NewGame()
        {
            session.NewGame();
            machine.ChangeState(playing);
        }

        public bool ContinueGame()
        {
            if (!SaveSystem.TryLoad(out var data))
                return false;

            session.Restore(data);
            machine.ChangeState(playing);
            return true;
        }

        public bool SaveGame() => SaveSystem.Save(session.Capture());

        public void Pause()
        {
            // Escape dismisses a terminal before it can pause the game.
            if (currentFocus)
                ClosePanel();
            else
                machine.ChangeState(paused);
        }

        public void Resume() => machine.ChangeState(playing);
        public void ReturnToTitle() => machine.ChangeState(title);

        public void ClearGame()
        {
            if (machine.CurrentState == playing)
                machine.ChangeState(cleared);
        }

        public void OpenPanel(GameObject panel)
        {
            if (machine.CurrentState != playing || currentFocus)
                return;

            currentFocus = panel;
            player.DisableControls();
            panel.SetActive(true);
        }

        public void ClosePanel()
        {
            if (currentFocus)
                currentFocus.SetActive(false);

            currentFocus = null;
            if (machine.CurrentState == playing)
                player.EnableControls();
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}
