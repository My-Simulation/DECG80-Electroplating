using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Thermometer : MonoBehaviour
{
    [SerializeField] GameObject BlackContainerTemperatureLabel;
    [SerializeField] GameObject GlassContainerTemperatureLabel;

    [SerializeField] TMP_Text BlackContainerTemperatureText;
    [SerializeField] TMP_Text GlassContainerTemperatureText;

    #region Measure Dark Containers Temperature
    [SerializeField] Vector3 _initialPos_Dark;
    [SerializeField] Vector3 _finalPos_Dark;
    [SerializeField] float _waitTime;
    [SerializeField] GameObject ClockNeedle;

    private float currentTemperature = 0f; // Field to store and update the current temperature

    private void OnEnable()
    {
        _material = new Material(GetComponent<MeshRenderer>().material);
        _material.SetFloat("_HeatProgress", 0.03f);
        _material.SetVector("_HeatDirection", new Vector4(1,1,0,0)); // Set the material's heat progress
        GetComponent<MeshRenderer>().material = _material;
    }
    public float floatTestValue;
    public Vector4 Vector4Test;
    private void Update()
    {
        _material.SetFloat("_HeatProgress", floatTestValue);
        _material.SetVector("_HeatDirection", Vector4Test); // Set the material's heat progress
    }

    public void MeasureDarkContainersTemperature(System.Action callback)
    {
        StartCoroutine(MeasureTemperatureRoutine(callback));
    }

    private IEnumerator MeasureTemperatureRoutine(System.Action callback)
    {
        Vector3 startPos = transform.localPosition;

        // Move from initial local position to final local position
        float elapsedTime = 0f;
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, _finalPos_Dark, elapsedTime);
            yield return null;
        }
        transform.localPosition = _finalPos_Dark;

        // Generate the random temperature before rotating the clock needle
        float _currentTemperature = 68.9f; // Random temperature between 50 and 70 for dark container

        // Stay at the final local position for _waitTime seconds, updating clock needle and temperature
        float t = 0f;
        while (t < _waitTime)
        {
            t += Time.deltaTime;
            float progress = t / _waitTime;

            // Smoothly interpolate currentTemperature from 0 to the final value
            currentTemperature = Mathf.Lerp(0f, _currentTemperature, progress);
            UpdateTemperatureProgress();
            yield return null;
        }

        // Set the final temperature on the label
        BlackContainerTemperatureLabel.SetActive(true);
        if (BlackContainerTemperatureText != null)
        {
            BlackContainerTemperatureText.text = $"{currentTemperature:F1}°C"; // Display with 1 decimal place
        }
        else
        {
            Debug.LogError("BlackContainerTemperatureText is not assigned!");
        }

        // Move back to initial local position
        elapsedTime = 0f;
        startPos = transform.localPosition;
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, _initialPos_Dark, elapsedTime);
            yield return null;
        }
        transform.localPosition = _initialPos_Dark;
        callback.Invoke();
    }
    #endregion

    #region Measure Glass Containers Temperature
    [SerializeField] Vector3 _initialPos_Glass;
    [SerializeField] Vector3 _finalPos_Glass;

    public void MeasureGlassContainersTemperature(System.Action callback)
    {
        StartCoroutine(MeasureTemperatureRoutine2(callback));
    }

    private IEnumerator MeasureTemperatureRoutine2(System.Action callback)
    {
        Vector3 startPos = transform.localPosition;

        // Move from initial local position to final local position
        float elapsedTime = 0f;
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, _finalPos_Glass, elapsedTime);
            yield return null;
        }
        transform.localPosition = _finalPos_Glass;

        // Generate the random temperature before rotating the clock needle
        float _currentTemperature = 38.7f; // Random temperature between 30 and 50 for glass container

        // Stay at the final local position for _waitTime seconds, updating clock needle and temperature
        float t = 0f;
        while (t < _waitTime)
        {
            t += Time.deltaTime;
            float progress = t / _waitTime; // Progress from 0 to 1 over _waitTime
            // Smoothly interpolate currentTemperature from 0 to the final value
            currentTemperature = Mathf.Lerp(0f, _currentTemperature, progress);
            UpdateTemperatureProgress();
            yield return null;
        }

        // Set the final temperature on the label
        GlassContainerTemperatureLabel.SetActive(true);
        if (GlassContainerTemperatureText != null)
        {
            GlassContainerTemperatureText.text = $"{currentTemperature:F1}°C"; // Display with 1 decimal place
        }
        else
        {
            Debug.LogError("GlassContainerTemperatureText is not assigned!");
        }

        // Move back to initial local position
        elapsedTime = 0f;
        startPos = transform.localPosition;
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, _initialPos_Glass, elapsedTime);
            yield return null;
        }
        transform.localPosition = _initialPos_Glass;
        callback.Invoke();
    }

    public void ResetThermometer()
    {
        BlackContainerTemperatureLabel.SetActive(false);
        GlassContainerTemperatureLabel.SetActive(false);
        ClockNeedle.transform.localRotation = Quaternion.Euler(0f, 0f, 0f); // Reset clock needle to 0 degrees
        currentTemperature = 0f; // Reset current temperature
    }
    #endregion

    #region Materials Adjustment
    [SerializeField] Material _material;

    public void UpdateTemperatureProgress()
    {
        float normalisedTemp = currentTemperature / 100f;
        // Normalize the current temperature to a progress value (0 to 1) based on a reasonable range (e.g., 0 to 100°C)
        float normalizedProgress = Mathf.Clamp01(1-normalisedTemp); // Scale 0-100°C to 0-1
        _material.SetFloat("_HeatProgress", normalizedProgress); // Set the material's heat progress
    }
    #endregion
}