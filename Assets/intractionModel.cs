using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class intractionModel : MonoBehaviour
{
    #region References
    [Header("Activity Script Reference")]
    public Activity_Electroplating activityScript;



  
    #endregion

    private void Start()
    {
        // Auto-find Activity_Electroplating if not assigned
        if (activityScript == null)
        {
            activityScript = GetComponent<Activity_Electroplating>();
        }
    }

    #region Observation Display Functions
    /// <summary>
    /// Shows Observation 1 message on screen
    /// Call this from Animator after animation plays
    /// </summary>
    public void ShowObservation1()
    {
        if (activityScript != null)
        {
           // activityScript.ShowObservation1();
        }
    }

    /// <summary>
    /// Shows Observation 2 message on screen
    /// Call this from Animator after quiz is completed
    /// </summary>
    public void ShowObservation2()
    {
        if (activityScript != null)
        {
           // activityScript.ShowObservation2();
        }
    }
    #endregion

    #region Animation Control Functions
    /// <summary>
    /// Plays the main activity animation
    /// Call this from Animator state
    /// </summary>
  

    /// <summary>
    /// Returns animator to idle state
    /// </summary>


    /// <summary>
    /// Resets animator to default state
    /// </summary>
  
    #endregion

    #region Camera Control Functions
    /// <summary>
    /// Focuses camera on specific target with animation
    /// Call this from Animator to show detailed view
    /// </summary>
    public void FocusCamera()
    {
        if (activityScript != null)
        {
            activityScript.MoveCameraToFocus();
        }
    }

    /// <summary>
    /// Resets camera to default position
    /// Call this when observation is complete
    /// </summary>
    public void ResetCameraFocus()
    {
        if (activityScript != null)
        {
            activityScript.ResetCameraFocus();
        }
    }
    #endregion

    #region UI Control Functions
    /// <summary>
    /// Shows instruction panel with text
    /// </summary>


    /// <summary>
    /// Shows message panel with observation text
    /// </summary>
   
    #endregion

    #region Molecule Animation Functions
    /// <summary>
    /// Releases and animates Cu molecules
    /// </summary>
    public void ReleaseCuMolecules()
    {
        if (activityScript != null)
        {
            // Call the molecule animation from activity script
            StartCoroutine(ReleaseMoleculesCoroutine());
        }
    }

    private IEnumerator ReleaseMoleculesCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        // This will interact with Activity_Electroplating
        if (activityScript != null)
        {
         //  StartCoroutine( activityScript.ReleaseMoleculesAfterDelay());
            // Trigger molecule animation through activity script
        }
    }

    /// <summary>
    /// Resets all molecules to starting positions
    /// </summary>
    public void ResetMolecules()
    {
        if (activityScript != null)
        {
            // Reset molecules through activity script
        }
    }
    #endregion

    #region Spoon Coating Functions
    /// <summary>
    /// Starts the spoon coating effect
    /// </summary>
    public void StartSpoonCoating()
    {
        if (activityScript != null)
        {
            // Trigger spoon coating animation
          //  StartCoroutine(activityScript.StartSpoonCoatingAfterDelay(0.1f));
        }
    }

    /// <summary>
    /// Resets spoon to original material
    /// </summary>
    public void ResetSpoonMaterial()
    {
        if (activityScript != null)
        {
            // Reset spoon material through activity script
        }
    }
    #endregion

    #region Audio Functions
    /// <summary>
    /// Plays voice-over for specific step
    /// </summary>
    public void PlayVO(int voNumber)
    {
        Debug.Log($"Playing VO{voNumber}");
        // Connect to your AudioManager here
        // AudioManager_AMD.instance.Play("VO" + voNumber);
    }

    /// <summary>
    /// Stops current audio
    /// </summary>
    public void StopVO()
    {
        // AudioManager_AMD.instance.Stop();
    }
    #endregion

    #region Activity Flow Functions
    /// <summary>
    /// Starts the entire activity
    /// </summary>
    public void StartActivity()
    {
        if (activityScript != null)
        {
            activityScript.StartActivity();
        }
    }

    /// <summary>
    /// Resets the entire activity
    /// </summary>
    public void ResetActivity()
    {
        if (activityScript != null)
        {
            activityScript.ResetActivity();
        }
    }

    /// <summary>
    /// Handles battery click event
    /// </summary>
    public void OnBatteryClicked()
    {
        if (activityScript != null)
        {
            activityScript.OnBatteryClicked();
        }
    }

    /// <summary>
    /// Handles OK button click for Observation 1
    /// </summary>
    public void OnOkObservation1Clicked()
    {
        if (activityScript != null)
        {
            activityScript.ShowObservation2AfterSpoon();
        }
    }

    /// <summary>
    /// Handles OK button click for Observation 2
    /// </summary>
    public void OnOkObservation2Clicked()
    {
        if (activityScript != null)
        {
           // activityScript.OnOkObservation2Clicked();
        }
    }
    #endregion
}
