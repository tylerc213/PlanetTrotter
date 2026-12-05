using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Set for the player
    public Transform target;

    public float followSpeed = 8f;
    public float cameraHeight = 15f;

    // Make the camera follow the player's position
    // LateUpdate is useful for camera following scripts as it can respond to the player's position after it updates
    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = new Vector3(target.position.x, cameraHeight, target.position.z);

        // Use linear interpolation for a smooth catchup and slowdown
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

    }
}
