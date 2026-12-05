using UnityEngine;

public enum CraftingDestination
{
    PrimaryInventory, EquippedItem, NutrientSlot, AutomaticUpgrade
}

[System.Serializable]
public class CraftingRecipe
{
    public InventoryItemType itemType;
    public string itemName;
    public string description;
    public Color iconColor;

    public InventoryItem[] requiredMaterials;

    public CraftingDestination destination;
}