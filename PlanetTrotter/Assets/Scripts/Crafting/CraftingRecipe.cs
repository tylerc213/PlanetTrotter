using UnityEngine;

// Defines where to place the items once crafted
public enum CraftingDestination
{
    PrimaryInventory, EquippedItem, NutrientSlot, AutomaticUpgrade
}

// Defines the features to be used for the crafting preview panel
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