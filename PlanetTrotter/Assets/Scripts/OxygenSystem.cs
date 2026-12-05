using UnityEngine;

public class OxygenSystem : MonoBehaviour
{

    public float maxOxygen = 100f;
    public float currentOxygen = 100f;

    public float depletionRate = 5f;
    public float minimumDepletionRate = 1f;
    public float refillRate = 20f;

    public float oxygenTank1Multiplier = 0.5f;
    public float oxygenTank2Multiplier = 0.05f;

    public bool isInBase = true;

    public Vector3 baseRespawnPosition = new Vector3(15f, 1f, 0f);

    private Rigidbody rb;
    private InventorySystem inventorySystem;
    private WorldEnvironment worldEnvironment;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventorySystem = PlayerStateManager.Instance.GetComponent<InventorySystem>();
        worldEnvironment = PlayerStateManager.Instance.GetComponent<WorldEnvironment>();
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isInBase)
        {
            currentOxygen += refillRate * Time.deltaTime;
        }
        else
        {
            float percentage = currentOxygen / maxOxygen;

            float currentDepletionRate = Mathf.Lerp(minimumDepletionRate, depletionRate, percentage);
            
            if (inventorySystem.GetItemQuantity(InventoryItemType.OxygenTank2) > 0)
            {
                currentDepletionRate *= oxygenTank2Multiplier;
            }
            else if (inventorySystem.GetItemQuantity(InventoryItemType.OxygenTank1) > 0)
            {
                currentDepletionRate *= oxygenTank1Multiplier;
            }

            float atmosphericMultiplier = 1f - Mathf.Clamp01(worldEnvironment.atmosphericOxygen / worldEnvironment.maximumAtmosphericOxygen);

            currentDepletionRate *= atmosphericMultiplier;

            currentOxygen -= currentDepletionRate * Time.deltaTime;
        }

        currentOxygen = Mathf.Clamp(currentOxygen, 0f, maxOxygen);
    }
}
