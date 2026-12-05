using UnityEngine;

public class ResourceTwo : MonoBehaviour, Interactable
{
    // Interactable interface, meets with playerinteraction script
    public void Interact()
    {

        // Find the player's equipped item
        InventorySystem inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
        InventoryItem equippedItem = inventorySystem.GetEquippedItem();

        // Don't let the player mine the resource if they do not have a drill
        if (equippedItem == null || (equippedItem.itemType != InventoryItemType.Omnidrill1 && equippedItem.itemType != InventoryItemType.Omnidrill2))
        {
            Debug.Log("An Omnidrill is required to harvest Resource-2");
            return;
        }

        // Add the resource to inventory and remove the instance
        inventorySystem.AddItem(InventoryItemType.Resource2, 1);
        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);
    }
}
