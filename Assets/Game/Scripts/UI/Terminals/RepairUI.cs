using System.Linq;
using Game.Core;
using Game.Flow;
using Game.Items;
using Game.Objectives;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI.Terminals
{
    // Two Inspector references describe the broken and working versions.
    // Swapping them lets the room show progress.
    public class RepairUI : BaseUI
    {
        [SerializeField] private ItemType required;
        [SerializeField] private GameObject deactivate;
        [SerializeField] private GameObject activate;

        public bool Repaired => activate.activeSelf && ObjectiveManager.Instance.Objectives.Contains(required);

        protected override void UpdateUI(VisualElement rootElement)
        {
            var repair = rootElement.Q<Button>("Repair");
            repair.clicked += TryRepair;
        }

        private void TryRepair()
        {
            if (!GameManager.Instance.Inventory.Contains(required))
                return;

            GameManager.Instance.ClosePanel();
            Repair();
        }

        // Loading can restore the working computer without simulating a button click.
        public void Repair()
        {
            deactivate.SetActive(false);
            activate.SetActive(true);
        }
    }
}
