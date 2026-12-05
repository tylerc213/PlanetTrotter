using UnityEngine;
using UnityEngine.SceneManagement;

public class SnowstormSystem : MonoBehaviour
{

    [Header("Snowstorm Frequency")]
    public float minimumWaitTime = 30f;
    public float maximumWaitTime = 60f;

    [Header("Snowstorm Duration")]
    public float minimumDuration = 10f;
    public float maximumDuration = 20f;

    public bool isSnowstormActive = false;

    [Header("Temperature Effects")]
    public float peakStormTemperatureIncrease = 30f;
    public float stormDisappearanceTemperatureIncrease = 60f;

    public float peakWaitMultiplier = 1f / 3f;
    public float finalWaitMultiplier = 4f;

    private WorldEnvironment worldEnvironment;

    private float stormTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        worldEnvironment = GetComponent<WorldEnvironment>();

        ResetSnowstorm();
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene().name != "Overworld")
        {
            return;
        }

        if (worldEnvironment.temperatureIncrease >= stormDisappearanceTemperatureIncrease)
        {
            if (isSnowstormActive)
            {
                EndSnowstorm();
            }

            return;
        }

        if (isSnowstormActive)
        {
            stormTimer -= Time.deltaTime;
        }
        else
        {
            stormTimer -= Time.deltaTime / GetWaitMultiplier();
        }

        if (stormTimer <= 0f)
        {
            if (isSnowstormActive)
            {
                EndSnowstorm();
            }
            else
            {
                StartSnowstorm();
            }
        }
    }

    private void StartSnowstorm()
    {
        isSnowstormActive = true;

        stormTimer = Random.Range(minimumDuration, maximumDuration);

        Debug.Log("Snowstorm started. Duration: " + stormTimer);
    }

    private void EndSnowstorm()
    {
        isSnowstormActive = false;

        stormTimer = Random.Range(minimumWaitTime, maximumWaitTime);

        Debug.Log("Snowstorm ended. Next storm in: " + stormTimer);
    }

    public void ResetSnowstorm()
    {
        isSnowstormActive = false;

        stormTimer = Random.Range(minimumWaitTime, maximumWaitTime);
    }

    private float GetWaitMultiplier()
    {
        float warming = worldEnvironment.temperatureIncrease;

        if (warming <= peakStormTemperatureIncrease)
        {
            float progression = warming / peakStormTemperatureIncrease;

            return Mathf.Lerp(1f, peakWaitMultiplier, progression);
        }

        else
        {
            float progression = (warming - peakStormTemperatureIncrease) / (stormDisappearanceTemperatureIncrease - peakStormTemperatureIncrease);

            return Mathf.Lerp(peakWaitMultiplier, finalWaitMultiplier, progression);
        }
    }

    public float GetStormTimer()
    {
        return stormTimer;
    }

    public void RestoreSnowstorm(bool active, float timer)
    {
        isSnowstormActive = active;
        stormTimer = timer;
    }
}
