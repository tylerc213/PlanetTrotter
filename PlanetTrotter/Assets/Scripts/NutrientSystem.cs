using UnityEngine;

public class NutrientSystem : MonoBehaviour
{

    [Header("Hunger")]
    public float maxHunger = 100f;
    public float currentHunger = 100f;

    public float hungerDepletionRate = 1f;
    public float hungerRefillRate = 5f;

    [Header("Nutrient Consumption")]
    public float normalConsumptionRate = 1f;
    public float acceleratedConsumptionRate = 5f;

    private InventorySystem inventorySystem;

    private float debugTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (inventorySystem.GetEquippedNutrient() == null)
        {
            currentHunger -= hungerDepletionRate * Time.deltaTime;
        }
        else if (currentHunger < maxHunger)
        {
            currentHunger += hungerRefillRate * Time.deltaTime;

            inventorySystem.ConsumeNutrient(acceleratedConsumptionRate * Time.deltaTime);
        }
        else
        {
            inventorySystem.ConsumeNutrient(normalConsumptionRate * Time.deltaTime);
        }

        currentHunger = Mathf.Clamp(currentHunger, 0f, maxHunger);

        debugTimer += Time.deltaTime;

        if (debugTimer >= 5f)
        {
            Debug.Log("Hunger: " + currentHunger.ToString("F1") + " | Nutrient Durability: " + inventorySystem.GetNutrientDurability().ToString("F1"));

            debugTimer = 0f;
        }
    }
}
