using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyManager : MonoBehaviour
{
    public Animator keyAnimator;          // Reference to the Animator for key animations
    public Transform ammeterNeedle;       // Reference to the needle's Transform
    public Light bulb;                    // Reference to the Light component for the bulb
    public GameObject[] wireBalls;        // Array of wire ball GameObjects
    private bool isReset = false;    
    public GameObject PointLight;
    // Tracks whether the environment is reset

    void Start()
    {
        if (keyAnimator == null)
            Debug.LogError("Key Animator is not assigned.");

        // Initialize environment in resumed state
        ResumeEnvironment();
    }

    void OnMouseDown()
    {
        if (keyAnimator == null) return;

        // Play the appropriate animation
        if (isReset)
        {
            keyAnimator.Play("CloseKey");
            ResumeEnvironment();
        }
        else
        {
            keyAnimator.Play("OpenKey");
            ResetEnvironment();
        }

        // Toggle state
        isReset = !isReset;
    }

    private void ResetEnvironment()
    {
        // Reset the ammeter needle to y = 0
        if (ammeterNeedle != null)
        {
            ammeterNeedle.localEulerAngles = new Vector3(35.468f, -57.23f, 20.481f);
        }
        FindObjectOfType<WireBallAniimation>().IsKeyOn = false;
        
        FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text = 0.ToString();
        FindObjectOfType<VoltmeterDrag>().valueTextVolatageInCalculation.text = "∞";
        FindObjectOfType<VoltmeterDrag>().valueTextVolatageInout.text = "∞";


        // Turn off the bulb
        if (bulb != null)
        {
            bulb.intensity = 0;
        }

        // Disable all wire balls
        foreach (var wireBall in wireBalls)
        {
            if (wireBall != null)
                wireBall.SetActive(false);
        }
        PointLight.SetActive(false);

        Debug.Log("Environment reset.");
    }

    private void ResumeEnvironment()
    {
         FindObjectOfType<VoltmeterDrag>().valueTextVolatageInCalculation.text =  FindObjectOfType<VoltmeterDrag>().currentValue.ToString("F1");
        FindObjectOfType<VoltmeterDrag>().valueTextVolatageInout.text = FindObjectOfType<VoltmeterDrag>().currentValue.ToString("F1");
         FindObjectOfType<WireBallAniimation>().IsKeyOn = true;
        // Parse values from the respective objects
        float voltage = ParseStringToFloat(FindObjectOfType<CellManager>().voltagetxt.text);
        float resistance = ParseStringToFloat(FindObjectOfType<VoltmeterDrag>().valueTextVolatageInCalculation.text);
        float current = ParseStringToFloat(FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text);

        // Adjust ammeter needle based on current value
        if (ammeterNeedle != null)
        {
            float needleAngle = Mathf.Lerp(-18f, 54f, current / 7.5f); // Map current to needle angle
            ammeterNeedle.localEulerAngles = new Vector3(ammeterNeedle.localEulerAngles.x, needleAngle, ammeterNeedle.localEulerAngles.z);
        }

        // Adjust bulb intensity based on current value
        if (bulb != null)
        {
            //bulb.intensity = current / 7.5f; // Assuming intensity is proportional to current
            
        }

        // Enable all wire balls
        foreach (var wireBall in wireBalls)
        {
            if (wireBall != null)
                wireBall.SetActive(true);
        }
         PointLight.SetActive(true);


        Debug.Log("Environment resumed.");
    }

    private float ParseStringToFloat(string value)
    {
        if (float.TryParse(value, out float result))
        {
            return result;
        }
        else
        {
            Debug.LogError($"Failed to parse value: {value}");
            return 0f; // Default to 0 if parsing fails
        }
    }}
