using UnityEngine;

public class CraftingSystem : MonoBehaviour
{

    // Stores all crafting recipes configured using the inspector
    // Basically, a list of item types and their destinations
    public CraftingRecipe[] recipes;

    // Stores a reference to the player's inventory for crafting access
    private InventorySystem inventorySystem;

    // Initialize the inventory instance
    void Awake()
    {
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
    }

    // Returns how much of a given crafting material the player possesses in their inventory
    // Special checks are needed for Omnidrill2 to craft Omnidrill2 add-on
    // This is because it is a equipped item, so GetItemQuantity cannot search through it
    public int GetMaterialQuantity(InventoryItemType itemType)
    {
        if (itemType == InventoryItemType.Omnidrill2)
        {
            InventoryItem equippedItem = inventorySystem.GetEquippedItem();

            if (equippedItem != null && equippedItem.itemType == itemType)
            {
                return equippedItem.quantity;
            }

            return 0;
        }

        return inventorySystem.GetItemQuantity(itemType);
    }

    // Find out if the player has enough of the required materials to craft a given recipe
    public bool CanCraft(int recipeIndex)
    {
        CraftingRecipe recipe = recipes[recipeIndex];

        foreach (InventoryItem material in recipe.requiredMaterials)
        {
            if (GetMaterialQuantity(material.itemType) < material.quantity)
            {
                return false;
            }
        }

        return true;
    }

    // If the player has enough to create a recipe, remove each instance of that required material
    // Create an exception for Omnidrill2 as it uses an add-on
    public void ConsumeMaterials(int recipeIndex)
    {
        if (!CanCraft(recipeIndex))
        {
            return;
        }

        CraftingRecipe recipe = recipes[recipeIndex];

        foreach (InventoryItem material in recipe.requiredMaterials)
        {
            if (material.itemType == InventoryItemType.Omnidrill2)
            {
                continue;
            }

            inventorySystem.RemoveItem(material.itemType, material.quantity);
        }
    }

    // Set the item in the player's inventory where it belongs
    public void CraftItem(int recipeIndex)
    {
        if (!CanCraft(recipeIndex))
        {
            return;
        }

        CraftingRecipe recipe = recipes[recipeIndex];

        switch (recipe.destination)
        {
            case CraftingDestination.PrimaryInventory:
                ConsumeMaterials(recipeIndex);
                inventorySystem.AddItem(recipe.itemType, 1);
                break;

            case CraftingDestination.EquippedItem:
                ConsumeMaterials(recipeIndex);
                inventorySystem.SetEquippedItem(recipe.itemType);
                break;

            case CraftingDestination.NutrientSlot:
                ConsumeMaterials(recipeIndex);
                inventorySystem.SetEquippedNutrient(recipe.itemType);
                break;
        }
    }
}
