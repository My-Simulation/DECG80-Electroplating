using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager_MOT;

public class Activity_MOT : MonoBehaviour, IActivity
{
    public GameObject InfoPrefab;
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public Animator animator;

    public QuizManager_MOT quizManager;

    public List<Question> ActivityQues_1;
    public List<Question> ActivityQues_2;
    public List<Question> ActivityQues_3;

    public GameObject ActivityUI;
    public Button ClinicalButton;
    public Button LaboratoryButton;

    public List<string> AnimationStates;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void StartActivity()
    {
        inResetState = false;
        ActivityUI.SetActive(true);
        ClinicalButton.gameObject.SetActive(true);
        LaboratoryButton.gameObject.SetActive(true);
    }
    bool MeasuringWithLab;
    public void OnClickStartWithClinical()
    {
        inResetState = false;
        MeasuringWithLab = false;
        ClinicalButton.gameObject.SetActive(false);
        LaboratoryButton.gameObject.SetActive(false);
        quizManager.gameObject.SetActive(true);
        quizManager.Initialize(ActivityQues_1, OnQues_1_Completed);
    }
    public void OnClickStartWithLab()
    {
        inResetState = false;
        MeasuringWithLab = true;
        ClinicalButton.gameObject.SetActive(false);
        LaboratoryButton.gameObject.SetActive(false);
        quizManager.gameObject.SetActive(true);
        quizManager.Initialize(ActivityQues_2, OnQues_2_Completed);
    }

    private void OnQues_2_Completed()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on any beaker";
        canMeasure = true;
    }

    public GameObject DescriptionBox;
    public TMP_Text DescriptionText;
    public Button DescriptionOkButton;
    private void OnQues_1_Completed()
    {
        DescriptionBox.SetActive(true);
        DescriptionText.text = ActivityQues_1[0].observation;
        DescriptionOkButton.onClick.RemoveAllListeners();
        DescriptionOkButton.onClick.AddListener(() =>
        {
            DescriptionBox.SetActive(false);
            OnClickOkayOnDescriptionBox();
        });
    }

    public GameObject ArrowOnWarmBeaker;

    public Button ResetButton;

    public void OnClickOkayOnDescriptionBox()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the beaker with warm water.";
        canMeasure = true;
        ArrowOnWarmBeaker.SetActive(true);
    }
    bool inResetState;
    public void ResetActivity()
    {
        inResetState = true;
        ClinicalButton.gameObject.SetActive(false);
        LaboratoryButton.gameObject.SetActive(false);
        ResetButton.gameObject.SetActive(false);
        animator.Play("EMPTY");
        canMeasure = false;
        ArrowOnWarmBeaker.SetActive(false);
        ResetButton.gameObject.SetActive(false);
        HeaderPopup.SetActive(false);
    }
    public void SoftReset()
    {
        inResetState = true;
        ClinicalButton.gameObject.SetActive(true);
        LaboratoryButton.gameObject.SetActive(true);
        animator.Play("EMPTY");
        canMeasure = false;
        ArrowOnWarmBeaker.SetActive(false);
        ResetButton.gameObject.SetActive(false);
    }
    string stateName = "EMPTY";
    public GameObject ClinicalCam;
    public GameObject LaboCam;
    public GameObject MainCam;
    public void StartMeasuring(int index)
    {
        if(MeasuringWithLab && index == 0)
        {
            index = 6;
        }
        else if(!MeasuringWithLab && index != 0)
        {
            return;
        }
        HeaderPopup.SetActive(false);
        if(canMeasure)
        {
            if (MeasuringWithLab)
            {
                LaboCam.SetActive(true);
                //MainCam.gameObject.SetActive(false);
            }
            else
            {
                ClinicalCam.SetActive(true);
                //MainCam.gameObject.SetActive(false);
            }
            string state = AnimationStates[index];
            stateName = state;
            if (!string.IsNullOrEmpty(state))
            {
                animator.Play(state);
                canMeasure = false;
                StartCoroutine(WaitForFinish());
            }
        }
    }
    public void MeasureForQuizQuestion()
    {
        string state = AnimationStates[3];
        stateName = state;
        if (!string.IsNullOrEmpty(state))
        {
            animator.Play(state);
            canMeasure = false;
            LaboCam.SetActive(true);
            StartCoroutine(WaitForQuizAnimation());
        }
    }

    IEnumerator WaitForQuizAnimation()
    {
        yield return null;
        while (animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }
    }
    public void ResetAnimationState()
    {
        string state = AnimationStates[5];
        animator.Play(state);
        LaboCam.SetActive(false);
    }
    bool canMeasure;
    IEnumerator WaitForFinish()
    {
        yield return null;
        while (animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }
        if(!inResetState)
        {
            if (MeasuringWithLab)
            {
                quizManager.gameObject.SetActive(true);
                quizManager.Initialize(ActivityQues_3, OnQues_3_Completed);
            }
            else
            {
                ResetButton.gameObject.SetActive(true);
            }
            if (MeasuringWithLab)
            {
                LaboCam.SetActive(false);
                MainCam.gameObject.SetActive(true);
            }
            else
            {
                ClinicalCam.SetActive(false);
                MainCam.gameObject.SetActive(true);
            }
        }
    }

    private void OnQues_3_Completed()
    {
        DescriptionBox.SetActive(true);
        DescriptionText.text = ActivityQues_3[0].observation;
        DescriptionOkButton.onClick.RemoveAllListeners();
        DescriptionOkButton.onClick.AddListener(() =>
        {
            DescriptionBox.SetActive(false);
            OnClickOkayOnDescriptionBox2();
            ResetButton.gameObject.SetActive(true);
        });
    }
    void OnClickOkayOnDescriptionBox2()
    {
        ResetButton.gameObject.SetActive(true);
    }
    #region Utility
    public void SetLabelInfoText(string _mesg)
    {
        Transform t = GameObject.Find("Canvas").transform;
        ClearAllPreviousLabelInfos();
        if (!string.IsNullOrEmpty(_mesg))
        {
//            Instantiate(InfoPrefab, t, false).GetComponent<LabelBoxHandler>().Initialise(_mesg);
        }
    }

    public void ClearAllPreviousLabelInfos()
    {
        LabelBoxHandler[] allLabels = FindObjectsByType<LabelBoxHandler>(FindObjectsSortMode.None);
        if (allLabels.Length > 0)
        {
            for (int i = 0; i < allLabels.Length; i++)
            {
                Destroy(allLabels[i].gameObject);
            }
        }
    }
    #endregion
}