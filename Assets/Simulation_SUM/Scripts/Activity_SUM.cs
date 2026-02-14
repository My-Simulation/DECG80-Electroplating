using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager_SUM;
using Image = UnityEngine.UI.Image;

public class Activity_SUM : MonoBehaviour,IActivity
{
    //All Types of measurement
    public string measuringObjectName;
    public string measuringToolName;

    public List<string> MeasuredSets = new List<string>();
    [SerializeField] GameObject ActivityUI;
    public List<Question> ActivityQuestion;
    public GameObject QuizObservation;
    public TMP_Text QuizObservationText;
    bool insideActivity;
    public void StartActivity()
    {
        MeasuredSets.Clear();
        ActivityUI.SetActive(true);
        HeaderPopup.SetActive(true);
        HeaderText.text = "Select an object to measure its length.";
        AudioManager_SUM.instance.Play(8);
        insideActivity = true;
        ObjectDropdown.CanUse = true;
        ToolDropdown.CanUse = false;
    }

    public void ResetActivity()
    {
        MeasuredSets.Clear();
        ActivityUI.SetActive(false);
        ObjectDropdown.SetSelection(-1);
        ToolDropdown.SetSelection(-1);
        HeaderPopup.SetActive(false);
        ObservationPanel.SetActive(false);
        ObservationButton.GetComponent<Image>().sprite = ButtonSprites[0];
        FindFirstObjectByType<MenuController_SUM>().UnBoldMe(ObservationButton);
        insideActivity = false;
        foreach(var a in ArrowBooks)
        {
            a.SetActive(false);
        }
        foreach (var a in ArrowTables)
        {
            a.SetActive(false);
        }
        animator.Play(DEFAULT_STATE);
    }
    public Button ObservationButton;
    public Sprite[] ButtonSprites;
    public void OnClick_ObservationButton()
    {
        if (!insideActivity) return;
        if (ObservationButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            ObservationButton.GetComponent<Image>().sprite = ButtonSprites[1];
            ObservationPanel.SetActive(true);
            FindFirstObjectByType<MenuController_SUM>().BoldMe(ObservationButton);
        }
        else
        {
            ObservationButton.GetComponent<Image>().sprite = ButtonSprites[0];
            ObservationPanel.SetActive(false);
            FindFirstObjectByType<MenuController_SUM>().UnBoldMe(ObservationButton);
        }
    }

    public GameObject ObservationPanel;
    public GameObject ObservationPrefab;
    public Transform ObservationParent;
    public void ClearOldData()
    {
        if (ObservationParent.transform.childCount >= 6)
        {
            Destroy(ObservationParent.transform.GetChild(0).gameObject);
        }
    }
    public void OnClickStoreDataButton()
    {
        StoreDataButton.SetActive(false);
        if (ObservationParent.transform.childCount >= 6)
        {
            Destroy(ObservationParent.transform.GetChild(0).gameObject);
        }
        if (ObservationParent.transform.childCount < 6)
        {
            GameObject d = Instantiate(ObservationPrefab, ObservationParent, false);
            int objectIndex = ObjectDropdown.GetCurrentIndex();
            int toolIndex = ToolDropdown.GetCurrentIndex();
            int length = 0;
            if(objectIndex == 0)
            {
                d.transform.GetChild(0).GetComponent<TMP_Text>().text = "Book";//Measurement
            }
            else
            {
                d.transform.GetChild(0).GetComponent<TMP_Text>().text = "Table";//Measurement
            }
            if(toolIndex == 0)
            {
                d.transform.GetChild(1).GetComponent<TMP_Text>().text = "Scale";//Measuring tool
                if(objectIndex == 0)
                {
                    length = 1;
                }
                else
                {
                    length = 3;
                }
            }
            else if(toolIndex == 1)
            {
                d.transform.GetChild(1).GetComponent<TMP_Text>().text = "Eraser";//Measuring tool
                if (objectIndex == 0)
                {
                    length = 3;
                }
                else
                {
                    length = 9;
                }
            }
            else if (toolIndex == 2)
            {
                d.transform.GetChild(1).GetComponent<TMP_Text>().text = "Hand";//Measuring tool
                if (objectIndex == 0)
                {
                    length = 2;
                }
                else
                {
                    length = 5;
                }
            }
            d.transform.GetChild(2).GetComponent<TMP_Text>().text = length.ToString();//Measured length
            ResetActivity();
            StartActivity();
            if (!ObservationPanel.activeInHierarchy)
            {
                OnClick_ObservationButton();
            }
        }
        ClearSelections();
        //Invoke(nameof(SetLate), 0.1f);
    }
    void SetLate()
    {
        
    }

    public void StartMeasuring(int index)
    {
        PlayAnimationByIndex(index);
        HeaderPopup.SetActive(false);
    }
    public GameObject StoreDataButton;
    public void OnMeasuringFinish(int index)
    {
        ShowLastQuiz();
    }
    public QuizManager_SUM quiz;
    public void ShowLastQuiz()
    {
        quiz.gameObject.SetActive(true);
        quiz.Initialize(ActivityQuestion, OnQuizFinish);
    }
    void OnQuizFinish()
    {
        QuizObservation.SetActive(true);
        QuizObservationText.text = "<b>Obsevation</b><br>The size of an eraser is not fixed worldwide. Erasers come in different shapes and sizes, and their measurements can vary. Only standard units of measurement like centimetres (cm) and meters (m) are the same everywhere.";
    }
    public void OnObservationClose()
    {
        StoreDataButton.SetActive(true);
    }
    public Animator animator;
    public string[] stateNames = new string[]
    {
        "ERASER-TABLE",
        "SCALE-BOOK",
        "SCALE-TABLE",
        "HAND-TABLE",
        "HAND-BOOK"
    };
    private const string DEFAULT_STATE = "Empty";
    /// <summary>
    /// Plays an animation based on the given index and returns to the default state after it finishes.
    /// </summary>
    /// <param name="index">The index of the animation to play (0 to stateNames.Length - 1).</param>
    public void PlayAnimationByIndex(int index)
    {
        // Check if the index is valid
        if (index < 0 || index >= stateNames.Length)
        {
            Debug.LogError($"Index {index} is out of range. Valid range: 0 to {stateNames.Length - 1}");
            return;
        }

        // Ensure the Animator is assigned and the GameObject is active
        if (animator == null || !animator.isActiveAndEnabled)
        {
            Debug.LogError("Animator is not assigned or GameObject is not active.");
            return;
        }

        // Get the state name from the array
        string stateName = stateNames[index];

        // Play the animation state
        animator.Play(stateName);

        // Start coroutine to wait for the animation to finish
        StartCoroutine(WaitForAnimationToFinish(stateName));
    }

    /// <summary>
    /// Coroutine that waits for the animation to finish and then plays the default state.
    /// </summary>
    /// <param name="stateName">The name of the state being played.</param>
    private IEnumerator WaitForAnimationToFinish(string stateName)
    {
        // Wait until the animator is playing the desired state
        yield return null; // Wait one frame to ensure the state has started

        // Wait while the current state is the one we played and hasn't finished
        while (animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }

        // Once the animation finishes, return to the default state
        animator.Play(DEFAULT_STATE);
    }
    /// <summary>
    /// Call when the measuring for something is completed
    /// </summary>
    public void ClearSelections()
    {
        ObjectDropdown.SetSelection(-1);
        ToolDropdown.SetSelection(-1);
        measuringObjectName = "";
        measuringToolName = "";
    }

    #region Utility
    public MultiCustomDropdown ObjectDropdown;
    public void OnObjectNameChanged()
    {

        measuringObjectName = ObjectDropdown.GetCurrentValue();
        ActivateArrowBasedOnSelection();
        if(!string.IsNullOrEmpty(measuringObjectName))
        {
            HeaderPopup.SetActive(true);
            HeaderText.text = "Select measuring tool.";
            AudioManager_SUM.instance.Play(9);
            ObjectDropdown.CanUse = false;
            ToolDropdown.CanUse = true;
        }
    }

    public MultiCustomDropdown ToolDropdown;
    public void OnToolNameChanged()
    {
        measuringToolName = ToolDropdown.GetCurrentValue();
        ActivateArrowBasedOnSelection();
    }

    public GameObject[] ArrowBooks;
    public GameObject[] ArrowTables;
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public void ActivateArrowBasedOnSelection()
    {
        if(!string.IsNullOrEmpty(measuringObjectName) && !string.IsNullOrEmpty(measuringToolName))
        {
            if(ObservationPanel.activeInHierarchy)
            {
                OnClick_ObservationButton();
            }
            //When Both Are Chosen Set Their Arrow
            int objectIndex = ObjectDropdown.GetCurrentIndex();
            int toolIndex = ToolDropdown.GetCurrentIndex();
            foreach(var a in ArrowTables)
            {
                a.SetActive(false);
            }
            foreach(var a in ArrowBooks)
            {
                a.SetActive(false);
            }
            if(objectIndex == 0)
            {
                //For Book
                ArrowBooks[toolIndex].SetActive(true);
                HeaderPopup.SetActive(true);
                HeaderText.text = "Click on the highlighted object.";
                ToolDropdown.CanUse = false;
                ObjectDropdown.CanUse = false;
                AudioManager_SUM.instance.Play(0);
            }
            else if(objectIndex == 1)
            {
                //For Table
                ArrowTables[toolIndex].SetActive(true);
                HeaderPopup.SetActive(true);
                AudioManager_SUM.instance.Play(0);
                HeaderText.text = "Click on the highlighted object.";
                ToolDropdown.CanUse = false;
                ObjectDropdown.CanUse = false;
            }
        }
    }
    #endregion
}
