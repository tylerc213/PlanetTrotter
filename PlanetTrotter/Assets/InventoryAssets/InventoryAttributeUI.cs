using UnityEngine;

public class InventoryAttributeUI : MonoBehaviour
{

    [Header("Attribute Bars")]
    public RectTransform integrityFill;
    public RectTransform oxygenFill;
    public RectTransform nutrientFill;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Canvas.ForceUpdateCanvases();

        PlayerStateManager playerState = PlayerStateManager.Instance;

        InventorySystem inventorySystem = playerState.GetComponent<InventorySystem>();

        SetBarFill(integrityFill, playerState.savedSuitIntegrity / 100f);

        SetBarFill(oxygenFill, playerState.savedOxygen / 100f);

        float nutrientPercentage = 0f;

        InventoryItem equippedNutrient = inventorySystem.GetEquippedNutrient();

        if (equippedNutrient != null)
        {
            float durability = inventorySystem.GetNutrientDurability();

            switch (equippedNutrient.itemType)
            {
                case InventoryItemType.Nutrient1:
                    nutrientPercentage = durability / inventorySystem.nutrient1MaxDurability;
                    break;

                case InventoryItemType.Nutrient2:
                    nutrientPercentage = durability / inventorySystem.nutrient2MaxDurability;
                    break;
            }
        }

        SetBarFill(nutrientFill, nutrientPercentage);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SetBarFill(RectTransform fill, float percentage)
    {
        RectTransform background = fill.parent as RectTransform;

        percentage = Mathf.Clamp01(percentage);

        fill.sizeDelta = new Vector2(background.rect.width * percentage, fill.sizeDelta.y);
    }
}
