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
}
