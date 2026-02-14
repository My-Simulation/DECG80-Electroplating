using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class DraggableImage1 : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private TMP_Text draggableText;
    private TMP_Text TargetText;
    private Vector2 originalPosition;
    private Canvas parentCanvas; // Reference to the Canvas this image belongs to


    [SerializeField] private Image targetImage; // Assign this in the Inspector
    [SerializeField] private float dropDistanceThreshold = 50f; // Distance in world units for a valid drop
//    [SerializeField] private ActivityFocus focusScript;
    [SerializeField] private GameObject[] targetImageItem;
   
   // private ActivityFocus activityFocus;

    void Awake()
    {
        // Get required components
        rectTransform = GetComponent<RectTransform>();
      //  activityFocus = GetComponent < ActivityFocus>();
        canvasGroup = GetComponent<CanvasGroup>();
        TargetText = GetComponentInChildren<TMP_Text>();
        draggableText = GetComponentInChildren<TMP_Text>();
        parentCanvas = GetComponentInParent<Canvas>(); // Get the parent Canvas

        // Add CanvasGroup if it doesn’t exist
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Validate components
        if (draggableText == null)
        {
            Debug.LogError("DraggableImage requires a child Text component!");
        }
        if (targetImage == null)
        {
            Debug.LogError("Target Image must be assigned in the Inspector!");
        }
        if (parentCanvas == null)
        {
            Debug.LogError("DraggableImage must be a child of a Canvas!");
        }
        //if (focusScript == null)
        //{
        //    focusScript = FindObjectOfType<ActivityFocus>();
        //    if (focusScript == null) Debug.LogError("Focus script not found!");
        //}
        
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
       // FindObjectOfType<PanelManager>().isDragButtonOn = true;
        // Store the original position and allow raycasts to pass through while dragging
        originalPosition = rectTransform.anchoredPosition;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Move the entire image based on mouse movement, adjusted for canvas scale
        if (parentCanvas != null)
        {
            rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Re-enable raycasts
        canvasGroup.blocksRaycasts = true;
        Vector3 screenSpaceTargetPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, targetImage.transform.position);

        // Calculate the distance between the dragged object and the target in screen space
        float distance = Vector3.Distance(transform.position, screenSpaceTargetPosition);
        Debug.Log($"Distance to target: {distance}");


        // Convert the draggable image’s position to world space
        Vector3 draggableWorldPos = rectTransform.position; // Already in world space since it’s a RectTransform in a Canvas

        // Get the target image’s world position
        Vector3 targetWorldPos = targetImage.rectTransform.position;

        // Calculate the distance between the draggable image and the target image in world space
        //float distance = Vector3.Distance(draggableWorldPos, targetWorldPos);
        Debug.Log(distance);
        // Check if the distance is within the threshold and text exists
        if (distance <= dropDistanceThreshold && draggableText != null)
        {
            // Move the text child to the target image
            //TargetText = draggableText;
            //   draggableText.transform.SetParent(targetImage.transform, false);
            // draggableText.rectTransform.anchoredPosition = Vector2.zero;
            // draggableText.fontSize = 10f;// Center the text
            GameObject textCopy = Instantiate(draggableText.gameObject, targetImage.transform, false);
            textCopy.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            textCopy.GetComponent<TMP_Text>().fontSize = 10f;
            //if (focusScript != null)
            //{
            //    focusScript.OnImageDroppedCorrectly();
            //}

            // Turn off the original draggable image
            //gameObject.SetActive(false);
            rectTransform.anchoredPosition = originalPosition;
            //rectTransform.anchoredPosition = originalPosition;
        }
        else
        {
            // If not close enough, revert to the original position
            rectTransform.anchoredPosition = originalPosition;
        }
    }

    public void ResetActivity()
    {
       foreach(GameObject target in targetImageItem)
        {
            foreach (Transform child in target.transform)
            {
                Destroy(child.gameObject); 
            }
        }
       //if(activityFocus != null)
       // activityFocus.ResetActivityFocus();
       //activityFocus.
    }
}