namespace InventorySystem.Interfaces
{
    public interface IInventorySlot
    {
        IItem Item { get; }
        int Quantity { get; }
        bool IsEmpty { get; }
    }
}