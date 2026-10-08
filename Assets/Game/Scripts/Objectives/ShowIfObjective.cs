using System.Linq;
using Game.Flow;
using Game.Items;
using UnityEngine;

namespace Game.Objectives
{
    // An objective can enable a pickup or a puzzle.
    // For example, the access card objective enables the security switch.
    public class ShowIfObjective : MonoBehaviour
    {
        [SerializeField] private ItemType type;

        private void Awake()
        {
            ObjectiveManager.Instance.Initialized += OnObjectivesInitialized;
        }

        private void OnObjectivesInitialized()
        {
            // A loaded item is already in the inventory. Hide its pickup but keep other puzzle
            // objects available.
            gameObject.SetActive(ObjectiveManager.Instance.Objectives.Contains(type)
                && (!TryGetComponent<Item>(out _) || !GameManager.Instance.Inventory.Contains(type)));
        }

        private void OnDestroy()
        {
            if (ObjectiveManager.Instance)
                ObjectiveManager.Instance.Initialized -= OnObjectivesInitialized;
        }

        private void Reset()
        {
            if (TryGetComponent<Item>(out var item))
                type = item.Type;
        }
    }
}
