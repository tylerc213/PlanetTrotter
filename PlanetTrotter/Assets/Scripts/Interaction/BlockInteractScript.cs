using UnityEngine;

public class BlockInteractScript : MonoBehaviour
{

    // Values to enable promptUI to appear within a given distance
    public Transform player;
    public GameObject promptUI;
    public float interactionDistance = 3f;

    // Lets prompt match cameria orientation
    private Camera mainCamera;

    // Initialize camera and set promptUI to inactive
    private void Start()
    {
        mainCamera = Camera.main;

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void Update()
    {
        // return if components are not found
        if (player == null || promptUI == null)
        {
            return;
        }

        float distance = Vector3.Distance(player.position, transform.position);

        // if player is close enough, set the prompt to active and align it with the camera
        if(distance <= interactionDistance)
        {
            promptUI.SetActive(true);

            if(mainCamera != null)
            {
                promptUI.transform.rotation = mainCamera.transform.rotation;
            }
        }
        else 
        {
            promptUI.SetActive(false);
        }
    }
}
