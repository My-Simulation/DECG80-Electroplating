//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;
//using TMPro;

//public class DraggableImage : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
//{
//    private RectTransform rectTransform;
//    private CanvasGroup canvasGroup;
//    private TMP_Text draggableText;
//    private TMP_Text TargetText;
//    private Vector2 originalPosition;
//    private Canvas parentCanvas; // Reference to the Canvas this image belongs to


//    [SerializeField] private Image targetImage; // Assign this in the Inspector
//    [SerializeField] private float dropDistanceThreshold = 50f; // Distance in world units for a valid drop
//    [SerializeField] private ActivityFocus focusScript;
//    [SerializeField] private GameObject[] targetImageItem;
//    [SerializeField] private int correspondingTargetIndex;
//    private bool canDrag;

//    private ActivityFocus activityFocus;

//    void Awake()
//    {
//        // Get required components
//        rectTransform = GetComponent<RectTransform>();
//        activityFocus = GetComponent < ActivityFocus>();
//        canvasGroup = GetComponent<CanvasGroup>();
//        TargetText = GetComponentInChildren<TMP_Text>();
//        draggableText = GetComponentInChildren<TMP_Text>();
//        parentCanvas = GetComponentInParent<Canvas>(); // Get the parent Canvas

//        // Add CanvasGroup if it doesn’t exist
//        if (canvasGroup == null)
//        {
//            canvasGroup = gameObject.AddComponent<CanvasGroup>();
//        }

//        // Validate components
//        if (draggableText == null)
//        {
//            Debug.LogError("DraggableImage requires a child Text component!");
//        }
//        if (targetImage == null)
//        {
//            Debug.LogError("Target Image must be assigned in the Inspector!");
//        }
//        if (parentCanvas == null)
//        {
//            Debug.LogError("DraggableImage must be a child of a Canvas!");
//        }
//        if (focusScript == null)
//        {
//            focusScript = FindObjectOfType<ActivityFocus>();
//            if (focusScript == null) Debug.LogError("Focus script not found!");
//        }

//    }


//    public void OnBeginDrag(PointerEventData eventData)
//    {

//        if (targetImage != null && targetImage.transform.childCount > 1)
//        {

//            Debug.Log("Dragging disabled: Target image already has a dropped text.");
//            return; // Prevent dragging if child count is greater than 1
//        }
//        canDrag = true;
//        FindObjectOfType<Menu_Heating>().isDragButtonOn = true;
//        // Store the original position and allow raycasts to pass through while dragging
//        originalPosition = rectTransform.anchoredPosition;
//        canvasGroup.blocksRaycasts = false;
//    }

//    public void OnDrag(PointerEventData eventData)
//    {

//        // Move the entire image based on mouse movement, adjusted for canvas scale
//        if (parentCanvas != null)
//        {
//            rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
//        }
//    }

//    public void OnEndDrag(PointerEventData eventData)
//    {

//        if (targetImage != null && targetImage.transform.childCount > 1)
//        {
//            rectTransform.anchoredPosition = originalPosition;
//            Debug.Log("Dragging disabled: Target image already has a dropped text.");
//            return; // Prevent dragging if child count is greater than 1
//        }
//        // Re-enable raycasts
//        canvasGroup.blocksRaycasts = true;
//        Vector3 screenSpaceTargetPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, targetImage.transform.position);

//        // Calculate the distance between the dragged object and the target in screen space
//        float distance = Vector3.Distance(transform.position, screenSpaceTargetPosition);
//        Debug.Log($"Distance to target: {distance}");
//        if (activityFocus == null || activityFocus.GetCurrentTargetIndex() != correspondingTargetIndex)
//        {
//            rectTransform.anchoredPosition = originalPosition;
//            Debug.Log($"{gameObject.name}: Cannot drop - corresponds to target {correspondingTargetIndex}, but current target is {activityFocus?.GetCurrentTargetIndex()}");
//            return;
//        }


//        // Convert the draggable image’s position to world space
//        Vector3 draggableWorldPos = rectTransform.position; // Already in world space since it’s a RectTransform in a Canvas

//        // Get the target image’s world position
//        Vector3 targetWorldPos = targetImage.rectTransform.position;

//        // Calculate the distance between the draggable image and the target image in world space
//        //float distance = Vector3.Distance(draggableWorldPos, targetWorldPos);
//        Debug.Log(distance);
//        // Check if the distance is within the threshold and text exists
//        if (distance <= dropDistanceThreshold && draggableText != null)
//        {
//            // Move the text child to the target image
//            //TargetText = draggableText;
//            //   draggableText.transform.SetParent(targetImage.transform, false);
//            // draggableText.rectTransform.anchoredPosition = Vector2.zero;
//            // draggableText.fontSize = 10f;// Center the text
//            GameObject textCopy = Instantiate(draggableText.gameObject, targetImage.transform, false);

//            textCopy.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
//            textCopy.GetComponent<TMP_Text>().fontSize = 10f;
//            textCopy.AddComponent<GetTranslation>();
//            if (focusScript != null)
//            {
//                focusScript.OnImageDroppedCorrectly();
//            }

//            // Turn off the original draggable image
//            //gameObject.SetActive(false);
//            rectTransform.anchoredPosition = originalPosition;
//            //rectTransform.anchoredPosition = originalPosition;
//        }
//        else
//        {
//            // If not close enough, revert to the original position
//            rectTransform.anchoredPosition = originalPosition;
//        }
//    }

//    public void ResetActivity()
//    {
//       foreach(GameObject target in targetImageItem)
//        {
//            foreach (Transform child in target.transform)
//            {
//                Destroy(child.gameObject); 
//            }
//        }
//       if(activityFocus != null)
//        activityFocus.ResetActivityFocus();
//       //activityFocus.
//    }
//}
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
 
public class DraggableImage : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private TMP_Text draggableText;
    private Vector2 originalPosition;
    private Canvas parentCanvas;
    private bool multiTouchBlocked = false; // true when multi-finger touch prevents dragging
  private bool isDraggingTouch = false;


    [SerializeField] private Image targetImage; // Assign in Inspector
    [SerializeField] private float dropDistanceThreshold = 50f; // Distance in screen units
    [SerializeField] private GameObject[] targetImageItem; // For reset
    [SerializeField] private int correspondingTargetIndex; // Set in Inspector (e.g., 0, 1, 2, 3)

    public   ActivityFocus activityFocus;

    void Awake()
    {
        // Get required components
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        draggableText = GetComponentInChildren<TMP_Text>();
        parentCanvas = GetComponentInParent<Canvas>();
        activityFocus = FindObjectOfType<ActivityFocus>();

        // Add CanvasGroup if it doesn’t exist
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Validate components
        if (draggableText == null)
        {
            Debug.LogError($"{gameObject.name}: DraggableImage requires a child Text component!");
        }
        if (targetImage == null)
        {
            Debug.LogError($"{gameObject.name}: Target Image must be assigned in the Inspector!");
        }
        if (parentCanvas == null)
        {
            Debug.LogError($"{gameObject.name}: DraggableImage must be a child of a Canvas!");
        }
        if (activityFocus == null)
        {
            Debug.LogError($"{gameObject.name}: ActivityFocus script not found! Please ensure an ActivityFocus component exists in the scene.");
        }
        else
        {
            Debug.Log($"{gameObject.name}: ActivityFocus found, correspondingTargetIndex set to {correspondingTargetIndex}");
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
         if (Input.touchCount > 1)
      {
          multiTouchBlocked = true;
          isDraggingTouch = false;
          Debug.Log($"{gameObject.name}: BeginDrag blocked due to multi-touch ({Input.touchCount} touches).");
          return;
      }
      multiTouchBlocked = false;
      isDraggingTouch = (Input.touchCount == 1);

        // Allow dragging for all images
        if (targetImage != null && targetImage.transform.childCount > 1)
        {
            Debug.Log($"{gameObject.name}: Dragging prevented - target already has a dropped text.");
            return;
        }
        activityFocus = FindObjectOfType<ActivityFocus>();
        originalPosition = rectTransform.anchoredPosition;
      //  canvasGroup.blocksRaycasts = false;
        FindObjectOfType<Menu_AMD>().isDragButtonOn = true;
        canvasGroup.blocksRaycasts = false;
        Debug.Log($"{gameObject.name}: Begin dragging (corresponds to target {correspondingTargetIndex})");
    }

    public void OnDrag(PointerEventData eventData)
    {

        if (multiTouchBlocked || Input.touchCount > 1)
      {
          // If multi-touch appears mid-drag, cancel drag and reset state
          multiTouchBlocked = true;
          canvasGroup.blocksRaycasts = true;
          rectTransform.anchoredPosition = originalPosition;
          Debug.Log($"{gameObject.name}: Drag cancelled due to multi-touch.");
          return;
      }
        if (parentCanvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
        }
    }
    public TMP_FontAsset poppins;
    public void OnEndDrag(PointerEventData eventData)
    {
         if (multiTouchBlocked)
      {
          multiTouchBlocked = false;
          isDraggingTouch = false;
          canvasGroup.blocksRaycasts = true;
          rectTransform.anchoredPosition = originalPosition;
          Debug.Log($"{gameObject.name}: EndDrag after multi-touch blocked.");
          return;
      }
        activityFocus = FindObjectOfType<ActivityFocus>();
        // Check if ActivityFocus is available
        if (activityFocus == null)
        {
            rectTransform.anchoredPosition = originalPosition;
            Debug.LogError($"{gameObject.name}: Cannot drop - ActivityFocus is null!");
         
            return;
        }

        // Check if this image corresponds to the currently focused target
        int currentTargetIndex = activityFocus.GetCurrentTargetIndex();
        if (currentTargetIndex != correspondingTargetIndex)
        {
            canvasGroup.blocksRaycasts = true;
            rectTransform.anchoredPosition = originalPosition;
            Debug.Log($"{gameObject.name}: Cannot drop - corresponds to target {correspondingTargetIndex}, but current target is {currentTargetIndex}");
            return;
        }

        // Check if target already has a dropped text
        if (targetImage != null && targetImage.transform.childCount > 1)
        {
            rectTransform.anchoredPosition = originalPosition;
            Debug.Log("Dragging disabled: Target image already has a dropped text.");
            return; // Prevent dragging if child count is greater than 1
        }
        canvasGroup.blocksRaycasts = true;
        Vector3 screenSpaceTargetPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, targetImage.transform.position);
        // Calculate distance in screen space
       // Vector3 screenSpaceTargetPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, targetImage.transform.position);
        float distance = Vector3.Distance(transform.position, screenSpaceTargetPosition);
        Vector3 screenSpaceDraggablePosition = RectTransformUtility.WorldToScreenPoint(Camera.main, transform.position);
        Vector3 draggableWorldPos = rectTransform.position;
        Vector3 targetWorldPos = targetImage.rectTransform.position;
        //  float distance = Vector3.Distance(screenSpaceDraggablePosition, screenSpaceTargetPosition);
        Debug.Log($"{gameObject.name}: Distance to target {correspondingTargetIndex}: {distance} (threshold: {dropDistanceThreshold})");

        // Allow dropping only if within threshold and this is the correct target
        if (distance <= dropDistanceThreshold && draggableText != null)
        {
            // Create a copy of the text on the target
            GameObject textCopy = Instantiate(draggableText.gameObject, targetImage.transform, false);
            textCopy.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            textCopy.GetComponent<TMP_Text>().fontSize = 9f;
         //   textCopy.GetComponent<TMP_Text>().font = poppins;
            //textCopy.AddComponent<GetTranslation>();

            // Notify ActivityFocus of a correct drop
            activityFocus.OnImageDroppedCorrectly();
            Debug.Log($"{gameObject.name}: Successfully dropped on target {correspondingTargetIndex}");
        }
        else
        {
            Debug.Log($"{gameObject.name}: Drop failed - too far from target {correspondingTargetIndex} (distance: {distance})");
        }

        // Always revert to original position
        rectTransform.anchoredPosition = originalPosition;
    }

    public void ResetActivity()
    {
        foreach (GameObject target in targetImageItem)
        {
            foreach (Transform child in target.transform)
            {
                Destroy(child.gameObject);
            }
        }
        if (activityFocus != null)
        {
            activityFocus.ResetActivityFocus();
        }
        else
        {
            Debug.LogError($"{gameObject.name}: Cannot reset - ActivityFocus is null!");
        }
    }
}