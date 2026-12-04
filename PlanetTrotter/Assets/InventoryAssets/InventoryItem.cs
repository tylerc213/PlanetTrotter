using UnityEngine;

public enum InventoryItemType
{
    None, Resource1, Resource2, Ice, Resource3, 
    Nutrient1, Nutrient2, Omnidrill1, Omnidrill2, 
    OxygenTank1, OxygenTank2, HeatDrill1, HeatTank1, HeatTank2
}

[System.Serializable]
public class InventoryItem
{
    public InventoryItemType itemType;
    public int quantity;

    public InventoryItem(InventoryItemType type, int amount = 1)
    {
        itemType = type;
        quantity = amount;
    }
}