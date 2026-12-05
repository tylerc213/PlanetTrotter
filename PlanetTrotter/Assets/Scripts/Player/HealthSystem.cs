using UnityEngine;

public class HealthSystem : MonoBehaviour
{

    // Set health values
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    // Set basic damage and starvation rate
    public float damageRate = 10f;
    public float starvationDamageRate = 5f;

    // Set up intended systems
    private OxygenSystem oxygenSystem;
    private SuitIntegrity suitIntegrity;
    private Rigidbody rb;
    private NutrientSystem nutrientSystem;
    private WorldEnvironment worldEnvironment;

    // Don't lose health if dead
    private bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Initiate components
    void Start()
    {
        oxygenSystem = GetComponent<OxygenSystem>();
        suitIntegrity = GetComponent<SuitIntegrity>();
        rb = GetComponent<Rigidbody>();
        nutrientSystem = GetComponent<NutrientSystem>();
        worldEnvironment = PlayerStateManager.Instance.GetComponent<WorldEnvironment>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check for invalid scenarios
        if (isDead || oxygenSystem == null || suitIntegrity == null || nutrientSystem == null)
        {
            return;
        }

        // If out of base and our of oxygen or having too low of suit integrity, lose health
        if (!oxygenSystem.isInBase)
        {
            if ((oxygenSystem.currentOxygen <= 0f && worldEnvironment.atmosphericOxygen < worldEnvironment.maximumAtmosphericOxygen) || suitIntegrity.currentIntegrity <= 0f)
            {
                currentHealth -= damageRate * Time.deltaTime;
            }
        }

        // If starving, lose health
        if (nutrientSystem.currentHunger <= 0f)
        {
            currentHealth -= starvationDamageRate * Time.deltaTime;
        }

        // Clamp health to limits
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        // Die if health drops too low
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    // Respawn at the defined respawn position
    // Reset movement and all values
    void Die()
    {
        isDead = true;

        transform.position = oxygenSystem.baseRespawnPosition;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        currentHealth = maxHealth;
        oxygenSystem.currentOxygen = oxygenSystem.maxOxygen;
        suitIntegrity.currentIntegrity = suitIntegrity.maxIntegrity;

        nutrientSystem.currentHunger = nutrientSystem.maxHunger;

        PlayerStateManager.Instance.GetComponent<InventorySystem>().SetEquippedNutrient(InventoryItemType.None);

        oxygenSystem.isInBase = true;

        isDead = false;
    }
}
