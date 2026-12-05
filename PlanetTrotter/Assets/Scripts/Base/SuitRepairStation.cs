using UnityEngine;

public class SuitRepairStation : MonoBehaviour, Interactable
{
    // Initialize suit integrity
    private SuitIntegrity suitIntegrity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        suitIntegrity = FindAnyObjectByType<SuitIntegrity>();
    }

    // Repair suit integrity to max upon interact
    public void Interact()
    {
        if (suitIntegrity == null)
        {
            return;
        }

        suitIntegrity.currentIntegrity = suitIntegrity.maxIntegrity;
    }
}
