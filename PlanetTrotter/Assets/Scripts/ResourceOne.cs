using UnityEngine;

public class ResourceOne : MonoBehaviour, Interactable
{

    [Header("Mining Settings")]
    public float integrityCost = 5f;

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        SuitIntegrity suitIntegrity = FindAnyObjectByType<SuitIntegrity>();

        if (suitIntegrity == null)
        {
            return;
        }

        InventorySystem inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();

        InventoryItem equippedItem = inventorySystem.GetEquippedItem();

        if (equippedItem == null || (equippedItem.itemType != InventoryItemType.Omnidrill1 && equippedItem.itemType != InventoryItemType.Omnidrill2))
        {
            suitIntegrity.currentIntegrity -= integrityCost;
            suitIntegrity.currentIntegrity = Mathf.Clamp(suitIntegrity.currentIntegrity, 0f, suitIntegrity.maxIntegrity);
        }

        inventorySystem.AddItem(InventoryItemType.Resource1, 1);

        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);

    }
}
