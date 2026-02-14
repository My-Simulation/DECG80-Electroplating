using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Focus_MOT : MonoBehaviour
{
    public Transform targetTransform;
    private CameraController_MOT cameraController;
    private CameraController_AMD cameraController2;
    public Transform targetModel;
    public Transform centerOfModel;
    [HideInInspector] public Transform transformLabel;
    private LineRenderer lineRenderer;
    bool isFocused;
    public Renderer knobPrefab; // Assign a UI Image prefab in inspector
    private GameObject knobInstance; // Instance of the knob
    private bool hasRenderedLine = false; // Track if we've rendered once
    public bool Wooden;
    public bool Fork;
    public float BottomLineDistance;
    public bool isAMD;
    public Color StartColor = new Color(0.55f, 0.55f, 0.55f, 0f);
    public Color EndColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    public Material startMat;
    public Material endMat;
    public GameObject animationObject;

    [Header("AngleConfig")]
    public YatOrbitAngleConfig labelConfig;
    public Transform targetObject;
    public int audioIndex;
    public bool isAudioUse;
    private void Start()
    {
        cameraController = FindAnyObjectByType<CameraController_MOT>();

        if(isAMD)
        {
            cameraController2 = FindAnyObjectByType<CameraController_AMD>();
        }
        transformLabel = transform.GetChild(0).transform;
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        // Basic LineRenderer setup
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.endColor = EndColor;
        lineRenderer.startColor =StartColor ;
        lineRenderer.positionCount = 2;

        TipsManager.instance.focusList.Add(this);
        animationObject.SetActive(false);
    }

    public bool isFocus = false;

    public void OnClickFocusButton()
    {
        TipsManager.instance.ResetAllLabels();
        TipsManager.instance.ResetBool(this.gameObject);
        isFocus = !isFocus;
        if (isAMD)
        {
            if (isFocus)
            {
                GetComponent<SetInfo>().SetInfoOnScreen();
                TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
                //Means we are going to focus on this first time
                lineRenderer.startColor = new Color(0, 1, 1, 0.01f);
                lineRenderer.endColor = new Color(0, 1, 1, 1f);
               // transform.GetChild(1).GetChild(0).GetComponent<Image>().color = new Color(0, 1, 1, 1);
                Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetObject);

                knobPrefab.material = endMat;
                if (isAudioUse)
                    AudioManager_AMD.instance.Play(audioIndex);

                animationObject.SetActive(true);

            }
            else
            {
                if (GameManager_Microorganisms.instance != null)
                {
                    GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
                }
                else if (GameManager.instance)
                {
                    GameManager.instance.ClearAllPreviousLabelInfos();
                }
                else if (SceneManager.GetActiveScene().name == "Simulation_MOT")
                {
                    FindObjectOfType<Activity_MOT>().ClearAllPreviousLabelInfos();
                }
                else if (SceneManager.GetActiveScene().name == "Simulation_AMD")
                {
                    FindObjectOfType<Activity_AMD>().ClearAllPreviousLabelInfos();
                }
                 Ykt_CameraMovement.Instance.ResetToDefault();
                AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
                knobPrefab.material = startMat;
                animationObject.SetActive(false);
            }
            //cameraController2.FocusOnChild(centerOfModel);
        }
        else
        {
            if (cameraController.focusedObject != centerOfModel)
            {
                GetComponent<SetInfo>().SetInfoOnScreen();
                TipsManager.instance.SetThisActive(transformLabel.GetComponent<Image>());
                //Means we are going to focus on this first time
                lineRenderer.startColor = new Color(0, 1, 1, 1);
                lineRenderer.endColor = new Color(0, 1, 1, 1f);
              //  transform.GetChild(1).GetChild(0).GetComponent<Image>().color = lineRenderer.startColor = new Color(0, 1, 1, 1);
            }
            else
            {
                if (GameManager_Microorganisms.instance != null)
                {
                    GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
                }
                else if (GameManager.instance)
                {
                    GameManager.instance.ClearAllPreviousLabelInfos();
                }
                else if (SceneManager.GetActiveScene().name == "Simulation_MOT")
                {
                    FindObjectOfType<Activity_MOT>().ClearAllPreviousLabelInfos();
                }
                else if (SceneManager.GetActiveScene().name == "Simulation_AMD")
                {
                    FindObjectOfType<Activity_AMD>().ClearAllPreviousLabelInfos();
                }
            }
            cameraController.FocusOnChild(centerOfModel);
        }
        
        
    }
    public void OnReset()
    {
        isFocus = false;
    }

    public Transform gapBottum;
    private void Update()
    {
        if (targetModel != null && lineRenderer != null)
        {
            // Calculate middle point with a bend
            Vector3 offset = Vector3.up * BottomLineDistance;
            if (GameManager_Microorganisms.instance)
            {
                offset = Vector3.up * 0.09f;
            }
            else if(SceneManager.GetActiveScene().name == "Simulation_MOT")
            {
                offset = Vector3.up * 0.09f;
            }
            Vector3 startPos = gapBottum.position;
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
                //knobInstance = Instantiate(knobPrefab, transform);
               // knobInstance.GetComponent<Canvas>().overrideSorting = true;
              //  knobInstance.GetComponent<Canvas>().sortingOrder = -1;
                hasRenderedLine = true;
            }

            // Update knob position if it exists
            if (knobInstance != null)
            {
              //  knobInstance.transform.position = endPos;
              //  knobInstance.SetActive(true);
            }
        }
        else if (knobInstance != null)
        {
           // knobInstance.SetActive(false); // Hide knob when line isn't rendered
        }
    }
   void OnDisable()
    {
//        animationObject.SetActive(false);
        if (knobInstance != null)
        {
        //    knobInstance.SetActive(false); // Hide knob when object is disabled
        }
    }
    private void OnDestroy()
    {
        if (knobInstance != null)
        {
        //    Destroy(knobInstance); // Clean up when object is destroyed
        }
    }
}
