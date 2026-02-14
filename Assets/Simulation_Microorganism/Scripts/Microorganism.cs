using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Microorganism : MonoBehaviour
{
    public Vector3 initialLocalPosition;
    public float distanceFromCamera = 1f;
    public float targetSize;
    public float duration;
    public Camera MainCam;
    bool isWorking;
    public UnityEvent onClickEvent;

    private Transform camTransform;
    private Vector3 targetPosition;
    private float trackingSpeed = 10f; // Adjust this for smoother/faster tracking

    private void Start()
    {
        MainCam = Camera.main;
        camTransform = MainCam.transform;
    }

    private void LateUpdate() // Changed to LateUpdate for smoother camera following
    {
        if (isWorking)
        {
            // Calculate desired position
            Vector3 desiredPosition = camTransform.position + (camTransform.forward * distanceFromCamera);

            // Smoothly interpolate to the desired position
            targetPosition = Vector3.Lerp(targetPosition, desiredPosition, Time.deltaTime * trackingSpeed);
            transform.position = targetPosition;
        }
    }
    public void Reset()
    {
        isWorking = false;
        LeanTween.cancel(gameObject);
        transform.localPosition = initialLocalPosition;
        transform.localScale = Vector3.zero;
    }

    public void MoveAndScale()
    {
        isWorking = true;
        // Set initial state
        transform.localPosition = initialLocalPosition;
        transform.localScale = Vector3.zero;

        // Calculate initial target position
        targetPosition = camTransform.position + (camTransform.forward * distanceFromCamera);

        // Move to initial target position with LeanTween
        LeanTween.move(gameObject, targetPosition, duration)
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnComplete(() =>
            {
                // After reaching position, let LateUpdate handle tracking
                LeanTween.delayedCall(gameObject, 3f, () =>
                {
                    // Cancel any ongoing position tweens
                    LeanTween.cancel(gameObject, false);

                    // Return to initial position
                    LeanTween.moveLocal(gameObject, initialLocalPosition, duration)
                        .setEase(LeanTweenType.easeInOutQuad);

                    // Return to zero scale
                    LeanTween.scale(gameObject, Vector3.zero, duration)
                        .setEase(LeanTweenType.easeInOutQuad)
                        .setOnComplete(() =>
                        {
                            onClickEvent.Invoke();
                            isWorking = false;
                        });
                });
            });

        // Scale to target size
        LeanTween.scale(gameObject, Vector3.one * targetSize, duration)
            .setEase(LeanTweenType.easeInOutQuad);
    }
}