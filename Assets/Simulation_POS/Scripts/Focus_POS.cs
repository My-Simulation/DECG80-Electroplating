using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Focus_POS : MonoBehaviour
{
    public Transform targetTransform;
    private CameraController_SUM cameraController;
    private CameraController_LOR cameraController2;
    public Transform targetModel;
    public Transform centerOfModel;
    [HideInInspector] public Transform transformLabel;
    private LineRenderer lineRenderer;
    bool isFocused;
    public GameObject knobPrefab; // Assign a UI Image prefab in inspector
    private GameObject knobInstance; // Instance of the knob
    private bool hasRenderedLine = false; // Track if we've rendered once
    public bool Wooden;
    public bool Fork;
    public bool isPOS;

    private void Start()
    {
        cameraController = FindAnyObjectByType<CameraController_SUM>();
        cameraController2 = FindAnyObjectByType<CameraController_LOR>();
        transformLabel = transform.GetChild(0).transform;
        // Get or add LineRenderer component
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // Basic LineRenderer setup
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.02f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.endColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        lineRenderer.startColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        lineRenderer.positionCount = 2;
    }

    public void OnClickFocusButton()
    {
        TipsManager.instance.ResetAllLabels();
        if(isPOS)
        {
            if (cameraController2.focusedObject != centerOfModel)
            {
                GetComponent<SetInfo>().SetInfoOnScreen();
                if (Wooden)
                {
                    AudioManager.instance.Play(10);
                }
                if (Fork)
                {
                    AudioManager.instance.Play(11);
                }
                TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
                //Means we are going to focus on this first time
                lineRenderer.startColor = new Color(0, 1, 1, 1);
                lineRenderer.endColor = new Color(0, 1, 1, 1f);
                transform.GetChild(1).GetChild(0).GetComponent<Image>().color = lineRenderer.startColor = new Color(0, 1, 1, 1);
            }
            else
            {
                if (AudioManager.instance)
                {
                    AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
                }
                else if (AudioManager_SUM.instance)
                {
                    AudioManager_SUM.instance.StopAudioToBePlayedFromLanguageChange();
                }
                if (GameManager_Microorganisms.instance != null)
                {
                    GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
                }
                else
                {
                    GameManager.instance.ClearAllPreviousLabelInfos();
                }
            }
            cameraController2.FocusOnChild(centerOfModel);
        }
        else
        {
            if (cameraController.focusedObject != centerOfModel)
            {
                GetComponent<SetInfo>().SetInfoOnScreen();
                if (Wooden)
                {
                    AudioManager.instance.Play(10);
                }
                if (Fork)
                {
                    AudioManager.instance.Play(11);
                }
                TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
                //Means we are going to focus on this first time
                lineRenderer.startColor = new Color(0, 1, 1, 1);
                lineRenderer.endColor = new Color(0, 1, 1, 1f);
                transform.GetChild(1).GetChild(0).GetComponent<Image>().color = lineRenderer.startColor = new Color(0, 1, 1, 1);
            }
            else
            {
                if (AudioManager.instance)
                {
                    AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
                }
                else if (AudioManager_SUM.instance)
                {
                    AudioManager_SUM.instance.StopAudioToBePlayedFromLanguageChange();
                }
                if (GameManager_Microorganisms.instance != null)
                {
                    GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
                }
                else
                {
                    GameManager.instance.ClearAllPreviousLabelInfos();
                }
            }
            cameraController.FocusOnChild(centerOfModel);
        }
        
    }

    private void Update()
    {
        if (targetModel != null && lineRenderer != null)
        {
            // Calculate middle point with a bend
            Vector3 offset = Vector3.up * 0.17f;
            if (GameManager_Microorganisms.instance)
            {
                offset = Vector3.up * 0.09f;
            }
            Vector3 startPos = transformLabel.position - offset;
            Vector3 endPos = targetModel.position;
            Vector3 midPoint = (startPos + endPos) / 3f; // Middle point between start and end

            // Add offset to create bend (adjust as needed)
            Vector3 bendOffset = Vector3.left * 1f; // Bend upward by 1 unit
                                                    // You could also use Vector3.Cross for a perpendicular bend:
                                                    // Vector3 direction = (endPos - startPos).normalized;
                                                    // Vector3 bendOffset = Vector3.Cross(direction, Vector3.up) * 1f;

            midPoint += bendOffset;

            // Update line positions
            lineRenderer.SetPosition(0, startPos);
            //lineRenderer.SetPosition(1, midPoint);
            lineRenderer.SetPosition(1, endPos);

            // Instantiate knob on first render and position it
            if (!hasRenderedLine && knobPrefab != null && knobInstance == null)
            {
                knobInstance = Instantiate(knobPrefab, transform);
                hasRenderedLine = true;
            }

            // Update knob position if it exists
            if (knobInstance != null)
            {
                knobInstance.transform.position = endPos;
                knobInstance.SetActive(true);
            }
        }
        else if (knobInstance != null)
        {
            knobInstance.SetActive(false); // Hide knob when line isn't rendered
        }
    }

    private void OnDestroy()
    {
        if (knobInstance != null)
        {
            Destroy(knobInstance); // Clean up when object is destroyed
        }
    }
}
