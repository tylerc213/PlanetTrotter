using UnityEngine;

public class ResourceThree : MonoBehaviour, Interactable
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

        if (equippedItem == null || equippedItem.itemType != InventoryItemType.Omnidrill2)
        {
            Debug.Log("Omnidrill-2 is required to harvest resource-3");
            return;
        }

        inventorySystem.AddItem(InventoryItemType.Resource3, 1);

        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);
    }
}
