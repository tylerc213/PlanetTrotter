using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum InventorySlotType
{
    Primary, EquippedItem, Nutrient
}

public class InventorySlotUI : MonoBehaviour
{

    public int slotIndex;

    public InventorySlotType slotType = InventorySlotType.Primary;

    public Image itemIcon;
    public TextMeshProUGUI itemLabel;

    private InventorySystem inventorySystem;
    private InventoryUI inventoryUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize(InventorySystem system, InventoryUI ui)
    {
        inventorySystem = system;
        inventoryUI = ui;

        RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        InventoryItem item = null;

        switch (slotType)
        {
            case InventorySlotType.Primary:
                item = inventorySystem.GetItem(slotIndex);
                break;
            
            case InventorySlotType.EquippedItem:
                item = inventorySystem.GetEquippedItem();
                break;

            case InventorySlotType.Nutrient:
                item = inventorySystem.GetEquippedNutrient();
                break;
        }

        if (item == null)
        {
            itemIcon.enabled = false;
            itemLabel.text = "";
            return;
        }

        itemIcon.enabled = true;

        switch (item.itemType)
        {
            case InventoryItemType.Resource1:
                itemIcon.color = new Color(0.55f, 0.45f, 0.3f);
                itemLabel.text = "R1 x" + item.quantity;
                break;

            case InventoryItemType.Resource2:
                itemIcon.color = new Color(0.35f, 0.4f, 0.5f);
                itemLabel.text = "R2 x" + item.quantity;
                break;

            case InventoryItemType.Ice:
                itemIcon.color = new Color(0.4f, 0.8f, 1f);
                itemLabel.text = "ICE x" + item.quantity;
                break;
        }
    }

    public void OnSlotClicked()
    {
        if (slotType != InventorySlotType.Primary)
        {
            return;
        }

        inventoryUI.SelectSlot(slotIndex);
    }
}
