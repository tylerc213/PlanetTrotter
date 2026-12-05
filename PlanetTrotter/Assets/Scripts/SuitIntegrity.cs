using UnityEngine;

public class SuitIntegrity : MonoBehaviour
{
    [Header("Suit Integrity")]
    public float maxIntegrity = 100f;
    public float currentIntegrity = 100f;
    public float coldThreshold = -30f;
    public float depletionRate = 1f;
    public float snowstormDepletionRate = 2f;
    public float heatTank1Multiplier = 0.5f;

    private WorldEnvironment worldEnvironment;
    private OxygenSystem oxygenSystem;
    private SnowstormSystem snowstormSystem;
    private InventorySystem inventorySystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        worldEnvironment = FindAnyObjectByType<WorldEnvironment>();
        oxygenSystem = GetComponent<OxygenSystem>();
        snowstormSystem = PlayerStateManager.Instance.GetComponent<SnowstormSystem>();
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (worldEnvironment == null ||  oxygenSystem == null) return;

        if (oxygenSystem.isInBase)
        {
            return;
        }

        bool hasHeatTank1 = inventorySystem.GetItemQuantity(InventoryItemType.HeatTank1) > 0;

        bool hasHeatTank2 = inventorySystem.GetItemQuantity(InventoryItemType.HeatTank2) > 0;

        if (worldEnvironment.currentTemperature < coldThreshold && !hasHeatTank1 && !hasHeatTank2)
        {
            currentIntegrity -= depletionRate * Time.deltaTime;
        }

        if (snowstormSystem.isSnowstormActive && !hasHeatTank2)
        {

            float currentSnowstormRate = snowstormDepletionRate;

            if (hasHeatTank1)
            {
                currentSnowstormRate *= heatTank1Multiplier;
            }

            currentIntegrity -= currentSnowstormRate * Time.deltaTime;
        }

        currentIntegrity = Mathf.Clamp(currentIntegrity, 0f, maxIntegrity);
    }
}
