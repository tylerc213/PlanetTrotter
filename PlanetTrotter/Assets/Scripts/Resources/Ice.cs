using UnityEngine;

public class Ice : MonoBehaviour, Interactable
{

    // Interactable interface
    public void Interact()
    {

        // Check the playyer's equipped item
        InventorySystem inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
        InventoryItem equippedItem = inventorySystem.GetEquippedItem();

        // Deny harvesting if the player does not have an omnidrill-2 or the heat drill add-on
        if (equippedItem == null || equippedItem.itemType != InventoryItemType.Omnidrill2)
        {
            Debug.Log("Omnidrill-2 is required to harvest ice.");
            return;
        }
        if (inventorySystem.GetItemQuantity(InventoryItemType.HeatDrill1) <= 0)
        {
            Debug.Log("The Heat Drill Add-On is required to harvest ice.");
            return;
        }

        // Add the ice to the inventory, reveal resource 3 underneath, and increase the overworld temperature
        inventorySystem.AddItem(InventoryItemType.Ice, 1);
        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RevealResourceThree(gameObject);
        PlayerStateManager.Instance.GetComponent<WorldEnvironment>().IncreaseTemperature();
    }
}
