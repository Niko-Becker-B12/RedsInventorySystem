using System;
using InventorySystem.Interfaces;
using InventorySystem.Runtime;

namespace InventorySystem.Examples
{
    public class RuleBasedInventory : BaseInventory
    {
        protected readonly InventoryRuleEngine ruleEngine = new();

        public void AddRule(IInventoryRule rule) => ruleEngine.AddRule(rule);
        public void RemoveRule(IInventoryRule rule) => ruleEngine.RemoveRule(rule);

        public override bool AddItem(IItem item, int quantity = 1)
        {
            if (!ruleEngine.ValidateAdd(item, quantity, out var error))
            {
                UnityEngine.Debug.LogWarning($"Add failed: {error}");
                return false;
            }
            return base.AddItem(item, quantity);
        }

        public override bool RemoveItem(string itemId, int quantity = 1)
        {
            var item = slots.Find(s => s.Item.ID == itemId)?.Item;
            if (item == null) return false;

            if (!ruleEngine.ValidateRemove(item, quantity, out var error))
            {
                UnityEngine.Debug.LogWarning($"Remove failed: {error}");
                return false;
            }
            return base.RemoveItem(itemId, quantity);
        }
    }
}