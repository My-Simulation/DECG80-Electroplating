using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    private Transform mainCamera;
    public bool isArrow;
    public bool isInverse;
    public bool isRightInverse;
    public bool isLabel;
    public float oscillationAmplitude = 1f;      // Amplitude for position oscillation
    public float oscillationSpeed = 5f;          // Speed for position oscillation
    private float initialXPosition;
    public bool isMicroorganisms;

    // New variables for size control
    public bool maintainConstantSize = false;    // Toggle for constant size feature
    public float referenceDistance = 5f;         // Reference distance for scaling
    public float minDistance = 2f;              // Minimum distance before dynamic scaling
    private Vector3 initialScale;                // Store original scale

    // New variables for rotation control
    public bool enableRotation = false;          // Toggle rotation for non-microorganisms
    public Vector3 rotationAxis = Vector3.up;    // Default rotation axis (Y-axis)
    public float rotationSpeed = 90f;            // Degrees per second
    public float microOscillationAmplitude = 0.5f; // Vertical oscillation amplitude for microorganisms
    public float microOscillationSpeed = 2f;     // Vertical oscillation speed for microorganisms

    private Vector3 initialLocalPosition;        // Store initial local position for microorganisms
    public float SizeMultiplier = 0.25f;
    void Start()
    {
        mainCamera = Camera.main?.transform;
        initialXPosition = transform.localPosition.x;
        initialScale = transform.localScale;     // Store the initial scale
        initialLocalPosition = transform.localPosition; // Store initial position for microorganisms
    }

    void Update()
    {
        if (mainCamera == null) return;

        if (isMicroorganisms)
        {
            // Oscillate vertically (up and down) for microorganisms
            float verticalOscillation = Mathf.Sin(Time.time * microOscillationSpeed) * microOscillationAmplitude;
            transform.localPosition = initialLocalPosition + new Vector3(0f, verticalOscillation, 0f);

            // Rotate around the selected axis
            transform.Rotate(rotationAxis.normalized * rotationSpeed * Time.deltaTime, Space.Self);
        }
        else
        {
            if(!isArrow)
            {
            // Handle rotation based on existing conditions
            if (isLabel)
            {
                Vector3 lookPos = new Vector3(mainCamera.position.x, transform.position.y, mainCamera.position.z);
                transform.LookAt(lookPos);
            }
            else if (!isInverse)
            {
                transform.LookAt(mainCamera);
                transform.rotation = Quaternion.LookRotation(-1*mainCamera.forward);
            }
            else
            {
                Vector3 direction = transform.position - mainCamera.position;
                transform.rotation = Quaternion.LookRotation(direction);
            }

            // Add optional rotation for other conditions
            if (enableRotation)
            {
                transform.Rotate(rotationAxis.normalized * rotationSpeed * Time.deltaTime, Space.Self);
            }

            // Handle scale based on distance
            if (maintainConstantSize)
            {
                float distance = Vector3.Distance(transform.position, mainCamera.position);

                // If beyond minimum distance, maintain constant apparent size
                if (distance > minDistance)
                {
                    float scaleFactor = distance / referenceDistance;
                    transform.localScale = initialScale * scaleFactor * SizeMultiplier;
                }
                // If within minimum distance, scale dynamically down to initial size
                else
                {
                    float t = (distance - minDistance) / (referenceDistance - minDistance);
                    float scaleFactor = Mathf.Lerp(1f, referenceDistance / minDistance, t);
                    transform.localScale = initialScale * scaleFactor * SizeMultiplier;
                }
            }
            else
            {
                // Reset to initial scale when feature is disabled
                transform.localScale = initialScale;
            }}

            // Oscillation effect for arrows (applied after scaling)
            if (isArrow)
            {
                float oscillation = Mathf.Sin(Time.time * oscillationSpeed) * oscillationAmplitude;
                transform.localPosition = new Vector3(initialXPosition , transform.localPosition.y+ oscillation, transform.localPosition.z);
            }
        }
    }
}