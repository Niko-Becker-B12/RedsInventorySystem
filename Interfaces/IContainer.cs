namespace InventorySystem.Interfaces
{
    public interface IContainer
    {
        string ContainerID { get; }
        IInventory InternalInventory { get; }
        bool IsLocked { get; }
        void Open();
        void Close();
    }
}