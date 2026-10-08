using System;
using System.Linq;
using Game.Core;
using Game.Items;
using UnityEngine;

namespace Game.Objectives
{
    // Choosing a checklist and applying it are separate steps.
    // Continue can apply a saved list without rolling again.
    [DefaultExecutionOrder(-100)]
    public class ObjectiveManager : Singleton<ObjectiveManager>
    {
        public event Action Initialized;

        [SerializeField] private int itemCount = 3;

        public ItemType[] Objectives { get; private set; }

        public ItemType[] ChooseObjectives()
        {
            var numItems = Mathf.Clamp(itemCount, 1, ItemManager.Instance.Count);
            var availableItems = (ItemType[])Enum.GetValues(typeof(ItemType));

            // LINQ sorts by a random key, takes the requested count and stores
            // the result in an array.
            return availableItems
                .OrderBy(_ => UnityEngine.Random.value)
                .Take(numItems)
                .ToArray();
        }

        public void SetObjectives(ItemType[] objectives)
        {
            Objectives = objectives;
            
            // Notify listeners only after the new list is available.
            // The ?. also allows no listeners.
            Initialized?.Invoke();
        }

        protected override void OnBeforeDestroy()
        {
            Initialized = null;
        }
    }
}
