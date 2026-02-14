using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController_AMD : MonoBehaviour
{
    [Header("Singleton")]
    [Tooltip("Static reference to the single instance of this script for global access.")]
    public static CameraController_AMD instance;

    private void Awake()
    {
        instance = this;
    }

    [Header("Camera Targets")]
    [Tooltip("The parent object the camera orbits around when not focused on a child.")]
    public Transform model;

    [Tooltip("The current child object the camera is focusing on (nullable).")]
    public Transform focusedObject;

    [Header("Rotation Settings")]
    [Tooltip("Speed of camera rotation based on mouse input.")]
    public float rotationSpeed = 5f;

    [Header("Zoom Settings")]
    [Tooltip("Speed of camera zoom based on scroll wheel input.")]
    public float zoomSpeed = 2f;

    [Tooltip("Distance to maintain from a focused object during focus transition.")]
    public float focusDistance = 3f;

    [Tooltip("Minimum allowed distance from the target (model or focused object).")]
    public float minDistance = 3f;

    [Tooltip("Maximum allowed distance from the target (model or focused object).")]
    public float maxDistance = 8f;

    [Tooltip("Current distance from the target, constrained between minDistance and maxDistance.")]
    public float currentDistance = 20f;

    [Header("Look-At Settings")]
    [Tooltip("Height offset above the model to look at when not focused.")]
    public float lookAtHeight = 1f;

    [Tooltip("Height offset above the focused object to look at when focused.")]
    public float focusedLookAtHeight = 1f;

    [Header("Focus Settings")]
    [Tooltip("Default elevation angle (in degrees) from the equator when focusing on a child object.")]
    public float defaultFocusAngle = 55;

    [Tooltip("Default elevation angle (in degrees) from the equator when resetting focus to the model (unused if resetPosition is used).")]
    public float defaultResetFocusAngle = 55;

    [Header("Smoothing")]
    [Tooltip("Speed of interpolation for smooth position and rotation transitions.")]
    public float smoothSpeed = 2;

    [Header("Camera State")]
    [Tooltip("Offset vector from the target to the camera position, normalized to maintain distance.")]
    private Vector3 offset;

    [Tooltip("Flag indicating if the camera is transitioning to focus on a child object.")]
    public bool isFocusing = false;

    [Tooltip("Flag indicating if the camera is transitioning back to the reset position.")]
    private bool isResetting = false;

    [Tooltip("Default position to reset the camera to when unfocused, set at Start.")]
    private Vector3 resetPosition;

    [Tooltip("Default rotation to reset the camera to when unfocused, set at Start.")]
    private Quaternion resetRotation;

    [Tooltip("Target position for smooth camera movement.")]
    private Vector3 targetPosition;

    [Tooltip("Target rotation for smooth camera rotation.")]
    private Quaternion targetRotation;

    [Tooltip("Timer to ensure reset transition completes.")]
    private float resetTimer;

    [Header("Object Scaling")]
    [Tooltip("Scale factor applied to the focused object.")]
    [SerializeField] float FocusedScaleFactor = 0.035f;

    [Tooltip("Scale factor applied to unfocused objects.")]
    [SerializeField] float UnfocusedScaleFactor;

    [Header("Testing Mode")]
    [Tooltip("Enables testing mode to adjust game speed.")]
    public bool IsTesting;

    [Tooltip("Multiplier for Time.timeScale when in testing mode.")]
    public float SpeedFactor;

    void Start()
    {
        if (IsTesting)
        {
            Time.timeScale *= SpeedFactor;
        }
        resetPosition = transform.position;
        resetRotation = transform.rotation;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        offset = (transform.position - model.position).normalized * currentDistance;
        targetPosition = resetPosition;
        targetRotation = resetRotation;
        isFocusing = false;
        isResetting = false;
        resetTimer = 0f;
    }

    void Update()
    {
        if (focusedObject == null && !isFocusing && !isResetting && !IsPointerOverUI())
        {
            RotateAroundModel();
        }
        else if (focusedObject != null && !isFocusing && !IsPointerOverUI())
        {
            RotateAroundFocusedObject();
        }

        HandleZoom();
        if (!isFocusing && !isResetting) // Only adjust look-at when not transitioning
        {
            MaintainLookAtHeight();
        }
    }

    void LateUpdate()
    {
        // Cap smoothing to avoid precision issues in WebGL
        float smoothFactor = Mathf.Clamp01(smoothSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothFactor);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothFactor);

        if (isFocusing)
        {
            Vector3 desiredPosition = focusedObject.position + offset.normalized * focusDistance;
            targetPosition = desiredPosition;
            targetRotation = Quaternion.LookRotation(focusedObject.position - transform.position);

            if (Vector3.Distance(transform.position, desiredPosition) < 0.1f) // Tighter threshold for focus
            {
                isFocusing = false;
                currentDistance = Mathf.Clamp(focusDistance, minDistance, maxDistance);
                offset = (transform.position - focusedObject.position).normalized * currentDistance;
            }
        }
        else if (isResetting)
        {
            targetPosition = resetPosition;
            targetRotation = resetRotation;

            resetTimer += Time.deltaTime;
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f || resetTimer > 1f) // Tighter threshold or timeout
            {
                isResetting = false;
                offset = (resetPosition - model.position).normalized * Vector3.Distance(resetPosition, model.position);
                currentDistance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
                resetTimer = 0f;
            }
        }
    }

    void RotateAroundModel()
    {
        if (Input.GetMouseButton(0))
        {
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
            float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;

            // Debug input for WebGL troubleshooting
#if UNITY_WEBGL
            if (horizontal != 0 || vertical != 0)
            {
                //Debug.Log($"WebGL Input - Horizontal: {horizontal}, Vertical: {vertical}");
            }
#endif

            // Apply horizontal rotation around the global up axis
            Quaternion horizontalRotation = Quaternion.AngleAxis(horizontal, Vector3.up);
            offset = horizontalRotation * offset;

            // Calculate the vertical rotation axis
            Vector3 verticalAxis = Vector3.Cross(offset, Vector3.up).normalized;

            if (verticalAxis.sqrMagnitude > 0.01f) // Small threshold to avoid instability
            {
                Quaternion verticalRotation = Quaternion.AngleAxis(-vertical, verticalAxis);
                Vector3 newOffset = verticalRotation * offset;

                // Ensure the camera stays in the upper hemisphere with a softer clamp
                Vector3 direction = newOffset.normalized;
                float minAngle = 5f; // Minimum angle above the equator
                float maxAngle = 85f; // Maximum angle to avoid zenith lock (adjust as needed)
                float currentAngle = Mathf.Asin(direction.y) * Mathf.Rad2Deg;

                if (currentAngle < minAngle)
                {
                    float clampedY = Mathf.Sin(minAngle * Mathf.Deg2Rad);
                    float planarMagnitude = Mathf.Sqrt(1 - clampedY * clampedY);
                    direction.y = clampedY;
                    direction.x *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    direction.z *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    newOffset = direction * currentDistance;
                }
                else if (currentAngle > maxAngle) // Prevent locking at the top
                {
                    float clampedY = Mathf.Sin(maxAngle * Mathf.Deg2Rad);
                    float planarMagnitude = Mathf.Sqrt(1 - clampedY * clampedY);
                    direction.y = clampedY;
                    direction.x *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    direction.z *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    newOffset = direction * currentDistance;
                }

                offset = newOffset.normalized * currentDistance;
            }
            else
            {
                // Fallback: Apply small horizontal-only adjustment when near zenith
                offset = Quaternion.AngleAxis(horizontal * 0.1f, Vector3.up) * offset;
            }

            targetPosition = model.position + offset;
            targetRotation = Quaternion.LookRotation(model.position - targetPosition);
        }
    }

    void RotateAroundFocusedObject()
    {
        if (Input.GetMouseButton(0))
        {
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
            float vertical = Input.GetAxis("Mouse Y") * rotationSpeed;

            // Debug input for WebGL troubleshooting
#if UNITY_WEBGL
            if (horizontal != 0 || vertical != 0)
            {
                //Debug.Log($"WebGL Input - Horizontal: {horizontal}, Vertical: {vertical}");
            }
#endif

            Quaternion horizontalRotation = Quaternion.AngleAxis(horizontal, Vector3.up);
            offset = horizontalRotation * offset;

            Vector3 verticalAxis = Vector3.Cross(offset, Vector3.up).normalized;

            if (verticalAxis.sqrMagnitude > 0.01f)
            {
                Quaternion verticalRotation = Quaternion.AngleAxis(-vertical, verticalAxis);
                Vector3 newOffset = verticalRotation * offset;

                Vector3 direction = newOffset.normalized;
                float minAngle = 5f;
                float maxAngle = 85f;
                float currentAngle = Mathf.Asin(direction.y) * Mathf.Rad2Deg;

                if (currentAngle < minAngle)
                {
                    float clampedY = Mathf.Sin(minAngle * Mathf.Deg2Rad);
                    float planarMagnitude = Mathf.Sqrt(1 - clampedY * clampedY);
                    direction.y = clampedY;
                    direction.x *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    direction.z *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    newOffset = direction * currentDistance;
                }
                else if (currentAngle > maxAngle)
                {
                    float clampedY = Mathf.Sin(maxAngle * Mathf.Deg2Rad);
                    float planarMagnitude = Mathf.Sqrt(1 - clampedY * clampedY);
                    direction.y = clampedY;
                    direction.x *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    direction.z *= planarMagnitude / Mathf.Sqrt(direction.x * direction.x + direction.z * direction.z);
                    newOffset = direction * currentDistance;
                }

                offset = newOffset.normalized * currentDistance;
            }
            else
            {
                // Fallback: Apply small horizontal-only adjustment when near zenith
                offset = Quaternion.AngleAxis(horizontal * 0.1f, Vector3.up) * offset;
            }

            targetPosition = focusedObject.position + offset;
            targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
        }
    }

    void HandleZoom()
    {
        if (STATIC.FindObjectByName("EssentialButtonsPanel").activeInHierarchy) return;
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentDistance -= scroll * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

            Transform target = focusedObject != null ? focusedObject : model;
            offset = offset.normalized * currentDistance;
            targetPosition = target.position + offset;
        }
    }

    public void CustomZoomOut(float amount)
    {
        currentDistance += amount;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        offset = offset.normalized * currentDistance;
        targetPosition = (focusedObject != null ? focusedObject.position : model.position) + offset;
    }

    private void MaintainLookAtHeight()
    {
        Transform target = focusedObject != null ? focusedObject : model;
        float height = focusedObject != null ? focusedLookAtHeight : lookAtHeight;
        Vector3 targetPoint = target.position + Vector3.up * height;
        targetRotation = Quaternion.LookRotation(targetPoint - targetPosition);
    }

    public void FocusOnChild(Transform child)
    {
        if (focusedObject == child)
        {
            ResetFocus();
        }
        else
        {
            focusedObject = child;

            // Calculate the direction aligned with the object's local +X (to look at -X, the front)
            float angleRad = defaultFocusAngle * Mathf.Deg2Rad;
            // Define direction in the object's local XY plane: elevate by angle, along +X
            Vector3 localDirection = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0).normalized;
            // Transform direction to world space, using the child's rotation
            Vector3 defaultDirection = child.TransformDirection(localDirection);
            offset = defaultDirection * focusDistance;
            targetPosition = focusedObject.position + offset;
            targetRotation = Quaternion.LookRotation(focusedObject.position - targetPosition);
            isFocusing = true;
            isResetting = false;

            ResetScale();
            child.transform.localScale = Vector3.one * FocusedScaleFactor;
        }
    }

    void ResetScale()
    {
        Focus[] focusObjects = GameObject.FindObjectsByType<Focus>(FindObjectsSortMode.None);
        foreach (var focus in focusObjects)
        {
            focus.gameObject.transform.localScale = Vector3.one * UnfocusedScaleFactor;
        }
    }

    public void ResetFocus()
    {
        focusedObject = null;
        targetPosition = resetPosition;
        targetRotation = resetRotation;
        offset = (resetPosition - model.position).normalized * Vector3.Distance(resetPosition, model.position);
        currentDistance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
        isFocusing = false;
        isResetting = true;
        resetTimer = 0f;

        ResetScale();
    }

    bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
