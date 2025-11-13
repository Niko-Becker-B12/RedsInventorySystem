namespace InventorySystem.Interfaces
{
    /// <summary>
    /// Defines a validation rule for adding/removing items.
    /// </summary>
    public interface IInventoryRule
    {
        bool CanAdd(IItem item, int quantity);
        bool CanRemove(IItem item, int quantity);
        string RuleName { get; }
        string LastError { get; }
    }
    
}