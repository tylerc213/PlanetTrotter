using UnityEngine;

public class HealthSystem : MonoBehaviour
{

    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    public float damageRate = 10f;

    public float starvationDamageRate = 5f;

    private OxygenSystem oxygenSystem;
    private SuitIntegrity suitIntegrity;
    private Rigidbody rb;
    private NutrientSystem nutrientSystem;
    private WorldEnvironment worldEnvironment;

    private bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        if (isDead || oxygenSystem == null || suitIntegrity == null || nutrientSystem == null)
        {
            return;
        }

        if (!oxygenSystem.isInBase)
        {
            if ((oxygenSystem.currentOxygen <= 0f && worldEnvironment.atmosphericOxygen < worldEnvironment.maximumAtmosphericOxygen) || suitIntegrity.currentIntegrity <= 0f)
            {
                currentHealth -= damageRate * Time.deltaTime;
            }
        }

        if (nutrientSystem.currentHunger <= 0f)
        {
            currentHealth -= starvationDamageRate * Time.deltaTime;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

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
