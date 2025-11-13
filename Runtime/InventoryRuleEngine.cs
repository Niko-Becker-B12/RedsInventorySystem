using System.Collections.Generic;
using System.Linq;
using InventorySystem.Interfaces;

namespace InventorySystem.Runtime
{
    public class InventoryRuleEngine
    {
        private readonly List<IInventoryRule> _rules = new();

        public void AddRule(IInventoryRule rule) => _rules.Add(rule);
        public void RemoveRule(IInventoryRule rule) => _rules.Remove(rule);
        public void ClearRules() => _rules.Clear();

        public bool ValidateAdd(IItem item, int quantity, out string error)
        {
            foreach (var rule in _rules)
            {
                if (!rule.CanAdd(item, quantity))
                {
                    error = $"[{rule.RuleName}] {rule.LastError}";
                    return false;
                }
            }
            error = null;
            return true;
        }

        public bool ValidateRemove(IItem item, int quantity, out string error)
        {
            foreach (var rule in _rules)
            {
                if (!rule.CanRemove(item, quantity))
                {
                    error = $"[{rule.RuleName}] {rule.LastError}";
                    return false;
                }
            }
            error = null;
            return true;
        }
    }
}