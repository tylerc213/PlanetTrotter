using UnityEngine;

public class SnowstormVisuals : MonoBehaviour
{

    private ParticleSystem snowParticles;
    private SnowstormSystem snowstormSystem;
    private OxygenSystem oxygenSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        snowParticles = GetComponent<ParticleSystem>();

        snowstormSystem = PlayerStateManager.Instance.GetComponent<SnowstormSystem>();

        oxygenSystem = GetComponentInParent<OxygenSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (snowstormSystem.isSnowstormActive && !oxygenSystem.isInBase)
        {
            if (!snowParticles.isPlaying)
            {
                snowParticles.Play();
            }
        }
        else
        {
            if (snowParticles.isPlaying)
            {
                snowParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
