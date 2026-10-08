using Game.Core.Interaction;
using Game.Flow;
using UnityEngine;

namespace Game.World
{
    // The Inspector reference chooses which panel to open.
    // One interaction script can serve several computers.
    public class PanelViewer : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject panel;

        private void Start()
        {
            panel.gameObject.SetActive(false);
        }

        public void Interact()
        {
            GameManager.Instance.OpenPanel(panel);
        }
    }
}
