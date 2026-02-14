using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class Hover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject objectToToggle; // The GameObject to activate/deactivate (the panel)
    [SerializeField] private float disableDelay = 0.1f; // Delay before disabling
    [SerializeField] private Hover partnerHover; // Reference to the other Hover script (e.g., button or panel)

    private bool isHovering = false; // Track hover state for this object
    private Coroutine disableCoroutine; // Store the coroutine for disabling

    void Start()
    {
        if (objectToToggle == null)
        {
            Debug.LogError("Hover script on " + gameObject.name + " has no objectToToggle assigned!");
            return;
        }

        if (partnerHover == null)
        {
            Debug.LogWarning("Hover script on " + gameObject.name + " has no partnerHover assigned. It will work independently.");
        }

        objectToToggle.SetActive(false); // Initial state
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (disableCoroutine != null)
        {
            StopCoroutine(disableCoroutine);
            disableCoroutine = null;
        }

        isHovering = true;
        UpdateObjectState();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        if (disableCoroutine == null)
        {
            disableCoroutine = StartCoroutine(DisableObjectAfterDelay());
        }
    }

    private void UpdateObjectState()
    {
        if (objectToToggle != null)
        {
            // Activate if either this object or the partner is being hovered
            bool shouldBeActive = isHovering || (partnerHover != null && partnerHover.IsHovering);
            objectToToggle.SetActive(shouldBeActive);
        }
    }

    private IEnumerator DisableObjectAfterDelay()
    {
        yield return new WaitForSeconds(disableDelay);

        // Only disable if neither this nor the partner is being hovered
        if (!isHovering && (partnerHover == null || !partnerHover.IsHovering))
        {
            UpdateObjectState();
        }
        disableCoroutine = null;
    }

    // Public property to check hover state
    public bool IsHovering => isHovering;

    void OnDisable()
    {
        if (objectToToggle != null)
        {
            objectToToggle.SetActive(false);
        }
        isHovering = false;

        if (disableCoroutine != null)
        {
            StopCoroutine(disableCoroutine);
            disableCoroutine = null;
        }
    }

    void OnDestroy()
    {
        if (disableCoroutine != null)
        {
            StopCoroutine(disableCoroutine);
        }
    }
}