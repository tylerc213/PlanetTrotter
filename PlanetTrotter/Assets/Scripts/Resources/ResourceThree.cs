using UnityEngine;

public class ResourceThree : MonoBehaviour, Interactable
{
    // Interactable interface
    public void Interact()
    {

        // Check the equipped item
        InventorySystem inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
        InventoryItem equippedItem = inventorySystem.GetEquippedItem();

        // If the player does not have an omnidrill-2, do not let them harvest
        if (equippedItem == null || equippedItem.itemType != InventoryItemType.Omnidrill2)
        {
            Debug.Log("Omnidrill-2 is required to harvest resource-3");
            return;
        }

        // Harvest the resource and add it to the inventory
        inventorySystem.AddItem(InventoryItemType.Resource3, 1);
        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);
    }
}
