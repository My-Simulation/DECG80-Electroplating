// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;

// public class Activity_MotionGraph : MonoBehaviour, IActivity
// {
//     #region UI Elements
//     public GameObject instructionPanel;
//     public TMP_Text instructionText;
//     public GameObject observationPanel;
//     public TMP_Text observationText;
//     public Button okButton;
//     public Button showScaleButton;
//     public Button nextButton;
//     public Button resetButton;
//     public GameObject scaleBox; // Contains scale text (x-axis 1 unit = 1 s, y-axis 1 unit = 5 m)
//     #endregion

//     #region Interaction Elements
//     public GameObject xAxisArrow;
//     public GameObject xAxisArrow1;
//     public GameObject yAxisArrow;
//     public GameObject yAxisArrow1;
//    // public Slider timeSlider;
//     public GameObject greenDot;
//     public GameObject carObject;
//    // public LineRenderer graphLineRenderer;
//     public GameObject[] xAxisMarkings; // 0 to 10
//     public GameObject[] yAxisMarkings; // 0,5,10,15,20
//     public GameObject[] pointLabels; // A, B, C, D
//  //   public GameObject[] waypointObjects; // Waypoint GameObjects placed in scene
//   //  public GameObject abHighlight;
//    // public GameObject bcHighlight;
//    // public GameObject cdHighlight;
//     #endregion

//     #region State Management
//     private enum ActivityStep
//     {
//         DrawXAxis,
//         DrawYAxis,
//         ShowScale,
//         ObserveMotion,
//         ShowNext,
//         ObservationAB,
//         ObservationBC,
//         ObservationCD,
//         Finished
//     }

//     private ActivityStep currentStep = ActivityStep.DrawXAxis;
//     public bool isActivityTabActive = false;
//     private bool scaleVisible = false;
//     #endregion

//     #region Graph Data (Exact as per your table)
//     private readonly float[] distances = new float[]
//     {
//         0f,   // 0s - Point A
//         5f,   // 1s
//         10f,  // 2s - Point B
//         10f,  // 3s
//         10f,  // 4s
//         10f,  // 5s
//         10f,  // 6s - Point C
//         11f,  // 7s
//         13f,  // 8s
//         16f,  // 9s
//         20f   // 10s - Point D
//     };

//     // Waypoint structure for flexible path drawing
//     [System.Serializable]
//     public struct GraphWaypoint
//     {
//         public float time;      // X-axis (seconds)
//         public float distance;  // Y-axis (meters)
//         public float curvature; // 0 = straight line, 1 = smooth curve
//     }
//     #endregion

//     #region IActivity


//     void Start(){
//        // StartActivity();
//       //  VerifyLineRendererSetup();
//     }

//     /// <summary>
//     /// Verifies that LineRenderer is properly configured
//     /// </summary>
    
//     public void StartActivity()
//     {
//         ResetAllStates();
//         isActivityTabActive = true;
//         ShowInstruction(1);
//         PlayVO(1);
//         instructionPanel.SetActive(true);
//          xAxisArrow.SetActive(true);
//         xAxisArrow1.SetActive(true);
//     }

//     public void ResetActivity()
//     {
//         ResetAllStates();
//         isActivityTabActive = false;
//     }

//     private void ResetAllStates()
//     {
//         currentStep = ActivityStep.DrawXAxis;
//         scaleVisible = false;

//         instructionPanel.SetActive(false);
//         observationPanel.SetActive(false);
//         okButton.gameObject.SetActive(false);
//         nextButton.gameObject.SetActive(false);
//         resetButton.gameObject.SetActive(false);
//         scaleBox.SetActive(false);
//         showScaleButton.GetComponentInChildren<TMP_Text>().text = "Show scale";
//         showScaleButton.gameObject.SetActive(false);

//         xAxisArrow.SetActive(false);
//         xAxisArrow1.SetActive(false);
//         yAxisArrow.SetActive(false);
//         yAxisArrow1.SetActive(false);
// //        timeSlider.gameObject.SetActive(false);
//         greenDot.SetActive(false);

//         foreach (var marking in xAxisMarkings) if (marking) marking.SetActive(false);
//         foreach (var marking in yAxisMarkings) if (marking) marking.SetActive(false);
//         foreach (var label in pointLabels) if (label) label.SetActive(false);
//       //  abHighlight.SetActive(false);
//       //  bcHighlight.SetActive(false);
//       //  cdHighlight.SetActive(false);

//        // if (graphLineRenderer) graphLineRenderer.positionCount = 0;

//        // timeSlider.value = 0;
//       //  UpdateCarAndDotPosition(0f);
//     }
//     #endregion

//     #region Interaction Handlers
//     public void OnXAxisArrowClicked()
//     {
//         if (currentStep != ActivityStep.DrawXAxis) return;

//         xAxisArrow.SetActive(false);
//         xAxisArrow1.SetActive(false);
//         yAxisArrow.SetActive(true);
//         yAxisArrow1.SetActive(true);
//         ShowXAxisMarkings();
//         ShowInstruction(2);
//         PlayVO(2);
//         currentStep = ActivityStep.DrawYAxis;
//     }

//     public void OnYAxisArrowClicked()
//     {
//         if (currentStep != ActivityStep.DrawYAxis) return;

//         yAxisArrow.SetActive(false);
//         yAxisArrow1.SetActive(false);
//         showScaleButton.gameObject.SetActive(true);
//         ShowYAxisMarkings();
//         ShowInstruction(3);
//         PlayVO(3);
//         currentStep = ActivityStep.ShowScale;
//     }

//     public void OnShowScaleClicked()
//     {
//         scaleVisible = !scaleVisible;
//         scaleBox.SetActive(scaleVisible);
//         showScaleButton.GetComponentInChildren<TMP_Text>().text = scaleVisible ? "Hide scale" : "Show scale";

//         if (scaleVisible && currentStep == ActivityStep.ShowScale)
//         {
//           //  timeSlider.gameObject.SetActive(true);
//             greenDot.SetActive(true);
//          //   DrawGraph();
//             ShowPointLabels();
//             ShowInstruction(4);
//          //   PlayVO(4);
//             currentStep = ActivityStep.ObserveMotion;
//         }
//     }

   
//     public void OnNextClicked()
//     {
//         if (currentStep != ActivityStep.ShowNext) return;

//       //  timeSlider.gameObject.SetActive(false);
//         nextButton.gameObject.SetActive(false);
//         resetButton.gameObject.SetActive(true);
//         ShowObservation(1);
//         PlayVO(6);
//        // abHighlight.SetActive(true);
//         currentStep = ActivityStep.ObservationAB;
//     }

//     public void OnOkClicked()
//     {
//         switch (currentStep)
//         {
//             case ActivityStep.ObservationAB:
//               //  abHighlight.SetActive(false);
//                 ShowObservation(2);
//                 PlayVO(7);
//               //  bcHighlight.SetActive(true);
//                 currentStep = ActivityStep.ObservationBC;
//                 break;
//             case ActivityStep.ObservationBC:
//               //  bcHighlight.SetActive(false);
//                 ShowObservation(3);
//                 PlayVO(8);
//               //  cdHighlight.SetActive(true);
//                 currentStep = ActivityStep.ObservationCD;
//                 break;
//             case ActivityStep.ObservationCD:
//                // cdHighlight.SetActive(false);
//                 observationPanel.SetActive(false);
//                 instructionPanel.SetActive(true);
//                 ShowInstruction(6);
//                 PlayVO(9);
//                 currentStep = ActivityStep.Finished;
//                 break;
//         }
//     }

//     public void OnResetClicked()
//     {
//         ResetAllStates();
//         ShowInstruction(1);
//         PlayVO(1);
//     }
//     #endregion

//     #region Visual Updates
//     private void ShowInstruction(int num)
//     {
//         instructionPanel.SetActive(true);
//         observationPanel.SetActive(false);
//         string text = num switch
//         {
//             1 => "Click on the highlighted to draw x-axis.",
//             2 => "Click on the highlighted to draw y-axis.",
//             3 => "Click on the Show scale button",
//             4 => "Drag the time slider to observe the motion of the car.",
//             5 => "Click next to understand the motion of the car.",
//             6 => "Click reset to repeat the activity or click the menu for more",
//             _ => ""
//         };
//         instructionText.text = text;
//     }

//     private void ShowObservation(int num)
//     {
//         instructionPanel.SetActive(false);
//         observationPanel.SetActive(true);
//         okButton.gameObject.SetActive(true);
//         string text = num switch
//         {
//             1 => "From points A to B, the car is moving forward with a constant speed. The graph is a straight line with a slope.",
//             2 => "From points B to C, the car is at rest. The graph is a straight line parallel to the x-axis.",
//             3 => "From points C to D, the car is moving forward; however, the speed is not constant. The graph shows a curved line.",
//             _ => ""
//         };
//         observationText.text = text;
//     }

//     private void ShowXAxisMarkings()
//     {
//         foreach (var marking in xAxisMarkings) if (marking) marking.SetActive(true);
//     }

//     private void ShowYAxisMarkings()
//     {
//         foreach (var marking in yAxisMarkings) if (marking) marking.SetActive(true);
//     }

//     private void ShowPointLabels()
//     {
//         if (pointLabels.Length >= 4)
//         {
//             pointLabels[0].SetActive(true); // A
//             pointLabels[1].SetActive(true); // B
//             pointLabels[2].SetActive(true); // C
//             pointLabels[3].SetActive(true); // D
//         }
//     }

    

    
//     #endregion

//     #region Audio
//     private void PlayVO(int num)
//     {
//         // Replace with your AudioManager call
//        // AudioManager_AMD.Instance.Play(num);
//         Debug.Log($"Playing VO{num}");
//     }

//     /// <summary>
//     /// Helper function to visualize waypoint hierarchy setup
//     /// Print this to understand the structure
//     /// </summary>
   
//     #endregion
// }

using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Activity_MotionGraph : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public GameObject observationPanel;
    public TMP_Text observationText;
    public Button okButton;
    public Button showScaleButton;
    public Button nextButton;
    public Button resetButton;
    public GameObject scaleBox;               // Your pre-made scale box on graph
    public GameObject sliderParent;           // Parent of time slider (activate when scale shown)
    public Slider timeSlider;                 // Time slider
    public TMP_Text sliderValueText;          // Text to show time value (e.g., 1.1 s)
    #endregion

    #region Interaction Elements
    public GameObject xAxisArrow;
    public GameObject xAxisArrow1;
    public GameObject yAxisArrow;
    public GameObject yAxisArrow1;
    public GameObject greenDot;
    public GameObject carObject;
    public GameObject graphObject;            // Your full 3D graph model
    public GameObject[] xAxisMarkings;
    public GameObject[] yAxisMarkings;
    public GameObject[] pointLabels; // A, B, C, D
    #endregion

    #region State Management
    private enum ActivityStep
    {
        DrawXAxis,
        DrawYAxis,
        ShowScale,
        ObserveMotion,
        ShowNext,
        ObservationAB,
        ObservationBC,
        ObservationCD,
        Finished
    }

    private ActivityStep currentStep = ActivityStep.DrawXAxis;
    public bool isActivityTabActive = false;
    private bool scaleVisible = false;
    #endregion

    #region Graph Data
    private readonly float[] distances = new float[]
    {
        0f, 5f, 10f, 10f, 10f, 10f, 10f, 11f, 13f, 16f, 20f
    };
    #endregion

    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;
        ShowInstruction(1);
        PlayVO(1);
        instructionPanel.SetActive(true);
        xAxisArrow.SetActive(true);
        xAxisArrow1.SetActive(true);
    }

    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
    }
    void Start(){
      //StartActivity();
      //  VerifyLineRendererSetup();
        timeSlider.onValueChanged.AddListener(OnTimeSliderValueChanged);
    }
    private void ResetAllStates()
    {
        currentStep = ActivityStep.DrawXAxis;
        scaleVisible = false;

        instructionPanel.SetActive(false);
        observationPanel.SetActive(false);
        okButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(false);
        scaleBox.SetActive(false);
        showScaleButton.gameObject.SetActive(false);
        showScaleButton.GetComponentInChildren<TMP_Text>().text = "Show scale";
        sliderParent.SetActive(false);

        xAxisArrow.SetActive(false);
        xAxisArrow1.SetActive(false);
        yAxisArrow.SetActive(false);
        yAxisArrow1.SetActive(false);
        greenDot.SetActive(false);
        graphObject.SetActive(false);

        foreach (var marking in xAxisMarkings) if (marking) marking.SetActive(false);
        foreach (var marking in yAxisMarkings) if (marking) marking.SetActive(false);
        foreach (var label in pointLabels) if (label) label.SetActive(false);

        timeSlider.value = 0;
        if (sliderValueText) sliderValueText.text = "0.0 s";


        if (carObject != null)
    {
        carObject.transform.position = new Vector3(-0.002999306f, -2.364f, -8.911501f);
        // Optional: ensure correct rotation
        carObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }
        UpdateCarAndDotPosition(0f);
    }
    #endregion

    #region Interaction Handlers
    public void OnXAxisArrowClicked()
    {
        if (currentStep != ActivityStep.DrawXAxis) return;

        xAxisArrow.SetActive(false);
        xAxisArrow1.SetActive(false);
        yAxisArrow.SetActive(true);
        yAxisArrow1.SetActive(true);

        ShowXAxisMarkings();
        ShowInstruction(2);
        PlayVO(2);
        currentStep = ActivityStep.DrawYAxis;
    }

    public void OnYAxisArrowClicked()
    {
        if (currentStep != ActivityStep.DrawYAxis) return;

        yAxisArrow.SetActive(false);
        yAxisArrow1.SetActive(false);
        showScaleButton.gameObject.SetActive(true);

        ShowYAxisMarkings();
        ShowInstruction(3);
        PlayVO(3);
        currentStep = ActivityStep.ShowScale;
    }
    

    public void OnShowScaleClicked()
    {
        scaleVisible = !scaleVisible;
        scaleBox.SetActive(scaleVisible);
        showScaleButton.GetComponentInChildren<TMP_Text>().text = scaleVisible ? "Hide scale" : "Show scale";

        if (scaleVisible && currentStep == ActivityStep.ShowScale)
        {
            graphObject.SetActive(true);
            greenDot.SetActive(true);
            sliderParent.SetActive(true);  // Activate slider parent
            ShowPointLabels();
            ShowInstruction(4);
            PlayVO(4);
            currentStep = ActivityStep.ObserveMotion;   
        }
        else if (!scaleVisible)
        {
          //  sliderParent.SetActive(false);
        }
    }

 public void OnTimeSliderValueChanged(float value)
{
    Debug.Log($"Slider value changed: {value}");
    Debug.Log($"Current Step: {currentStep}");
    if (currentStep < ActivityStep.ObserveMotion) return;
    
  
    //UpdateCarAndDotPosition(time);
    UpdateCarAndDotPosition(value);
    if (sliderValueText) 
        sliderValueText.text = value.ToString("F1") + " s";

    // Show Next button when slider reaches end (10 seconds)
    if (Mathf.Approximately(value, 10f) && currentStep == ActivityStep.ObserveMotion)
    {
        nextButton.gameObject.SetActive(true);
        ShowInstruction(5);
        PlayVO(5);
        Debug.Log("Showing Next button");
        currentStep = ActivityStep.ShowNext;
    }
}

    public void OnNextClicked()
    {
        if (currentStep != ActivityStep.ShowNext) return;

       // sliderParent.SetActive(false);
        nextButton.gameObject.SetActive(false);
        //resetButton.gameObject.SetActive(true);

        ShowObservation(1);
        PlayVO(6);
        currentStep = ActivityStep.ObservationAB;
    }

    public void OnOkClicked()
    {
        switch (currentStep)
        {
            case ActivityStep.ObservationAB:
                ShowObservation(2);
                PlayVO(7);
                currentStep = ActivityStep.ObservationBC;
                break;
            case ActivityStep.ObservationBC:
                ShowObservation(3);
                PlayVO(8);
                currentStep = ActivityStep.ObservationCD;
                break;
            case ActivityStep.ObservationCD:
                observationPanel.SetActive(false);
                instructionPanel.SetActive(true);
                ShowInstruction(6);
                PlayVO(9);
                resetButton.gameObject.SetActive(true);
                currentStep = ActivityStep.Finished;
                break;
        }
    }

    public void OnResetClicked()
    {
        ResetAllStates();
        ShowInstruction(1);
        PlayVO(1);
        instructionPanel.SetActive(true);
        xAxisArrow.SetActive(true);
        xAxisArrow1.SetActive(true);
    }
    #endregion

    #region Visual Updates
    private void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);
        observationPanel.SetActive(false);
        string text = num switch
        {
            1 => "Click on the highlighted to draw x-axis.",
            2 => "Click on the highlighted to draw y-axis.",
            3 => "Click on the Show scale button",
            4 => "Drag the time slider to observe the motion of the car.",
            5 => "Click next to understand the motion of the car.",
            6 => "Click reset to repeat the activity or click the menu for more",
            _ => ""
        };
        instructionText.text = text;
    }

    private void ShowObservation(int num)
    {
        instructionPanel.SetActive(false);
        observationPanel.SetActive(true);
        okButton.gameObject.SetActive(true);
        string text = num switch
        {
            1 => "From points A to B, the car is moving forward with a constant speed. The graph is a straight line with a slope.",
            2 => "From points B to C, the car is at rest. The graph is a straight line parallel to the x-axis.",
            3 => "From points C to D, the car is moving forward; however, the speed is not constant. The graph shows a curved line.",
            _ => ""
        };
        observationText.text = text;
    }

    private void ShowXAxisMarkings()
    {
        foreach (var marking in xAxisMarkings) if (marking) marking.SetActive(true);
    }

    private void ShowYAxisMarkings()
    {
        foreach (var marking in yAxisMarkings) if (marking) marking.SetActive(true);
    }

    private void ShowPointLabels()
    {
        if (pointLabels.Length >= 4)
        {
            pointLabels[0].SetActive(true); // A
            pointLabels[1].SetActive(true); // B
            pointLabels[2].SetActive(true); // C
            pointLabels[3].SetActive(true); // D
        }
    }

   private void UpdateCarAndDotPosition(float time)
{
    // Clamp time between 0 and 10
    time = Mathf.Clamp(time, 0f, 10f);

    // Find the current segment in the distances array (0 to 10 inclusive)
    int index = Mathf.FloorToInt(time);
    index = Mathf.Clamp(index, 0, distances.Length - 1);

    float fraction = time - index;

    // Interpolate distance linearly between integer seconds
    float currentDist = distances[index];
    if (index < distances.Length - 1)
    {
        currentDist = Mathf.Lerp(distances[index], distances[index + 1], fraction);
    }

    // === Green Dot Position on Graph ===
    if (greenDot != null)
    {
        float graphX = time;                    // X in graph units (seconds)
        float graphY = currentDist / 5f;        // Y in graph units (since 5m = 1 unit)

        float localX = graphX * -52.75f;         // Scale and direction for X
        float localY = graphY * 53.5f;          // Scale for Y

        greenDot.transform.localPosition = new Vector3(localX, localY, 0f);
    }

    // === Car Movement on Road (optional, keep your existing logic or adjust) ===
    // if (carObject != null)
    // {
    //     Vector3 pos = carObject.transform.position;
    //     //pos.x = 0f;
    //     pos.z = currentDist * 0.5f ;  // Adjust 0.5f multiplier to match your road length (20m total → maybe tweak)
       
    //     carObject.transform.position = pos;
    // }
    if (carObject != null)
    {
        Vector3 pos = carObject.transform.position;

        // Keep Y and Z fixed to starting values
        pos.y = -2.364f;
        
        pos.x = -0.002999306f;

        // Move in X direction based on distance
        // Starting X = -0.2147
        // At 20 meters, we want to move forward a certain distance
        // Adjust the multiplier so 20 meters covers your full road length
        float movementPerMeter = 1f;  // YOU NEED TO ADJUST THIS VALUE!

        pos.z = -8.911501f + (currentDist * vCar);

        carObject.transform.position = pos;
    }
}

public float vCar;
    #endregion

    #region Audio
    private void PlayVO(int num)
    {
        Debug.Log($"Playing VO{num}");
        // Replace with your actual audio system
    }
    #endregion
}