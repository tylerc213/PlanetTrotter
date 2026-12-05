using UnityEngine;

public class ResourceOne : MonoBehaviour, Interactable
{

    // Suit integrity damage if the player mines bare-handed
    [Header("Mining Settings")]
    public float integrityCost = 5f;

    // Interableable interface, invoked by PlayerInteraction when player presses space
    public void Interact()
    {

        // Initialize the suit integrity component and check that it succeeded
        SuitIntegrity suitIntegrity = FindAnyObjectByType<SuitIntegrity>();

        if (suitIntegrity == null)
        {
            return;
        }

        // Access the inventory system's equipped item
        InventorySystem inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
        InventoryItem equippedItem = inventorySystem.GetEquippedItem();

        // If the player isn't using a drill, reduce suit integrity
        if (equippedItem == null || (equippedItem.itemType != InventoryItemType.Omnidrill1 && equippedItem.itemType != InventoryItemType.Omnidrill2))
        {
            suitIntegrity.currentIntegrity -= integrityCost;
            suitIntegrity.currentIntegrity = Mathf.Clamp(suitIntegrity.currentIntegrity, 0f, suitIntegrity.maxIntegrity);
        }

        // Add the mined resource 1 to the player's inventory
        inventorySystem.AddItem(InventoryItemType.Resource1, 1);

        // Remove the resource's saved value
        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);

    }
}
