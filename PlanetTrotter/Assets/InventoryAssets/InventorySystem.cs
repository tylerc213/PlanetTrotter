using UnityEngine;
using System.Collections.Generic;

public class InventorySystem : MonoBehaviour
{

    // Number of inventory slots
    public const int SlotCount = 25;

    // Stores the item in each inventory slot
    private InventoryItem[] slots = new InventoryItem[SlotCount];

    private InventoryItem equippedItem;
    private InventoryItem equippedNutrient;

    [Header("Nutrient Durability")]
    public float nutrient1MaxDurability = 120f;
    public float nutrient2MaxDurability = 300f;

    private float nutrientDurability = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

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
        if (!IsValidSlot(fromIndex) || !IsValidSlot(toIndex))
        {
            return;
        }

        if (fromIndex == toIndex)
        {
            return;
        }

        InventoryItem temporaryItem = slots[fromIndex];

        slots[fromIndex] = slots[toIndex];
        slots[toIndex] = temporaryItem;
    }

    // Check whether a slot is valid
    private bool IsValidSlot(int slotIndex)
    {
        return slotIndex >= 0 && slotIndex < SlotCount;
    }

    public void AddItem(InventoryItemType itemType, int amount)
    {
        if (itemType == InventoryItemType.None || amount <= 0)
        {
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].itemType == itemType)
            {
                slots[i].quantity += amount;
                return;
            }
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new InventoryItem(itemType, amount);
                return;
            }
        }

        Debug.Log("Inventory is full. Could not add " + amount + " " + itemType + ".");
    }

    public void ClearInventory()
    {
        slots = new InventoryItem[SlotCount];
    }

    public void ResetInventory()
    {
        ClearInventory();

        SetEquippedItem(InventoryItemType.None);
        SetEquippedNutrient(InventoryItemType.None);
    }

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

    public InventoryItem GetEquippedItem()
    {
        return equippedItem;
    }

    public void SetEquippedItem(InventoryItemType itemType)
    {
        if (itemType == InventoryItemType.None)
        {
            equippedItem = null;
            return;
        }

        equippedItem = new InventoryItem(itemType, 1);
    }

    public InventoryItem GetEquippedNutrient()
    {
        return equippedNutrient;
    }

    public void SetEquippedNutrient(InventoryItemType itemType)
    {
        if (itemType == InventoryItemType.None)
        {
            equippedNutrient = null;
            nutrientDurability = 0f;
            return;
        }

        equippedNutrient = new InventoryItem(itemType, 1);

        switch (itemType)
        {
            case InventoryItemType.Nutrient1:
                nutrientDurability = nutrient1MaxDurability;
                break;

            case InventoryItemType.Nutrient2:
                nutrientDurability = nutrient2MaxDurability;
                break;
        }

        Debug.Log("Equipped " + itemType + " with Durability: " + nutrientDurability);
    }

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

    public float GetNutrientDurability()
    {
        return nutrientDurability;
    }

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
