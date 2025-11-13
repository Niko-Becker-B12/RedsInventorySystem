namespace InventorySystem.Interfaces
{
    public interface IItem
    {
        string ID { get; }
        string Name { get; }
        int MaxStack { get; }
        float Weight { get; }
        bool IsStackable => MaxStack > 1;
    }
}