using UnityEngine;

public class CraftingSystem : MonoBehaviour
{

    public CraftingRecipe[] recipes;

    private InventorySystem inventorySystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake()
    {
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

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

            case CraftingDestination.AutomaticUpgrade:
                Debug.Log("Automatic upgrades not yet implemented");
                return;
        }

        Debug.Log("Successfully crafted " + recipe.itemName);
    }
}
