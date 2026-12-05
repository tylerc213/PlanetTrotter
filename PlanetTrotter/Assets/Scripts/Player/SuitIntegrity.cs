using UnityEngine;

public class SuitIntegrity : MonoBehaviour
{
    // Suit integrity inspector values
    [Header("Suit Integrity")]
    public float maxIntegrity = 100f;
    public float currentIntegrity = 100f;

    // Depletion rate in the cold and snow
    public float coldThreshold = -30f;
    public float depletionRate = 1f;
    public float snowstormDepletionRate = 2f;
    public float heatTank1Multiplier = 0.5f;

    // Private system components
    private WorldEnvironment worldEnvironment;
    private OxygenSystem oxygenSystem;
    private SnowstormSystem snowstormSystem;
    private InventorySystem inventorySystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Initialize the systems
    void Start()
    {
        worldEnvironment = PlayerStateManager.Instance.GetComponent<WorldEnvironment>();
        oxygenSystem = GetComponent<OxygenSystem>();
        snowstormSystem = PlayerStateManager.Instance.GetComponent<SnowstormSystem>();
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check for invalid components
        if (worldEnvironment == null ||  oxygenSystem == null) return;


        // Take no integrity damage inside of base
        if (oxygenSystem.isInBase)
        {
            return;
        }

        // Determine what items player has
        bool hasHeatTank1 = inventorySystem.GetItemQuantity(InventoryItemType.HeatTank1) > 0;
        bool hasHeatTank2 = inventorySystem.GetItemQuantity(InventoryItemType.HeatTank2) > 0;

        // Lose suit integrity if it is a low temperature outside and you do not have either heat tank
        if (worldEnvironment.currentTemperature < coldThreshold && !hasHeatTank1 && !hasHeatTank2)
        {
            currentIntegrity -= depletionRate * Time.deltaTime;
        }

        // Lose suit integrity if you are in a snowstorm without heat tank 2
        if (snowstormSystem.isSnowstormActive && !hasHeatTank2)
        {

            float currentSnowstormRate = snowstormDepletionRate;

            // Lose less suit integrity if you have heat tank 1
            if (hasHeatTank1)
            {
                currentSnowstormRate *= heatTank1Multiplier;
            }

            currentIntegrity -= currentSnowstormRate * Time.deltaTime;
        }

        // Clamp integrity to limit values
        currentIntegrity = Mathf.Clamp(currentIntegrity, 0f, maxIntegrity);
    }
}
