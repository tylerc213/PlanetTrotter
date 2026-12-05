using UnityEngine;

// Identifies every item type that can be in the inventory
public enum InventoryItemType
{
    None, Resource1, Resource2, Ice, Resource3,
    Nutrient1, Nutrient2, Omnidrill1, Omnidrill2,
    OxygenTank1, OxygenTank2, HeatDrill1, HeatTank1, HeatTank2
}

// Represents an individual inventory item or stack
// Works as a shared data representation to be used by other classes
[System.Serializable]
public class InventoryItem
{
    public InventoryItemType itemType;
    public int quantity;

    // Defaults to stack of 1 if no quantity is given
    public InventoryItem(InventoryItemType type, int amount = 1)
    {
        itemType = type;
        quantity = amount;
    }
}