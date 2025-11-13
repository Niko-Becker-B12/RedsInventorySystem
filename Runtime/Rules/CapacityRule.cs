using InventorySystem.Interfaces;

namespace InventorySystem.Runtime.Rules
{

    public class CapacityRule : IInventoryRule
    {
        private readonly int maxSlots;
        public string RuleName => "Max Slot Rule";
        public string LastError { get; private set; }

        public CapacityRule(int maxSlots) => this.maxSlots = maxSlots;

        public bool CanAdd(IItem item, int quantity)
        {
            // The rule must be evaluated externally via inventory slot count
            LastError = "Inventory full";
            return true; // placeholder; we’ll bind in RuleBasedInventory
        }

        public bool CanRemove(IItem item, int quantity)
        {
            LastError = null;
            return true;
        }
    }
}