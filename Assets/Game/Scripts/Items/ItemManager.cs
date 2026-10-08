using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Items
{
    // A dictionary looks up both checklist sprites by item type.
    // Adding an item does not require another branch in the UI.
    public class ItemManager : Singleton<ItemManager>
    {
        // A struct groups two related values. Copying ItemInfo copies the two sprite references.
        [Serializable]
        public struct ItemInfo
        {
            public Sprite white;
            public Sprite colored;
        }

        [SerializeField] private Sprite nullSprite;

        [SerializeField] private Dictionary<ItemType, ItemInfo> items;

        public int Count => items.Count;

        public Sprite NullSprite => nullSprite;

        // The return value tells us whether the key exists.
        // The out parameter carries the matching pair.
        public bool TryGetItem(ItemType itemType, out ItemInfo itemInfo)
            => items.TryGetValue(itemType, out itemInfo);

        // In the Editor, Reset prepares one slot per enum value for assigning sprites.
        private void Reset()
        {
            if (items.Count != 0)
                return;

            items = new Dictionary<ItemType, ItemInfo>();

            var itemTypes = (ItemType[])Enum.GetValues(typeof(ItemType));

            foreach (var itemType in itemTypes)
                items[itemType] = new ItemInfo();
        }
    }
}
