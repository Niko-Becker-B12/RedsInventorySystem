using System.Linq;
using InventorySystem.Interfaces;

namespace InventorySystem.Runtime.Rules
{
    public class WeightLimitRule : IInventoryRule
    {
        private readonly float maxWeight;
        private readonly BaseInventory inventory;
        public string RuleName => "Weight Limit Rule";
        public string LastError { get; private set; }

        public WeightLimitRule(BaseInventory inv, float maxWeight)
        {
            inventory = inv;
            this.maxWeight = maxWeight;
        }

        public bool CanAdd(IItem item, int quantity)
        {
            float currentWeight = inventory.GetAllSlots().Sum(s => s.Item.Weight * s.Quantity);
            float addedWeight = item.Weight * quantity;

            if (currentWeight + addedWeight > maxWeight)
            {
                LastError = $"Exceeds max weight ({maxWeight})";
                return false;
            }
            LastError = null;
            return true;
        }

        public bool CanRemove(IItem item, int quantity)
        {
            LastError = null;
            return true;
        }
    }
}