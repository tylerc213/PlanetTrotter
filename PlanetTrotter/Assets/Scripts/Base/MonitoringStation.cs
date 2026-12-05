using UnityEngine;

public class MonitoringStation : MonoBehaviour, Interactable
{
    // Instantiate object and set it active upon space bar within interact range
    public GameObject monitoringPanel;

    public void Interact()
    {
        monitoringPanel.SetActive(!monitoringPanel.activeSelf);
    }
}
