using System;
using System.Collections.Generic;

namespace InventorySystem.Interfaces
{
    public interface IInventory
    {
        event Action<IItem, int> OnItemAdded;
        event Action<IItem, int> OnItemRemoved;

        bool AddItem(IItem item, int quantity = 1);
        bool RemoveItem(string itemId, int quantity = 1);
        bool Contains(string itemId);
        int GetItemCount(string itemId);
        IReadOnlyList<IInventorySlot> GetAllSlots();
        void Clear();
    }
}