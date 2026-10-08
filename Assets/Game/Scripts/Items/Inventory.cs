using System;
using System.Collections.Generic;

namespace Game.Items
{
    // IInventory lists the operations other scripts can use.
    // The class below decides how to store the items.
    public interface IInventory
    {
        event Action Changed;
        IReadOnlyList<ItemType> Items { get; }

        bool TryAdd(ItemType item);
        bool Contains(ItemType item);
        bool TryRemove(ItemType item);
        void Clear();
    }

    // The private list keeps the duplicate check and the change notification in one place.
    public class Inventory : IInventory, IDisposable
    {
        public event Action Changed;

        // readonly keeps the same list instance. Its contents can still change.
        private readonly List<ItemType> items = new();

        public IReadOnlyList<ItemType> Items => items;

        public bool TryAdd(ItemType item)
        {
            if (items.Contains(item))
                return false;

            items.Add(item);

            // Notify any subscribers once the quantity has changed
            Changed?.Invoke();
            return true;
        }

        public bool Contains(ItemType item)
            => items.Contains(item);

        // List.Remove returns false if the item was absent. In that case the UI needs no update.
        public bool TryRemove(ItemType item)
        {
            if (!items.Remove(item))
                return false;

            Changed?.Invoke();
            return true;
        }

        public void Clear()
        {
            if (items.Count == 0)
                return;

            items.Clear();
            Changed?.Invoke();
        }

        public void Dispose()
        {
            Changed = null;

            items.Clear();
        }
    }
}
