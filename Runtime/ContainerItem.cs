using System;
using InventorySystem.Interfaces;

namespace InventorySystem.Runtime
{
    [Serializable]
    public class ContainerItem : IItem, IContainer
    {
        public string ID { get; private set; }
        public string Name { get; private set; }
        public int MaxStack => 1; // containers can’t stack
        public float Weight { get; private set; }
        public bool IsLocked { get; private set; }
        public string ContainerID { get; private set; }
        public IInventory InternalInventory { get; private set; }

        public ContainerItem(string id, string name, float weight, IInventory internalInventory)
        {
            ID = id;
            Name = name;
            Weight = weight;
            InternalInventory = internalInventory;
            ContainerID = Guid.NewGuid().ToString();
        }

        public void Open() => IsLocked = false;
        public void Close() => IsLocked = true;
    }
}