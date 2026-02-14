using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager_AMD;

public class Activity_AMD : MonoBehaviour, IActivity
{
    public GameObject ActivityUI;
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public bool InsideActivity;
    public QuizManager_AMD _quizManager;
    public GameObject MassAdjuster;
    public GameObject StoreDataButton;
    public GameObject DipButton;
    public GameObject ObservationButton;
    public Slider MassSlider;
    public GameObject ObservationPanel;
    public GameObject DrippingWater;
    public TMP_Text MassValueText;
    public GameObject ResetActivityButton;
    
    public void StartActivity()
    {
        InsideActivity = true;
        _quizManager.gameObject.SetActive(true);
        _quizManager.Initialize(Activity_Ques_1, OnQues_1_Completed);
        DipButton.SetActive(false);
        StoreDataButton.SetActive(false);
        ObservationPanel.SetActive(false);
        MassSlider.interactable = true;
        ArrowOnAnimComplete.SetActive(false);
        WeighingText.text = "00:00";
        ObservationPanel.SetActive(false);
        Button _observationButton = ObservationButton.GetComponent<Button>();
        _observationButton.GetComponent<Image>().sprite = ButtonSprites[0];
        FindFirstObjectByType<Menu_AMD>().UnBoldMe(_observationButton);
        Quiz2Completed = false;
        ResetActivityButton.SetActive(false);
        WaterCup.SetBlendShapeWeight(0, 100);
        ResetNeedle();
        HeaderPopup.SetActive(false);
    }
    public void ResetActivity()
    {
        WeighingText.text = "00:00";
        ActivityUI.SetActive(false);
        ArrowOnAnimComplete.SetActive(false);
        InsideActivity = false;
        MassAdjuster.SetActive(true);
        DipButton.SetActive(false);
        StoreDataButton.SetActive(false);
        ObservationPanel.SetActive(false);
        MassSlider.interactable = true;
        MassSlider.value = 2f;
        MassValueText.text = 2.ToString();
        GetComponent<Animator>().Play("0");
        ResetNeedle();

        Quiz2Completed = false;
    }

    public List<Question> Activity_Ques_1;
    void OnQues_1_Completed()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = "Set the mass of an object";
        AudioManager_AMD.instance.Play(7);
        ActivityUI.SetActive(true);
        DipButton.GetComponent<Button>().interactable = true;
    }
    [Header("Yat------")]
    public TMP_Text testText;
    public void OnMassSet()
    {
        //if (LanguageController.instance.Language == Language.English)
        //{
        //    HeaderText.text = "Click the dip button.";
        //}
        //if (LanguageController.instance.Language == Language.Gujrathi)
        //{
        //    HeaderText.text = "ડુબાડવું બટન પર ક્લિક કરો.";
        //}
        Debug.Log("Yat jjjjjjj");
        HeaderPopup.SetActive(false);
        HeaderPopup.SetActive(true);
        //HeaderText.text="Click the dip button.";
        LocalizationManager.instance.SetLocalizedText(HeaderText, "Click the dip button.");
        //HeaderText.text = LocalizationManager.instance.GetTranslationStrict("Click the dip button.", Language.English, LocalizationManager.instance.currentLanguage);
        testText.text = "Click the dip button.";
        AudioManager_AMD.instance.Play(7);
        DipButton.SetActive(true);
    }

    
    float GetWeightInAir()
    {
        return MassSlider.value * 9.8f;
    }
    float GetWeightOfDisplacedWater()
    {
        return 2.94f * MassSlider.value;
    }
    float GetWeightInWater()
    {
        return GetWeightInAir() - GetWeightOfDisplacedWater();
    }
    public List<GameObject> Weights;
    public void OnMassValueChanged()
    {
        float roundedValue = Mathf.Round(MassSlider.value / 2f) * 2f;
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        roundedValue = Mathf.Clamp(roundedValue, 2f, 10f);
        MassSlider.value = roundedValue;
        MassValueText.text = roundedValue.ToString();
        DipButton.SetActive(true);
        int activeCount = ((int)roundedValue - 2) / 2; // Convert value to index (0-4)
        foreach (GameObject weight in Weights)
        {
            weight.SetActive(false);
        }

        for (int i = 0; i < activeCount; i++)
        {
            Weights[i].SetActive(true);
        }

        OnMassSet();
    }
    public List<Question> Activity_Ques_2;
    public void OnClickDipButton()
    {
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        MassSlider.interactable = false;
        //DipButton.GetComponent<Button>().interactable = false;
        DipButton.SetActive(false );
        MassAdjuster.SetActive(false);
        HeaderPopup.SetActive(false);
        _quizManager.gameObject.SetActive(true);
        _quizManager.Initialize(Activity_Ques_2, OnQues_2_Completed);
        WeighingText.text = "00:00";
    }
    public GameObject ArrowOnAnimComplete;
    public void ResetAnimation()
    {
        GetComponent<Animator>().Play("0");
        ArrowOnAnimComplete.SetActive(true);
        ResetNeedle();
        Beaker.GetComponent<OnModelClick>().Interactable = true;
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the beaker.";
        AudioManager_AMD.instance.Play(7);
    }
    public void ResetNeedle()
    {
        // Kill tween so it doesn’t animate anymore
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        // Instantly reset rotation to zero
        needle.localRotation = Quaternion.Euler(0, 0, 0);
    }
    public TMP_Text WeighingText;
    public SkinnedMeshRenderer WaterCup;
    public void ResetAnim_2()
    {
        Beaker.GetComponent<OnModelClick>().Interactable = true;
        DipButton.SetActive(false);
        WeighingText.text = GetWeightOfDisplacedWater().ToString();
        _quizManager.gameObject.SetActive(true);
        _quizManager.Initialize(Activity_Ques_3, OnQues_3_Completed);
    }
    public void FillWater()
    {
        StartCoroutine(SmoothBlendShapeTransition(1));
    }

    private IEnumerator SmoothBlendShapeTransition(float duration)
    {
        // Get the current blend shape weight
        float startWeight = WaterCup.GetBlendShapeWeight(0);
        // Calculate the target blend shape weight based on the slider
        float targetWeight = 100f - 10f * MassSlider.value;

        float elapsedTime = 0f;

        // Interpolate over time
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            // Calculate the interpolation factor (0 to 1)
            float t = Mathf.Clamp01(elapsedTime / duration);
            // Optionally apply easing for smoother transitions
            float smoothedT = Mathf.SmoothStep(0f, 1f, t);
            // Interpolate the blend shape weight
            float currentWeight = Mathf.Lerp(startWeight, targetWeight, smoothedT);
            // Apply the new weight
            WaterCup.SetBlendShapeWeight(0, currentWeight);

            yield return null; // Wait for the next frame
        }

        // Ensure the final weight is exact to avoid floating-point errors
        WaterCup.SetBlendShapeWeight(0, targetWeight);
    }
    bool Quiz2Completed;
    [Header("Needle---")]
    public Transform needle;
    public float maxWeight = 120f;
    public float minWeight = 0f;
    private float degreesPerReading = 360f / 120f;

    public float animationTime = 1f; // seconds for needle to move
    private void OnQues_2_Completed()
    {
        GetComponent<Animator>().enabled = true;
        GetComponent<Animator>().Play("DripAnimation");
        SetWeight(GetWeightInAir());
        Quiz2Completed = true;
    }
    private Tween currentTween;
    public void SetWeight(float weight)
    {
        // Clamp weight
        weight = Mathf.Clamp(weight, minWeight, maxWeight);

        // Convert to angle
        float reading = (weight / maxWeight) * 120f;
        float targetAngle = reading * degreesPerReading;
        Debug.Log($"<Color=yellow>Yat TargetAngle: {targetAngle}</color>");
        // Kill previous tween if still running
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();

        // Use DOTween to animate needle rotation
        currentTween = needle.DOLocalRotate(
            new Vector3(0, 0, -targetAngle),   // rotation target
            animationTime,                     // duration
            RotateMode.FastBeyond360                    // smooth rotation
        ).SetEase(Ease.OutQuad);               // easing for smooth movement
    }

    public GameObject Beaker;
    public void OnClickBeaker()
    {
        StartCoroutine(ClickedOnBeacker());
    }

    public Transform buttonUI;
    IEnumerator ClickedOnBeacker()
    {
        if (!Quiz2Completed) yield break;
        //yield return new WaitForSeconds(0.1f);
        if (buttonUI.gameObject.activeInHierarchy)
            yield break ;
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        GetComponent<Animator>().enabled = true;
        GetComponent<Animator>().Play("WeightBeaker");
        Beaker.GetComponent<OnModelClick>().Interactable = false;
        ArrowOnAnimComplete.SetActive(false);
        HeaderPopup.SetActive(false);
    }
    public void OnClickObservationTableButton()
    {
        Button _observationButton = ObservationButton.GetComponent<Button>();
        if (_observationButton.GetComponent<Image>().sprite == ButtonSprites[0] && InsideActivity)
        {
            ObservationPanel.SetActive(true);
            _observationButton.GetComponent<Image>().sprite = ButtonSprites[1];
            _quizManager.gameObject.SetActive(false);
            FindFirstObjectByType<Menu_AMD>().BoldMe(_observationButton);
            FindFirstObjectByType<Menu_AMD>().UnBoldMe(FindFirstObjectByType<Menu_AMD>().QuizButton);
            ResetActivityButton.SetActive(true);
        }
        else
        {
            ObservationPanel.SetActive(false);
            _observationButton.GetComponent<Image>().sprite = ButtonSprites[0];
            FindFirstObjectByType<Menu_AMD>().UnBoldMe(_observationButton);
        }
    }

    public GameObject ObservationPrefab;
    public GameObject ObservationParent;
    public Sprite[] ButtonSprites;
    public void OnClickStoreDataButton()
    {
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        HeaderPopup.SetActive(false);
        StoreDataButton.SetActive(false);
        if(!ObservationPanel.activeInHierarchy)
        {
            OnClickObservationTableButton();
        }
        if(ObservationParent.transform.childCount < 5)
        {
            GameObject o = Instantiate(ObservationPrefab, ObservationParent.transform, false);
            o.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = GetWeightInAir().ToString();
            o.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = GetWeightOfDisplacedWater().ToString();
            o.transform.GetChild(2).GetChild(0).GetComponent<TMP_Text>().text = GetWeightInWater().ToString();
        }
    }

    public void CleanTable()
    {
        foreach (Transform item in ObservationParent.transform) 
        {
            Destroy(item.gameObject);
        }
    }

    private void OnQues_3_Completed()
    {
        _quizManager.gameObject.SetActive(true);
        _quizManager.Initialize(Activity_Ques_4, OnQues_4_Completed);
    }

    private void OnQues_4_Completed()
    {
        StoreDataButton.SetActive(true);
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the store Data.";
        AudioManager_AMD.instance.Play(7);
    }

    public List<Question> Activity_Ques_3;
    public List<Question> Activity_Ques_4;

    #region Utility
    public GameObject InfoPrefab;
    
    public void SetLabelInfoText(string _mesg, string _mesg1)
    {
        Transform t = GameObject.Find("Canvas").transform;
        ClearAllPreviousLabelInfos();
        if (!string.IsNullOrEmpty(_mesg))
        {
            InfoPrefab.SetActive(true);
            InfoPrefab.GetComponent<LabelBoxHandler>().Initialise(_mesg , _mesg1);
        }
    }

    public void ClearAllPreviousLabelInfos()
    {
        LabelBoxHandler[] allLabels = FindObjectsByType<LabelBoxHandler>(FindObjectsSortMode.None);
        if (allLabels.Length > 0)
        {
            for (int i = 0; i < allLabels.Length; i++)
            {
                allLabels[i].gameObject.SetActive(false);
                //Destroy(allLabels[i].gameObject);
            }
        }

        //InfoPrefab.SetActive(false); 
    }
    #endregion
}