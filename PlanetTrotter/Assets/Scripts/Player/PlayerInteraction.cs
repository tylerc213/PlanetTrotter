using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{

    // Distance required for interaction
    public float interactionDistance = 3f;

    // References the closest object that extends the interactable interface
    private Interactable currentInteractable;

    // Update is called once per frame
    void Update()
    {

        // Find the nearest interactable object
        // Will update currentInteractable
        FindInteractable();

        // Interact with the nearby interactable object if space is pressed
        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (currentInteractable != null)
            {
                currentInteractable.Interact();
            }
        }
    }

    // Use function to return an array of colliders within a specific sphere
    // Set closest distance to max distance
    // Sort through each found object and find the closest
    // Ignore objects that aren't interactable
    void FindInteractable()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, interactionDistance);
        currentInteractable = null;
        float closestDistance = interactionDistance;

        foreach (Collider nearbyObject in nearbyObjects)
        {
            Interactable interactable = nearbyObject.GetComponentInParent<Interactable>();

            if (interactable == null)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, nearbyObject.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentInteractable = interactable;
            }

        }
    }
}
