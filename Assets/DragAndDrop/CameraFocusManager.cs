
//using UnityEngine;
//using System.Collections;

//public class CameraFocusManager : MonoBehaviour
//{
//    // Speed for smooth camera movement
//    [SerializeField] private float smoothSpeed = 5f;
//    // Offset from the target position (e.g., above and behind)
//    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);

//    // Speed for smooth camera rotation
//    [SerializeField] private float rotationSpeed = 2f;
//    // Optional offset for the look-at point
//    [SerializeField] private Vector3 lookAtOffset = Vector3.zero;

//    public GameObject ParentDrag;

//    // Initial camera position and rotation
//    // private Vector3 initialPosition;


//    // Targets for position and look-at
//    private Transform positionTarget; // Platform
//    private Transform lookAtTarget;   // Bottle (child)

//    // Coroutine for ongoing focus operation
//    public Coroutine focusCoroutine;
//    public static CameraFocusManager Instance;

//    private void Awake()
//    {
//        Instance = this;
//    }

//    void Start()
//    {
//        // Store initial position and rotation

//    }

//    /// <summary>
//    /// Focuses the camera on the target, positioning relative to the target
//    /// and looking at its child (e.g., the bottle).
//    /// </summary>
//    public void FocusOnChild(Transform target)
//    {
//        if (target == null)
//        {
//            Debug.LogWarning("Target is null in CameraController.FocusOnChild!");
//            return;
//        }

//        // Stop any existing focus coroutine
//        if (focusCoroutine != null)
//        {
//            StopCoroutine(focusCoroutine);
//        }

//        // Set position target (platform) and look-at target (bottle)
//        positionTarget = target;
//        lookAtTarget = target.GetChild(0) ?? target; // Use child if available, else target

//        // Start smooth focus coroutine
//        focusCoroutine = StartCoroutine(SmoothFocusOnTarget());
//    }

//    /// <summary>
//    /// Smoothly moves the camera to the desired position relative to the target
//    /// and rotates to look at the child.
//    /// </summary>
//    private IEnumerator SmoothFocusOnTarget()
//    {
//        while (true)
//        {
//            // Check if targets are still valid
//            if (positionTarget == null || lookAtTarget == null)
//            {
//                break;
//            }

//            // Calculate desired position (relative to platform)
//            Vector3 desiredPosition = positionTarget.position + offset;
//            // Smoothly move to desired position
//            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
//            transform.position = smoothedPosition;

//            // Calculate look-at point (child position)
//            Vector3 lookAtPoint = lookAtTarget.position + lookAtOffset;
//            // Calculate target rotation to look at the child
//            Quaternion targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
//            // Smoothly rotate to target rotation
//            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

//            // Optional: stop when close enough to desired position and rotation
//            if (Vector3.Distance(transform.position, desiredPosition) < 0.01f &&
//                Quaternion.Angle(transform.rotation, targetRotation) < 1f)
//            {
//                break;
//            }

//            yield return null;
//        }
//        focusCoroutine = null;
//    }
//    public Vector3 initialPos;
//    public Quaternion initialRot;
//    public Camera mainCamera;
//    /// <summary>
//    /// Resets the camera to its initial position and rotation.
//    /// </summary>
//    public void ResetCamera()
//    {
//        // Stop any ongoing focus coroutine
//        if (focusCoroutine != null)
//        {
//            StopCoroutine(focusCoroutine);
//            focusCoroutine = null;
//        }
//        ParentDrag.SetActive(false);
//        foreach (var item in FindObjectOfType<Menu_Heating>().targetImageItem)
//        {
//            item.transform.localScale = item.transform.localScale ;
//        }
//        FindObjectOfType<CameraFocusManager>().enabled = false;
//        //CameraController_LOR.instance.enabled = true;

//        Ykt_CameraMovement.Instance.enabled = true;
//        Ykt_CameraMovement.Instance.ResetToDefault();
//        // Reset to initial position and rotation
//       // CameraController_LOR.instance.ResetFocus();
//        Ykt_CameraMovement.Instance.enabled = true;
//       // CameraController_LOR.instance.enabled = true;
//        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
//        AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();
//        //mainCamera.transform.position = initialPos;
//        //mainCamera.transform.rotation = initialRot;
//        Ykt_CameraMovement.Instance.ResetToDefault();
//        // Clear targets
//        positionTarget = null;
//        lookAtTarget = null;



//    }
//}


using UnityEngine;
using System.Collections;
using System.Collections.Generic; // For List or Dictionary

public class CameraFocusManager : MonoBehaviour
{
    // Speed for smooth camera movement
    [SerializeField] private float defaultSmoothSpeed = 5f;
    // Default offset from the target position (e.g., above and behind)
    [SerializeField] private Vector3 defaultOffset = new Vector3(0, 5, -10);
    // Speed for smooth camera rotation
    [SerializeField] private float defaultRotationSpeed = 2f;
    // Default offset for the look-at point
    [SerializeField] private Vector3 defaultLookAtOffset = Vector3.zero;

    // Struct to hold tag-specific camera settings
    [System.Serializable]
    public struct TagCameraSettings
    {
        public string tag; // The tag of the target (e.g., "t1")
        public Vector3 positionOffset; // Position offset for this tag
        public Vector3 lookAtOffset; // Look-at offset for this tag
        public float smoothSpeed; // Smooth speed for this tag
        public float rotationSpeed; // Rotation speed for this tag
    }

    // List of tag-specific settings, editable in the Inspector
    [SerializeField] private List<TagCameraSettings> tagSpecificSettings = new List<TagCameraSettings>();

    public GameObject ParentDrag;
    public Vector3 initialPos;
    public Quaternion initialRot;
    public Camera mainCamera;

    // Targets for position and look-at
    private Transform positionTarget; // Platform
    private Transform lookAtTarget;   // Bottle (child)
    public  Coroutine focusCoroutine;
    public static CameraFocusManager Instance;

    // Current settings to use in the coroutine
    private Vector3 currentPositionOffset;
    private Vector3 currentLookAtOffset;
    private float currentSmoothSpeed;
    private float currentRotationSpeed;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Optionally initialize initialPos and initialRot here if needed
        // initialPos = transform.position;
        // initialRot = transform.rotation;
    }

    /// <summary>
    /// Focuses the camera on the target, positioning relative to the target
    /// and looking at its child, using tag-specific settings if available.
    /// </summary>
    public void FocusOnChild(Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning("Target is null in CameraController.FocusOnChild!");
            return;
        }

        // Stop any existing focus coroutine
        if (focusCoroutine != null)
        {
            StopCoroutine(focusCoroutine);
        }

        // Set position target (platform) and look-at target (bottle)
        positionTarget = target;
        lookAtTarget = target.GetChild(0) ?? target; // Use child if available, else target

        // Set camera settings based on the target's tag
        SetCameraSettingsForTag(target.tag);

        // Start smooth focus coroutine
        focusCoroutine = StartCoroutine(SmoothFocusOnTarget());
    }

    /// <summary>
    /// Sets camera settings (position offset, look-at offset, speeds) based on the target's tag.
    /// </summary>
    private void SetCameraSettingsForTag(string targetTag)
    {
        // Look for tag-specific settings
        TagCameraSettings? settings = tagSpecificSettings.Find(s => s.tag == targetTag);

        if (settings.HasValue)
        {
            // Use tag-specific settings
            currentPositionOffset = settings.Value.positionOffset;
            currentLookAtOffset = settings.Value.lookAtOffset;
            currentSmoothSpeed = settings.Value.smoothSpeed;
            currentRotationSpeed = settings.Value.rotationSpeed;
        }
        else
        {
            // Fall back to default settings
            currentPositionOffset = defaultOffset;
            currentLookAtOffset = defaultLookAtOffset;
            currentSmoothSpeed = defaultSmoothSpeed;
            currentRotationSpeed = defaultRotationSpeed;
            Debug.LogWarning($"No specific camera settings found for tag '{targetTag}'. Using default settings.");
        }
    }

    /// <summary>
    /// Smoothly moves the camera to the desired position relative to the target
    /// and rotates to look at the child, using current settings.
    /// </summary>
    private IEnumerator SmoothFocusOnTarget()
    {
        while (true)
        {
            // Check if targets are still valid
            if (positionTarget == null || lookAtTarget == null)
            {
                break;
            }

            // Calculate desired position (relative to platform)
            Vector3 desiredPosition = positionTarget.position + currentPositionOffset;
            // Smoothly move to desired position
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, currentSmoothSpeed * Time.deltaTime);
            transform.position = smoothedPosition;

            // Calculate look-at point (child position)
            Vector3 lookAtPoint = lookAtTarget.position + currentLookAtOffset;
            // Calculate target rotation to look at the child
            Quaternion targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
            // Smoothly rotate to target rotation
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, currentRotationSpeed * Time.deltaTime);

            // Optional: stop when close enough to desired position and rotation
            if (Vector3.Distance(transform.position, desiredPosition) < 0.01f &&
                Quaternion.Angle(transform.rotation, targetRotation) < 1f)
            {
                break;
            }

            yield return null;
        }
        focusCoroutine = null;
    }

    /// <summary>
    /// Resets the camera to its initial position and rotation.
    /// </summary>
    public void ResetCamera()
    {
        // Stop any ongoing focus coroutine
        if (focusCoroutine != null)
        {
            StopCoroutine(focusCoroutine);
            focusCoroutine = null;
        }

        ParentDrag.SetActive(false);
        foreach (var item in FindObjectOfType<Menu_AMD>().targetImageItem)
        {
            item.transform.localScale = item.transform.localScale;
        }
        FindObjectOfType<CameraFocusManager>().enabled = false;
        Ykt_CameraMovement.Instance.enabled = true;
        Ykt_CameraMovement.Instance.ResetToDefault();
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        //AudioManager.instance.StopAudioToBePlayedFromLanguageChange1();

        // Reset to initial position and rotation
        // mainCamera.transform.position = initialPos;
        // mainCamera.transform.rotation = initialRot;
        Ykt_CameraMovement.Instance.ResetToDefault();
        Ykt_CameraMovement.Instance.isUIClicked = false;
        Ykt_CameraMovement.Instance.isfreezeCamera = false;
        Ykt_CameraMovement.Instance.stopOrbit = false;

        // Clear targets
        positionTarget = null;
        lookAtTarget = null;
    }
}