using UnityEngine;

public class WorldEnvironment : MonoBehaviour
{

    [Header("Atmospheric Conditions")]
    public float atmosphericOxygen = 0f;
    public float currentTemperature = -20f;
    public float daytimeTemperature = -20f;
    public float nighttimeTemperature = -60f;

    [Header("Environmental Progression")]
    public float temperatureIncrease = 0f;
    public float temperatureIncreasePerIce = 3f;

    public float oxygenIncreasePerCell = 0.05f;
    public float maximumAtmosphericOxygen = 21f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseTemperature()
    {
        temperatureIncrease += temperatureIncreasePerIce;

        Debug.Log("Planetary temperature increase: " + temperatureIncrease + " degrees.");
    }

    public void IncreaseAtmosphericOxygen()
    {
        atmosphericOxygen += oxygenIncreasePerCell;

        atmosphericOxygen = Mathf.Clamp(atmosphericOxygen, 0f, maximumAtmosphericOxygen);
    }
}
