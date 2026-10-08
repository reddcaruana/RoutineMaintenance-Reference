using System.Linq;
using Game.Items;
using UnityEngine;

namespace Game.Objectives
{
    // This is the opposite condition to ShowIfObjective.
    // A working computer can replace the broken one on other runs.
    public class ShowIfNotObjective : MonoBehaviour
    {
        [SerializeField] private ItemType type;

        // Subscribe once so this object can receive the next checklist even while inactive.
        private void Awake()
        {
            ObjectiveManager.Instance.Initialized += OnObjectivesInitialized;
        }

        private void OnObjectivesInitialized()
        {
            gameObject.SetActive(!ObjectiveManager.Instance.Objectives.Contains(type));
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
