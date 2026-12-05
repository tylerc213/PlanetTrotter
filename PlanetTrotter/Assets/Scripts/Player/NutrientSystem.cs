using UnityEngine;

public class NutrientSystem : MonoBehaviour
{
    // Max and current hunger
    [Header("Hunger")]
    public float maxHunger = 100f;
    public float currentHunger = 100f;

    // Depletion rate if no nutrients are available
    // Refill rate if nutrients are available
    public float hungerDepletionRate = 1f;
    public float hungerRefillRate = 5f;

    // Rate of consumption of nutrients
    [Header("Nutrient Consumption")]
    public float normalConsumptionRate = 1f;
    public float acceleratedConsumptionRate = 5f;

    // Inventory item import
    private InventorySystem inventorySystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Initialize the inventory
    void Start()
    {
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
    }

    // Update is called once per frame
    void Update()
    {
        // Prevents any calculations while the game is paused
        if (Time.timeScale == 0f)
        {
            return;
        }

        // Deplete hunger when no nutrients are equipped
        if (inventorySystem.GetEquippedNutrient() == null)
        {
            currentHunger -= hungerDepletionRate * Time.deltaTime;
        }

        // Deplete equipped nutrients faster and refill hunger bar if hungry
        else if (currentHunger < maxHunger)
        {
            currentHunger += hungerRefillRate * Time.deltaTime;

            inventorySystem.ConsumeNutrient(acceleratedConsumptionRate * Time.deltaTime);
        }

        // Consume at normal rate if not hunger (nutrient durability managed by inventory)
        else
        {
            inventorySystem.ConsumeNutrient(normalConsumptionRate * Time.deltaTime);
        }

        // Clamp hunger values at limits
        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);
    }
}
