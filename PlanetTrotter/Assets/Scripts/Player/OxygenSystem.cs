using UnityEngine;

public class OxygenSystem : MonoBehaviour
{

    // Define remaining oxygen and max capacity
    public float maxOxygen = 100f;
    public float currentOxygen = 100f;

    // Define depletion rate for oxygen and refill rate in base
    public float depletionRate = 5f;
    public float minimumDepletionRate = 1f;
    public float refillRate = 20f;

    // Define multipliers once oxygen tanks are available
    public float oxygenTank1Multiplier = 0.5f;
    public float oxygenTank2Multiplier = 0.05f;

    // Check to see if refilling should occur
    public bool isInBase = true;

    // Respawn on player death
    public Vector3 baseRespawnPosition = new Vector3(15f, 1f, 0f);

    // Private instance references
    private InventorySystem inventorySystem;
    private WorldEnvironment worldEnvironment;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Initialize system instances to know if player has oxygen tank or if the player has terraformed
    void Start()
    {
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
        worldEnvironment = PlayerStateManager.Instance.GetComponent<WorldEnvironment>();
    }

    // Update is called once per frame
    void Update()
    {

        // Replenish oxygen inside the base at refill rate
        if (isInBase)
        {
            currentOxygen += refillRate * Time.deltaTime;
        }

        else
        {

            // Find fraction of oxygen remaining
            float percentage = currentOxygen / maxOxygen;

            // Find amount to deplete by based on percentage (less percentage = slower depletion)
            float currentDepletionRate = Mathf.Lerp(minimumDepletionRate, depletionRate, percentage);
            
            // Decrease depletion rate based on oxygen tanks
            if (inventorySystem.GetItemQuantity(InventoryItemType.OxygenTank2) > 0)
            {
                currentDepletionRate *= oxygenTank2Multiplier;
            }
            else if (inventorySystem.GetItemQuantity(InventoryItemType.OxygenTank1) > 0)
            {
                currentDepletionRate *= oxygenTank1Multiplier;
            }

            // Decrease depletion rate based on oxygen in the atmosphere
            float atmosphericMultiplier = 1f - Mathf.Clamp01(worldEnvironment.atmosphericOxygen / worldEnvironment.maximumAtmosphericOxygen);

            currentDepletionRate *= atmosphericMultiplier;

            // Decrease current oxygen
            currentOxygen -= currentDepletionRate * Time.deltaTime;
        }

        // Stop oxygen from going out of limits
        currentOxygen = Mathf.Clamp(currentOxygen, 0f, maxOxygen);
    }
}
