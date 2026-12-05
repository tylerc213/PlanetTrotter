using UnityEngine;

public class HungerUI : MonoBehaviour
{

    public RectTransform hungerFill;

    private NutrientSystem nutrientSystem;
    private float fullWidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nutrientSystem = FindAnyObjectByType<NutrientSystem>();
        fullWidth = hungerFill.sizeDelta.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (nutrientSystem == null)
        {
            return;
        }

        float percentage = nutrientSystem.currentHunger / nutrientSystem.maxHunger;

        percentage = Mathf.Clamp01(percentage);

        hungerFill.sizeDelta = new Vector2(fullWidth * percentage, hungerFill.sizeDelta.y);
    }
}
