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

            case InventoryItemType.Resource3:
                itemIcon.color = new Color(0.65f, 0.3f, 0.8f);
                itemLabel.text = "R3 x" + item.quantity;
                break;

            case InventoryItemType.Nutrient1:
                itemIcon.color = new Color(0.51f, 0.78f, 0.47f);
                itemLabel.text = "Nutrient-1";
                break;

            case InventoryItemType.Nutrient2:
                itemIcon.color = new Color(0.15f, 0.61f, 0.32f);
                itemLabel.text = "Nutrient-2";
                break;

            case InventoryItemType.Omnidrill1:
                itemIcon.color = new Color(0.66f, 0.66f, 0.66f);
                itemLabel.text = "Omnidrill-1";
                break;

            case InventoryItemType.Omnidrill2:
                itemIcon.color = new Color(0.84f, 0.64f, 0.30f);
                itemLabel.text = "Omnidrill-2";
                break;

            case InventoryItemType.HeatTank1:
                itemIcon.color = new Color(0.81f, 0.32f, 0.32f);
                itemLabel.text = "HT1 x" + item.quantity;
                break;

            case InventoryItemType.HeatTank2:
                itemIcon.color = new Color(0.73f, 0.30f, 0.61f);
                itemLabel.text = "HT2 x" + item.quantity;
                break;

            case InventoryItemType.OxygenTank1:
                itemIcon.color = new Color(0.35f, 0.61f, 0.83f);
                itemLabel.text = "OT1 x" + item.quantity;
                break;

            case InventoryItemType.OxygenTank2:
                itemIcon.color = new Color(0.27f, 0.35f, 0.80f);
                itemLabel.text = "OT2 x" + item.quantity;
                break;

            case InventoryItemType.HeatDrill1:
                itemIcon.color = new Color(0.90f, 0.49f, 0.22f);
                itemLabel.text = "HDI x" + item.quantity;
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
