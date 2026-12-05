using UnityEngine;

public class ResourceTwo : MonoBehaviour, Interactable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        InventorySystem inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();

        InventoryItem equippedItem = inventorySystem.GetEquippedItem();

        if (equippedItem == null || (equippedItem.itemType != InventoryItemType.Omnidrill1 && equippedItem.itemType != InventoryItemType.Omnidrill2))
        {
            Debug.Log("An Omnidrill is required to harvest Resource-2");
            return;
        }

        inventorySystem.AddItem(InventoryItemType.Resource2, 1);

        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);
    }
}
