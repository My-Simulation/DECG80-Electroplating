using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{
    public Material waterMaterial; // Assign in Inspector
    public Color startColor = new Color(0, 0.5f, 1, .5f);  // Blue
    public Color endColor = new Color(0.5f, 0, 0.5f, .5f); // Purple
    public float transitionDuration = 3f; // Time in seconds

    private float elapsedTime = 0f;

    private void Start()
    {
        waterMaterial.SetColor("_BaseColor", startColor);
    }
    public bool MixTheWaterNow;
    void Update()
    {
        if (waterMaterial != null && MixTheWaterNow)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / transitionDuration);
            // Smoothly interpolate color over time
            Color newColor = Color.Lerp(startColor, endColor, t);
            waterMaterial.SetColor("_BaseColor", newColor);
        }
    }
    public void ResetWater()
    {
        MixTheWaterNow = false;
        elapsedTime = 0;
        waterMaterial.SetColor("_BaseColor", startColor);
    }
}
