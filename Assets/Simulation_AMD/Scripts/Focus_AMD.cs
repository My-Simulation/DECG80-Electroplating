using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Focus_AMD : MonoBehaviour
{
    public Transform targetTransform;
    private CameraController_AMD cameraController;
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

    [Header("AngleConfig")]
    public YatOrbitAngleConfig labelConfig;
    public Transform targetObject;

    private void Start()
    {
        cameraController = FindAnyObjectByType<CameraController_AMD>();

        transformLabel = transform.GetChild(0).transform;
        // Get or add LineRenderer component
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // Basic LineRenderer setup
        lineRenderer.startWidth = 0.001f;
        lineRenderer.endWidth = 0.02f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.endColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        lineRenderer.startColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        lineRenderer.positionCount = 2;

        //TipsManager.instance.focusList.Add(this);
    }
    public bool isFocus = false;

    public void OnClickFocusButton()
    {
        TipsManager.instance.ResetAllLabels();
        TipsManager.instance.ResetBool(this.gameObject);
        isFocus = !isFocus;
        if (isFocus)
        {
            GetComponent<SetInfo>().SetInfoOnScreen();
            if (Wooden)
            {
                AudioManager_MOT.instance.Play(10);
            }
            if (Fork)
            {
                AudioManager_MOT.instance.Play(11);
            }
            TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
            //Means we are going to focus on this first time
            lineRenderer.startColor = new Color(0, 1, 1,0f);
            lineRenderer.endColor = new Color(0, 1, 1, 1f);
            transform.GetChild(1).GetChild(0).GetComponent<Image>().color  = new Color(0, 1, 1, 1);
            Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetObject);

        }
        else
        {
            if (GameManager_Microorganisms.instance != null)
            {
                GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
            }
            else if(GameManager.instance)
            {
                GameManager.instance.ClearAllPreviousLabelInfos();
            }
            else if(SceneManager.GetActiveScene().name == "Simulation_MOT")
            {
                FindObjectOfType<Activity_AMD>().ClearAllPreviousLabelInfos();
            }
            Ykt_CameraMovement.Instance.ResetToDefault();
        }
        //cameraController.FocusOnChild(centerOfModel);
    }

    public void OnReset()
    {
        isFocus = false;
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
            else if(SceneManager.GetActiveScene().name == "Simulation_MOT")
            {
                offset = Vector3.up * 0.09f;
            }
            Vector3 startPos = transformLabel.position - offset;
            Vector3 endPos = targetModel.position;
            Vector3 midPoint = (startPos + endPos) / 3f; // Middle point between start and end

            // Add offset to create bend (adjust as needed)
            Vector3 bendOffset = Vector3.left * 1f; 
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
