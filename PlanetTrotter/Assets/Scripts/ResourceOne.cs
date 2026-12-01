using UnityEngine;

public class ResourceOne : MonoBehaviour, Interactable
{

    [Header("Mining Settings")]
    public float integrityCost = 5f;

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        SuitIntegrity suitIntegrity = FindAnyObjectByType<SuitIntegrity>();

        if (suitIntegrity == null)
        {
            return;
        }

        suitIntegrity.currentIntegrity -= integrityCost;
        suitIntegrity.currentIntegrity = Mathf.Clamp(suitIntegrity.currentIntegrity, 0f, suitIntegrity.maxIntegrity);

        PlayerStateManager.Instance.GetComponent<InventorySystem>().AddItem(InventoryItemType.Resource1, 1);

        PlayerStateManager.Instance.GetComponent<ResourceSpawner>().RemoveResource(gameObject);

    }
}
