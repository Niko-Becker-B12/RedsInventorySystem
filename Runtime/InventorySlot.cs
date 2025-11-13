using InventorySystem.Interfaces;

namespace InventorySystem.Runtime
{
    [System.Serializable]
    public class InventorySlot : IInventorySlot
    {
        public IItem Item { get; private set; }
        public int Quantity { get; private set; }
        public bool IsEmpty => Item == null || Quantity <= 0;

        public InventorySlot(IItem item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }

        public void Add(int amount) => Quantity += amount;
        public void Remove(int amount) => Quantity -= amount;
    }
}