using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;

public class Activity_KE : MonoBehaviour, IActivity
{
    public GameObject ActivityUI;
    public GameObject HeaderPopup;
    public TMP_Text HeaderPopupText;
    public GameObject QuizPanel;
    public GameObject ObservationPanel;
    public GameObject ObservationPrefab;
    public Transform ObservationParent;
    public List<Question> ActivityStartQuestions;

    #region Observation Button Handling
    public Button ObservationTableButton;
    public Sprite[] ButtonSprites;
    public void OnClickObservationTable()
    {
        if (ObservationParent.transform.childCount == 0 || !inActivity) return;
        if(ObservationTableButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            ObservationTable.SetActive(true);
            ObservationTableButton.GetComponent<Image>().sprite = ButtonSprites[1];
            ObservationTableButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Bold;
            QuizPanel.SetActive(false);
        }
        else
        {
            ObservationTable.SetActive(false);
            ObservationTableButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Normal;
            ObservationTableButton.GetComponent<Image>().sprite = ButtonSprites[0];
        }
    }
    #endregion

    private void Start()
    {
        WeightSlider.minValue = 200;
        WeightSlider.maxValue = 2000;
        WeightSlider.wholeNumbers = true; // Ensures integer values
        WeightSlider.value = 200; // Starting value
    }
    bool inActivity;
    public void StartActivity()
    {
        //Start the activity
        ResetActivity();
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(ActivityStartQuestions, OnAnswerGiven);
        inActivity = true;
    }
    void OnAnswerGiven()
    {
        ActivityUI.SetActive(true);
        HeaderPopup.SetActive(true);
        HeaderPopupText.text = "Click on the slider to adjust the mass on the pan, then click the start button.";
    }
    public GameObject StartButton;
    public GameObject ResetButton;
    public float ActivityTime;
    public Slider WeightSlider;
    public float MaxWeight;
    private float CurrentWeight;
    public TMP_Text WeightValueText;
    public Transform WeightsParent;
    public void OnWeightValueChanged()
    {
        float snappedValue = Mathf.Round(WeightSlider.value / 200f) * 200f;
        WeightSlider.value = Mathf.Clamp(snappedValue, WeightSlider.minValue, WeightSlider.maxValue);
        CurrentWeight = WeightSlider.value;
        WeightValueText.text = CurrentWeight.ToString("F0");
        StartButton.SetActive(true);
        float percent = (CurrentWeight / MaxWeight) * 13;
        foreach(Transform t in WeightsParent)
        {
            t.gameObject.SetActive(false);
        }
        for(int i = 0; i < percent; i++)
        {
            WeightsParent.transform.GetChild(i).gameObject.SetActive(true);
        }
    }

    public List<Coroutine> AllRoutines = new List<Coroutine>();

    IEnumerator WaitAndRun(System.Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
    }


    public Animator animator;
    public void OnClick_StartButton()
    {
        WeightSlider.interactable = false;
        StartButton.SetActive(false);
        ResetButton.SetActive(true);
        HeaderPopup.SetActive(false);
        float percent = 100 * (WeightSlider.value / MaxWeight);
        float animationTime = 1f + (percent / 100f) * 5f;
        Coroutine cr = StartCoroutine(WaitAndRun(() => StoreDataButton.SetActive(true), animationTime));

        //Need to run the animator for (1second + above percent of 5 seconds)
        RunWeightAnimation();
    }

    public void RunWeightAnimation()
    {
        float percent = 100 * (WeightSlider.value / MaxWeight);
        float animationTime = 1f + (percent / 100f) * 5f; // 1 second base + percentage of 5 seconds

        // Reset animation to start
        animator.speed = 1f; // Reset speed to normal
        animator.Play("Drag", 0, 0f); // Play from start (0f normalized time)
        animator.enabled = true; // Enable the animator

        // Store the coroutine so it can be stopped if needed
        Coroutine animationRoutine = StartCoroutine(WaitAndRun(() =>
        {
            animator.enabled = false;
            if(ObservationParent.transform.childCount == 0)
            {
                ObservationPanel.SetActive(true);
            }
        }, animationTime));

        AllRoutines.Add(animationRoutine);
    }

    public GameObject StoreDataButton;
    public GameObject ObservationTable;
    public void OnClick_StoreDataButton()
    {
        StoreDataButton.SetActive(false);
        //Add data from here
        GameObject d = Instantiate(ObservationPrefab, ObservationParent.transform, false);
        d.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = $"{WeightSlider.value * 0.002f}";
        d.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = $"{WeightSlider.value * 0.01f}";
        InActivityReset();
        if (!ObservationTable.activeInHierarchy)
        {
            OnClickObservationTable();
        }
    }

    public void ResetActivity()
    {
        //Resets the activity
        ActivityUI.SetActive(false);
        HeaderPopup.SetActive(false);
        QuizPanel.SetActive(false);
        if(ObservationTable.activeInHierarchy)
        {
            OnClickObservationTable();
        }
        InActivityReset();
        inActivity = false;
    }

    public void InActivityReset()
    {
        if (AllRoutines.Count != 0)
        {
            foreach (var cr in AllRoutines)
            {
                StopCoroutine(cr);
            }
        }

        WeightSlider.interactable = true;
        StartButton.SetActive(false);
        StoreDataButton.SetActive(false);
        ResetButton.SetActive(false);
        WeightSlider.value = 0;
        WeightValueText.text = "0";
        if (animator != null && animator.enabled)
        {
            animator.Play("Drag", 0, 0f);
            animator.Update(0f);
            animator.enabled = false;
        }
    }
}
