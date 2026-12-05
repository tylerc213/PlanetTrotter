using UnityEngine;
using System.Collections.Generic;

public class InventorySystem : MonoBehaviour
{

    // Number of primary inventory slots
    public const int SlotCount = 25;

    // Stores the item in each primary inventory slot
    private InventoryItem[] slots = new InventoryItem[SlotCount];

    // Stores the item in the equipment slot
    private InventoryItem equippedItem;

    // Stores the item in the nutrient slot
    private InventoryItem equippedNutrient;

    // Define inspector-accessible integrity values for nutrient tiers
    [Header("Nutrient Durability")]
    public float nutrient1MaxDurability = 120f;
    public float nutrient2MaxDurability = 300f;

    // Tracks the remaining durability of the equipped nutrient
    private float nutrientDurability = 0f;

    // Retrieve the item in a particular slot
    public InventoryItem GetItem(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
        {
            return null;
        }

        return slots[slotIndex];
    }

    // Move or swap items between two slots
    public void MoveItem(int fromIndex, int toIndex)
    {
        // Check if the swap values are invalid
        if (!IsValidSlot(fromIndex) || !IsValidSlot(toIndex))
        {
            return;
        }
        if (fromIndex == toIndex)
        {
            return;
        }

        // Perform the swap
        InventoryItem temporaryItem = slots[fromIndex];
        slots[fromIndex] = slots[toIndex];
        slots[toIndex] = temporaryItem;
    }

    // Check whether a slot request is in the valid range
    private bool IsValidSlot(int slotIndex)
    {
        return slotIndex >= 0 && slotIndex < SlotCount;
    }

    // Adds a given item to the inventory in a given quantity
    public void AddItem(InventoryItemType itemType, int amount)
    {

        // Filter for valid values
        if (itemType == InventoryItemType.None || amount <= 0)
        {
            return;
        }

        // Go through the slots and add to the quantity if it exists
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].itemType == itemType)
            {
                slots[i].quantity += amount;
                return;
            }
        }

        // If the item is not in inventory, add the item to the first empty slot
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new InventoryItem(itemType, amount);
                return;
            }
        }
    }

    // Replaces the existing primary inventory array with a new one
    public void ClearInventory()
    {
        slots = new InventoryItem[SlotCount];
    }

    // Clears the primary inventory and character slots
    public void ResetInventory()
    {
        ClearInventory();

        SetEquippedItem(InventoryItemType.None);
        SetEquippedNutrient(InventoryItemType.None);
    }

    // Record a list of inventory save data
    // This keeps the slot number, item type, and quantity
    public List<InventorySaveData> GetInventoryData()
    {
        List<InventorySaveData> inventoryData = new List<InventorySaveData>();

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                InventorySaveData itemData = new InventorySaveData();

                itemData.slotIndex = i;
                itemData.itemType = slots[i].itemType;
                itemData.quantity = slots[i].quantity;

                inventoryData.Add(itemData);
            }
        }

        return inventoryData;
    }

    // This reconstructs the primary inventory
    public void RestoreInventoryData(List<InventorySaveData> inventoryData)
    {
        ClearInventory();

        if (inventoryData == null)
        {
            return;
        }

        foreach (InventorySaveData itemData in inventoryData)
        {
            if (!IsValidSlot(itemData.slotIndex))
            {
                continue;
            }

            if (itemData.itemType == InventoryItemType.None || itemData.quantity <= 0)
            {
                continue;
            }

            slots[itemData.slotIndex] = new InventoryItem(itemData.itemType, itemData.quantity);
        }
    }

    // Return the current equipped item
    public InventoryItem GetEquippedItem()
    {
        return equippedItem;
    }

    // Set the equipped item to a given item type
    public void SetEquippedItem(InventoryItemType itemType)
    {
        if (itemType == InventoryItemType.None)
        {
            equippedItem = null;
            return;
        }

        equippedItem = new InventoryItem(itemType, 1);
    }

    // Return the current equipped nutrient
    public InventoryItem GetEquippedNutrient()
    {
        return equippedNutrient;
    }

    // Set the equipped nutrient to a given item type
    public void SetEquippedNutrient(InventoryItemType itemType)
    {
        if (itemType == InventoryItemType.None)
        {
            equippedNutrient = null;
            nutrientDurability = 0f;
            return;
        }

        equippedNutrient = new InventoryItem(itemType, 1);

        // Alter the durability based on the nutrient being used
        switch (itemType)
        {
            case InventoryItemType.Nutrient1:
                nutrientDurability = nutrient1MaxDurability;
                break;

            case InventoryItemType.Nutrient2:
                nutrientDurability = nutrient2MaxDurability;
                break;
        }
    }

    // Go through all the slots until finding the specified type
    // Then return the count for that type
    public int GetItemQuantity(InventoryItemType itemType)
    {
        int totalQuantity = 0;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].itemType == itemType)
            {
                totalQuantity += slots[i].quantity;
            }
        }

        return totalQuantity;
    }

    // Return if the player cannot craft the given recipe due to quantity
    // If the player has enough, subtract the amount
    public void RemoveItem(InventoryItemType itemType, int amount)
    {
        if (amount <= 0 || GetItemQuantity(itemType) < amount)
        {
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].itemType == itemType)
            {
                if (slots[i].quantity > amount)
                {
                    slots[i].quantity -= amount;
                    return;
                }
                else
                {
                    amount -= slots[i].quantity;
                    slots[i] = null;
                }

                if (amount == 0)
                {
                    return;
                }
            }
        }
    }

    // Return the current nutrient durability
    public float GetNutrientDurability()
    {
        return nutrientDurability;
    }

    // Eat the nutrient at the given amount, and potentially eat it all
    public void ConsumeNutrient(float amount)
    {
        if (equippedNutrient == null)
        {
            return;
        }

        nutrientDurability -= amount;

        if (nutrientDurability <= 0f)
        {
            Debug.Log("Equipped nutrient has been fully consumed");
            SetEquippedNutrient(InventoryItemType.None);
        }
    }

    // Set a new nutrient value to be obtained
    public void RestoreNutrientDurability(float durability)
    {
        if (equippedNutrient == null || durability <= 0f)
        {
            SetEquippedNutrient(InventoryItemType.None);
            return;
        }

        nutrientDurability = durability;

        Debug.Log("Restored nutrient durability: " + nutrientDurability);
    }
}
