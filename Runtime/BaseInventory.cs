using System;
using System.Collections.Generic;
using System.Linq;
using InventorySystem.Interfaces;

namespace InventorySystem.Runtime
{
    [System.Serializable]
    public abstract class BaseInventory : IInventory
    {
        protected readonly List<InventorySlot> slots = new();

        public event Action<IItem, int> OnItemAdded;
        public event Action<IItem, int> OnItemRemoved;

        public virtual bool AddItem(IItem item, int quantity = 1)
        {
            if (item == null || quantity <= 0) return false;

            var existing = slots.FirstOrDefault(s => s.Item.ID == item.ID);
            if (existing != null && item.IsStackable)
            {
                int newQuantity = existing.Quantity + quantity;
                existing.Add(quantity);
                OnItemAdded?.Invoke(item, quantity);
                return true;
            }
            else
            {
                slots.Add(new InventorySlot(item, quantity));
                OnItemAdded?.Invoke(item, quantity);
                return true;
            }
        }

        public virtual bool RemoveItem(string itemId, int quantity = 1)
        {
            var slot = slots.FirstOrDefault(s => s.Item.ID == itemId);
            if (slot == null) return false;

            slot.Remove(quantity);
            if (slot.Quantity <= 0) slots.Remove(slot);
            OnItemRemoved?.Invoke(slot.Item, quantity);
            return true;
        }

        public bool Contains(string itemId) => slots.Any(s => s.Item.ID == itemId);
        public int GetItemCount(string itemId) => slots.Where(s => s.Item.ID == itemId).Sum(s => s.Quantity);
        public IReadOnlyList<IInventorySlot> GetAllSlots() => slots.AsReadOnly();
        public void Clear() => slots.Clear();
    }
}