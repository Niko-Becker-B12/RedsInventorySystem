using System;
using System.Collections.Generic;
using InventorySystem.Interfaces;

namespace InventorySystem.Runtime.Rules
{
    public class CategoryRestrictionRule : IInventoryRule
    {
        private readonly Func<IItem, string> categorySelector;
        private readonly HashSet<string> allowedCategories;
        public string RuleName => "Category Restriction Rule";
        public string LastError { get; private set; }

        public CategoryRestrictionRule(Func<IItem, string> categorySelector, params string[] allowed)
        {
            this.categorySelector = categorySelector;
            allowedCategories = new HashSet<string>(allowed);
        }

        public bool CanAdd(IItem item, int quantity)
        {
            string category = categorySelector(item);
            if (!allowedCategories.Contains(category))
            {
                LastError = $"Item type '{category}' not allowed here";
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