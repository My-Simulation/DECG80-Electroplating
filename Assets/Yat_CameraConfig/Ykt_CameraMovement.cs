using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class Ykt_CameraMovement : MonoBehaviour
{
    public static Ykt_CameraMovement Instance;

   
    [Space, SerializeField] Transform target;

    [SerializeField]private YatOrbitAngleConfig defaultAngleOrbitConfig;
    [Space]
    [SerializeField] private float zoomValue = 7;
    [SerializeField] private float horizontalValue = 0.0f;
    [SerializeField] private float verticalValue = 0.0f;
    [SerializeField] private Vector3 desiredPanValue = Vector3.zero;

    private Quaternion currentRotation;
    private Quaternion desiredRotation;
    private Quaternion rotation;
    private Vector3 position;
    private Vector3 targetPosition;
    private float rotationSensitivity = 0.75f;
    public bool isUIClicked = false;


    [Header("Set Zoom value and Rotation value And Paning speed")]
    [SerializeField] private float zoomDampening = 4f;
    private float zoomDampeningSmoothValue = 4f;
    [SerializeField] private float rotationDampening=1f;
    private float rotationDampeningSmoothValue;
    [SerializeField] private float panDampening = 8f;
    private float panDampeningSmooth;

    [Header("Set zoom value limits")]
    [SerializeField] private float zoomRate = 2f;
    [SerializeField] private float minZoomValue = 3f;
    [SerializeField] private float maxZoomValue = 13f;

    [Header("Set Horizontal rotation value limits")]
    [SerializeField] private bool isUseHorizontalRotationLimit = false;
    [SerializeField] private float minHorizontalValue = 0;
    [SerializeField] private float maxHorizontalValue = 0;


    [Header("Set Vertical rotation value limits")]
    [SerializeField] private bool useVarticalRotationLimit = true;
    [SerializeField] private float minVerticalValue = -80;
    [SerializeField] private float maxVerticalValue = 80;

    private float currentDistance;
    private Vector3 panValue;
    public bool stopOrbit = false;
    public bool isfreezeCamera = false;

    private Transform holdOldTranform;
    public Transform Target { get => target; set => target = value; }
    public float ZoomValue => zoomValue;
    public float HorizontalValue => horizontalValue;
    public float VerticalValue => verticalValue;
    public Vector3 DesiredPanValue => desiredPanValue;

    private bool skipMouseFrame = false;


    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            skipMouseFrame = true;
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    private void Start()
    {
        holdOldTranform = target;
        UpdateOrbitValue(defaultAngleOrbitConfig, false);
        //SetDefaultConfig(defaultAngleOrbitConfig);

        currentDistance = zoomValue;
    }

    public void SetHorizontalLimitValues(bool useHorizontalLimit, float minValue, float maxValue)
    {
        isUseHorizontalRotationLimit = useHorizontalLimit;
        minHorizontalValue = minValue;
        maxHorizontalValue = maxValue;
    }
    public void SetVarticalLimitValues(bool useVarticaltalLimit, float minValue, float maxValue)
    {
        useVarticalRotationLimit = useVarticaltalLimit;
        minVerticalValue = minValue;
        maxVerticalValue = maxValue;
    }

    public void SetDistance(float distance)
    {
        zoomValue = distance;
    }

    public void SetDistanceLimit(float minZoom, float maxZoom, float zoomRate)
    {
        minZoomValue = minZoom;
        maxZoomValue = maxZoom;
        this.zoomRate = zoomRate;
    }

    public void SetZoomDampening(float zoomDampening)
    {
        this.zoomDampening = zoomDampening;
    }

    public void SetRotation(float hValue, float vValue)
    {
        this.horizontalValue = hValue;
        this.verticalValue = vValue;
    }

    public void SetRotationH(float vValue)
    {
        this.verticalValue = vValue;
    }

    public void SetRotationV(float hValue)
    {
        this.horizontalValue = hValue;
    }

    public void SetRotationDampening(float rotationDampening)
    {
        this.rotationDampening = rotationDampening;
    }

    public void SetPanning(Vector3 pan)
    {
        desiredPanValue = pan;
    }
    public void SetPanDampening(float panDampening)
    {
        this.panDampening = panDampening;
    }

    public void SetPanValue(Vector3 panValue)
    {
        this.desiredPanValue = panValue * -1;
    }

    public void SetNewAngleAndTarget(YatOrbitAngleConfig angleConfig, Transform target = null)
    {

        if (target != null)
        {
            //SetPanning(target.position * -1);
            this.target = target;
        }

        isUseHorizontalRotationLimit = angleConfig.IsUseHorizontalLimit;
        minHorizontalValue = angleConfig.MinHorizontalValue;
        maxHorizontalValue = angleConfig.MaxHorizontalValue;

        useVarticalRotationLimit = angleConfig.UseVLimit;
        minVerticalValue = angleConfig.MinVerticalValue;
        maxVerticalValue = angleConfig.MaxVerticalValue;

        minZoomValue = angleConfig.MinZoom;
        maxZoomValue = angleConfig.MaxZoom;
        //zoomRate = angleConfig.ZoomRate;

        desiredPanValue = angleConfig.DesiredPanValue;
        rotationDampeningSmoothValue = 0f;
        zoomDampeningSmoothValue = 0f;

        zoomValue = angleConfig.ZoomValue;
        horizontalValue = angleConfig.HorizontalValue;
        verticalValue = angleConfig.VerticalValue;

        //zoomDampening = angleConfig.ZoomDampening;
        //rotationDampening = angleConfig.RotationDampening;
        //panDampening = angleConfig.PanDampening;
        //BuccalActivityManager.instance.ResetScale();
        //target.transform.localScale = Vector3.one * 0.035f;
    }
    
    private void SetDefaultConfig(YatOrbitAngleConfig angleConfig)
    {

        //if (target != null)
        //{
        //    SetPanning(target.position * -1);
        //    //this.target = target;
        //}

        angleConfig.IsUseHorizontalLimit = isUseHorizontalRotationLimit;
        angleConfig.MinHorizontalValue = minHorizontalValue;
        angleConfig.MaxHorizontalValue = maxHorizontalValue;

        angleConfig.UseVLimit = useVarticalRotationLimit;
        angleConfig.MinVerticalValue = minVerticalValue;
        angleConfig.MaxVerticalValue = maxVerticalValue;

        angleConfig.MinZoom = minZoomValue;
        angleConfig.MaxZoom = maxZoomValue;
        angleConfig.DesiredPanValue = desiredPanValue;

        angleConfig.ZoomDampening = zoomDampening;
        angleConfig.RotationDampening = rotationDampening;
        angleConfig.ZoomRate = zoomRate;
        angleConfig.PanDampening = panDampening;

        rotationDampeningSmoothValue = 0f;
        zoomDampeningSmoothValue = 0f;

        angleConfig.ZoomValue = zoomValue;
        angleConfig.HorizontalValue = horizontalValue;
        angleConfig.VerticalValue = verticalValue;

    }

    public void UpdateOrbitValue(YatOrbitAngleConfig config, bool isSmooth = false)
    {
        if (Target != null)
        {
            //-----------------------------------Update Value of Zoom Value -----------------------
            if (isSmooth == false)
                currentDistance = zoomValue = config.MaxZoom;

            minZoomValue = config.MinZoom;
            maxZoomValue = config.MaxZoom;
            zoomRate = config.ZoomRate;
            zoomDampening = config.ZoomDampening;

            //-----------------------------------Update Value of Horizontal Rotation -------------------
            isUseHorizontalRotationLimit = config.IsUseHorizontalLimit;
            horizontalValue = config.HorizontalValue;
            minHorizontalValue = config.MinHorizontalValue;
            maxHorizontalValue = config.MaxHorizontalValue;

            //----------------------------------Update Value of Vertical Rotation ----------------------
            useVarticalRotationLimit = config.UseVLimit;
            verticalValue = config.VerticalValue;
            minVerticalValue = config.MinVerticalValue;
            maxVerticalValue = config.MaxVerticalValue;
            rotationDampening = config.RotationDampening;

            if (isSmooth == false)
                transform.rotation = rotation = desiredRotation = Quaternion.Euler(VerticalValue, HorizontalValue, 0);
            else
                desiredRotation = Quaternion.Euler(VerticalValue, HorizontalValue, 0);


            //---------------------------------Update Value of Pan----------------------------------------
            if (isSmooth == false)
                desiredPanValue = panValue = config.DesiredPanValue;
            else
                desiredPanValue = config.DesiredPanValue;

            panDampening = config.PanDampening;
            zoomValue = config.ZoomValue;
        }
    }

    void Update()
    {
        if (isfreezeCamera)
            return;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL

        if (Input.GetMouseButtonUp(0))
        {
            isUIClicked = stopOrbit = false;
        }
#endif
        //if (Input.touchSupported || Application.platform == RuntimePlatform.Android)
        //{
        //    if (Input.touchCount == 0)
        //    {
        //        isUIClicked = stopOrbit = false;
        //    }
        //}

        if (stopOrbit == true || Target == null)
            return;

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            isUIClicked = IsPointerOverUIComponent();
            Debug.Log($"isUIClicked: {isUIClicked}");
        }
        if(FindObjectOfType<Activity_OhmsLaw>() != null)
        {
            if(FindObjectOfType<Activity_OhmsLaw>().isDragging)
            {
                return;
            }
        }
        if (isUIClicked == true)
            return;

        Rotate();
        Zoom();
        Pan();
    }

    private float blockRotationTimer = 0f;
    public float blockRotationTime = 0.5f;
    bool isZooming = false;
    private void Rotate()
    {

        //#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        if (skipMouseFrame)
        {
            skipMouseFrame = false;
            return; // Ignore one frame of mouse input after refocus
        }

        if (blockRotationTimer > 0f)
        {
            blockRotationTimer -= Time.deltaTime;
        }
        else
        {
            isZooming = false;
        }

        if (Input.touchSupported && Input.touchCount > 1)
            return;

        if (Input.GetMouseButton(0))
        {

            bool isWebGL = false;
#if UNITY_WEBGL && !UNITY_EDITOR
                isWebGL = true;
#endif
            if (!isZooming)
            {
                horizontalValue += Input.GetAxis("Mouse X") * (isWebGL ? 1.49f : 4f);
                verticalValue -= Input.GetAxis("Mouse Y") * (isWebGL ? 1.49f : 4f);
            }

            rotationSensitivity = Mathf.Lerp(rotationSensitivity, (isWebGL ? 2f : 5f), Time.deltaTime * rotationSensitivity);

            if (Mathf.Abs(horizontalValue) > 360)
                horizontalValue %= 360;

            if (Mathf.Abs(verticalValue) > 360)
                verticalValue %= 360;


        }

        //#endif
        //if (Input.touchSupported || Application.platform == RuntimePlatform.Android)
        //{
        //    //if touch one finger on Screen and moving Finger on the screen than update rotation of the camera
        //    if (Input.touchCount == 1 && Input.touches[0].phase == TouchPhase.Moved)
        //    {
        //        horizontalValue += Input.touches[0].deltaPosition.x * 0.4f;
        //        verticalValue -= Input.touches[0].deltaPosition.y * 0.4f;

        //        rotationSensitivity = Mathf.Lerp(rotationSensitivity, 2, Time.deltaTime * rotationSensitivity);

        //        if (Mathf.Abs(horizontalValue) > 360)
        //            horizontalValue %= 360;

        //        if (Mathf.Abs(verticalValue) > 360)
        //            verticalValue %= 360;
        //    }
        //}

        //Clamp the Horizontal Value
        if (isUseHorizontalRotationLimit)
            horizontalValue = Mathf.Clamp(HorizontalValue, minHorizontalValue, maxHorizontalValue);

        // Clamp the Vertical Value
        if (useVarticalRotationLimit)
            verticalValue = Mathf.Clamp(VerticalValue, minVerticalValue, maxVerticalValue);

        desiredRotation = Quaternion.Euler(VerticalValue, HorizontalValue, 0);
        currentRotation = transform.rotation;
        rotationDampeningSmoothValue = Mathf.LerpUnclamped(rotationDampeningSmoothValue, rotationDampening, Time.smoothDeltaTime * 2f);
        rotation = Quaternion.Lerp(currentRotation, desiredRotation, Time.smoothDeltaTime * rotationDampeningSmoothValue * rotationSensitivity);
        transform.rotation = rotation;

        //continue rotation even after releasing the finger fro the screen
        if (transform.rotation != desiredRotation)
        {
            rotation = Quaternion.Lerp(transform.rotation, desiredRotation, Time.smoothDeltaTime * rotationDampeningSmoothValue * rotationSensitivity);
            transform.rotation = rotation;
        }

        rotationSensitivity = Mathf.Lerp(rotationSensitivity, 0.75f, Time.deltaTime * rotationSensitivity);
    }

    private void Zoom()
    {
        if (Input.touchSupported || Application.platform == RuntimePlatform.Android)
        {
            if (Input.touchCount == 2)
            {
                isZooming = true;
                blockRotationTimer = blockRotationTime;

                Touch touchZero = Input.GetTouch(0);
                Touch touchOne = Input.GetTouch(1);
                if (touchZero.phase == TouchPhase.Moved || touchOne.phase == TouchPhase.Moved)
                {
                    // Find the position in the previous frame of each touch.
                    Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
                    Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

                    // Calculate distances between touches in current and previous frames.
                    float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
                    float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

                    // Find the difference in the distances between each frame.
                    //float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;
#if UNITY_WEBGL
                    float deltaMagnitudeDiff = touchDeltaMag - prevTouchDeltaMag;
#endif

                    // affect the desired Zoom distance if we pinch
                    if (Mathf.Abs(deltaMagnitudeDiff) < 100.0f)
                        zoomValue += deltaMagnitudeDiff * GetZoomScale() * zoomRate * 2f / 1000f;

                    //zoomValue += deltaMagnitudeDiff * zoomRate / 1000f;



                }
            }
        }

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL

        zoomValue -= Input.GetAxis("Mouse ScrollWheel") * zoomRate;

#endif
        //clamp the zoom Value
        zoomValue = Mathf.Clamp(zoomValue, minZoomValue, maxZoomValue);

        zoomDampeningSmoothValue = Mathf.LerpUnclamped(zoomDampeningSmoothValue, zoomDampening, Time.smoothDeltaTime * 2f);

        // For smoothing of the zoom, lerp distance
        currentDistance = Mathf.Lerp(currentDistance, zoomValue, Time.smoothDeltaTime * zoomDampeningSmoothValue);

    }

    private void Pan()
    {
        // calculate position based on the new currentDistance 
        panDampeningSmooth = Mathf.LerpUnclamped(panDampeningSmooth, panDampening, Time.smoothDeltaTime * 2f);
        panValue = Vector3.Lerp(panValue, DesiredPanValue, Time.smoothDeltaTime * panDampening);
        targetPosition = Vector3.Lerp(targetPosition, target.position, Time.smoothDeltaTime * panDampening);
        position = targetPosition - (rotation * Vector3.forward * currentDistance + panValue);
        //position = targetPosition + (rotation * Vector3.back * currentDistance) + panValue;
        transform.position = position;
    }

    private float GetZoomScale()
    {
        // Prefer actual DPI if available, else use screen height as fallback
        float dpi = Screen.dpi;
        if (dpi <= 0)
            dpi = Screen.height / 6f; // Fallback for WebGL where DPI is unknown

        // Normalize to standard 160 DPI (baseline mobile screen)
        float scale = dpi / 160f;

        // Invert to reduce sensitivity on high-DPI
        return 1f / scale;
    }

    public void ResetToDefault()
    {
        target = holdOldTranform;
        UpdateOrbitValue(defaultAngleOrbitConfig, true);
       // BuccalActivityManager.instance.ResetScale();
    }
    public void ResetToDefault1()
    {
        target = holdOldTranform;
        UpdateOrbitValue(defaultAngleOrbitConfig, false);
        // BuccalActivityManager.instance.ResetScale();
    }

    public void StopOrbit()
    {
        stopOrbit = true;
    }

    private bool IsPointerOverUIComponent()
    {
        //  return IsPointerOverUIElement(GetEventSystemRaycastResults());
        return IsOverUI();
    }

    public void FreezeCamera(bool istrue)
    {
        isfreezeCamera = istrue;
    }
    // bool IsOverUI()
    // {
    //     if (EventSystem.current == null)
    //         return false;

    //     if (Input.touchSupported && Input.touchCount > 0)
    //     {
    //         // For touch
    //         return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
    //     }
    //     else
    //     {
    //         // For mouse (desktop, WebGL)
    //         return EventSystem.current.IsPointerOverGameObject();
    //     }
    // }
    bool IsOverUI()
{
    if (EventSystem.current == null)
        return false;

    // For mouse or single touch
    int pointerId = -1;
    if (Input.touchSupported && Input.touchCount > 0)
    {
        pointerId = Input.GetTouch(0).fingerId;
    }
    else
    {
        pointerId = PointerInputModule.kMouseLeftId; // Usually -1 for mouse
    }

    // Get all raycast results
    List<RaycastResult> results = new List<RaycastResult>();
    EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current)
    {
        position = Input.mousePosition,
        pointerId = pointerId
    }, results);

    // Check each result: ignore if it's on a World Space canvas
    foreach (var result in results)
    {
        Canvas canvas = result.gameObject.GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            // Only block if it's NOT World Space
            if (canvas.renderMode != RenderMode.WorldSpace)
            {
                return true; // Block rotation — this is Screen Space Overlay/Camera UI
            }
            // If it's World Space → ignore, allow camera rotation
        }
    }

    return false; // No blocking (Screen Space) UI hit → allow rotation
}
    private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
    {
        for (int index = 0; index < eventSystemRaysastResults.Count; index++)
        {
            RaycastResult curRaysastResult = eventSystemRaysastResults[index];
            if (curRaysastResult.gameObject.layer == LayerMask.NameToLayer("UI"))
                return true;
        }
        return false;


        //return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(); 
    }

    private List<RaycastResult> GetEventSystemRaycastResults()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> raysastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, raysastResults);
        //foreach (var item in raysastResults)
        //{
        //    Debug.Log($"Yat raycast: {item.gameObject.name}");

        //}
        return raysastResults;
    }
}

