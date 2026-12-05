using UnityEngine;

public class Ice : MonoBehaviour, Interactable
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
            Debug.Log("Omnidrill-2 is required to harvest ice.");
            return;
        }

        if (inventorySystem.GetItemQuantity(InventoryItemType.HeatDrill1) <= 0)
        {
            Debug.Log("The Heat Drill Add-On is required to harvest ice.");
            return;
        }

        inventorySystem.AddItem(InventoryItemType.Ice, 1);

        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RevealResourceThree(gameObject);

        PlayerStateManager.Instance.GetComponent<WorldEnvironment>().IncreaseTemperature();
    }
}
