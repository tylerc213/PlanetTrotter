using UnityEngine;

public class OxygenRefillZone : MonoBehaviour
{
    // Set isInBase based on if the player enters or exits the base hitbox
    private void OnTriggerEnter(Collider other)
    {
        OxygenSystem oxygen = other.GetComponent<OxygenSystem>();

        if (oxygen != null)
        {
            oxygen.isInBase = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        OxygenSystem oxygen = other.GetComponent<OxygenSystem>();

        if (oxygen != null)
        {
            oxygen.isInBase = false;
        }
    }
}
