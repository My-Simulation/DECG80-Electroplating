using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static QuizManager_AMD;

public class Activity_LikeCharges : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public GameObject messagePanel;
    public TMP_Text messageText;
    public Button okButton;

    public GameObject QuizPanel;
    public List<Question> Question1OnActivity1Finish; // Quiz after first experiment (refills)
    public List<Question> Question2OnActivity1Finish; // Quiz after third experiment (refill + balloon)

    public GameObject arrowPointer1; // Arrow to highlight clickable object
    public GameObject arrowPointer2; // Arrow to highlight clickable object
    public GameObject arrowPointer3; // Arrow to highlight clickable object
    #endregion

    #region Interaction Elements - Three Separate Setups
    // Experiment 1: Two refills + polythene
    public GameObject refillSetup;           // Parent for entire first experiment

    public Animator refillRubAnimator;

    // Experiment 2: Two balloons + wool
    public GameObject balloonSetup;          // Parent for second experiment
  
    public Animator balloonRubAnimator;

    // Experiment 3: One balloon + one refill + wool
    public GameObject attractionSetup;       // Parent for third experiment
   
    public Animator attractionAnimator;
    #endregion

    #region State Management
    private enum ActivityStep
    {
        IntroRefill,         // Click on refill
        ShowQuiz1,           // After refill animation
        ShowMessage1,        // After quiz1
        IntroBalloon,        // Click on woollen cloth
        ShowMessage2,        // After balloon animation (no quiz)
        IntroAttraction,     // Click on refill
        ShowQuiz2,           // After attraction animation
        ShowMessage3,        // After quiz2
        Finished             // Final message
    }

    private ActivityStep currentStep = ActivityStep.IntroRefill;
    public bool isActivityTabActive = false;
    #endregion

    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;
        ShowInstruction(1);
        PlayVO(23);
        HighlightRefill();
        ShowSetup(refillSetup);
    }

    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
        instructionPanel.SetActive(false);
    }

    private void ResetAllStates()
    {
        currentStep = ActivityStep.IntroRefill;

        CancelInvoke();

        StopAllCoroutines();

        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        QuizPanel.SetActive(false);
        okButton.gameObject.SetActive(false);

        arrowPointer1.SetActive(false);
        arrowPointer2.SetActive(false);
        arrowPointer3.SetActive(false);

        // Hide all setups
        HideAllSetups();

        // Reset animators
        if (refillRubAnimator) refillRubAnimator.Rebind();
        if (balloonRubAnimator) balloonRubAnimator.Rebind();
        if (attractionAnimator) attractionAnimator.Rebind();

        if (refillRubAnimator) refillRubAnimator.Play("Idle");
        if (balloonRubAnimator) balloonRubAnimator.Play("Idle");
        if (attractionAnimator) attractionAnimator.Play("Idle");

        ShowInstruction(1);
       // PlayVO(1);
    }
    #endregion

    #region Setup Control
    private void ShowSetup(GameObject setup)
    {
        HideAllSetups();
        if (setup) setup.SetActive(true);
    }

    private void HideAllSetups()
    {
        if (refillSetup) refillSetup.SetActive(false);
        if (balloonSetup) balloonSetup.SetActive(false);
        if (attractionSetup) attractionSetup.SetActive(false);
    }
    #endregion

    #region Interaction Handlers
    public void OnRefillClicked()
    {
        if (currentStep != ActivityStep.IntroRefill) return;

        arrowPointer1.SetActive(false);
        instructionPanel.SetActive(false);
       // polytheneSheet.SetActive(true);

        refillRubAnimator.Play("RubRefills");

        Invoke("ShowQuiz1", 7f); // Adjust delay to match animation length
        currentStep = ActivityStep.ShowQuiz1;
    }

    public void OnWoollenClothClicked()
    {
        if (currentStep != ActivityStep.IntroBalloon) return;

        arrowPointer2.SetActive(false);
        instructionPanel.SetActive(false);
       // woollenCloth.SetActive(true);

        balloonRubAnimator.Play("RubBalloons");

        Invoke("ShowMessage2", 5.5f);
        currentStep = ActivityStep.ShowMessage2;
    }

    public void OnRefillForAttractionClicked()
    {
        if (currentStep != ActivityStep.IntroAttraction) return;

        arrowPointer3.SetActive(false);
        instructionPanel.SetActive(false);
        //attractionWool.SetActive(true);

        attractionAnimator.Play("RefillAttractsBalloon");

        Invoke("ShowQuiz2", 5f);
        currentStep = ActivityStep.ShowQuiz2;
    }
    #endregion

    #region Flow Control
    private void ShowQuiz1()
    {
        DisplayQuestion(Question1OnActivity1Finish, OnQuiz1Complete);
    }

    private void OnQuiz1Complete()
    {
        QuizPanel.SetActive(false);
        ShowMessage(1);
        PlayVO(24);
        currentStep = ActivityStep.ShowMessage1;
    }

    private void ShowMessage2()
    {
       // ShowSetup(balloonSetup);
        ShowMessage(2);
        PlayVO(26);
        currentStep = ActivityStep.ShowMessage2;
    }

    private void ShowQuiz2()
    {
        DisplayQuestion(Question2OnActivity1Finish, OnQuiz2Complete);
    }

    private void OnQuiz2Complete()
    {
        QuizPanel.SetActive(false);
        ShowMessage(3);
        PlayVO(28);
        currentStep = ActivityStep.ShowMessage3;
    }

    public void OnOkClicked()
    {
        switch (currentStep)
        {
            case ActivityStep.ShowMessage1:
                messagePanel.SetActive(false);
                instructionPanel.SetActive(true);
                ShowInstruction(2);
                PlayVO(25);
                ShowSetup(balloonSetup);
                HighlightWoollenCloth();
                currentStep = ActivityStep.IntroBalloon;
                break;

            case ActivityStep.ShowMessage2:
                messagePanel.SetActive(false);
                instructionPanel.SetActive(true);
                ShowInstruction(3);
                PlayVO(27);
                ShowSetup(attractionSetup);
                HighlightRefillForAttraction();
                currentStep = ActivityStep.IntroAttraction;
                break;

            case ActivityStep.ShowMessage3:
                messagePanel.SetActive(false);
                instructionPanel.SetActive(true);
                ShowInstruction(4);
                PlayVO(29);
                currentStep = ActivityStep.Finished;
                break;
        }
    }
    #endregion

    #region Visual Updates
    private void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        QuizPanel.SetActive(false);

        string text = num switch
        {
            1 => "Click on ball pen refill.",
            2 => "Click on the woollen cloth.",
            3 => "Click on ball pen refill.",
            4 => "The experiment is complete. Click on the bottom left corner of your screen for more.",
            _ => ""
        };
        instructionText.text = text;
    }

    private void ShowMessage(int num)
    {
        instructionPanel.SetActive(false);
        messagePanel.SetActive(true);
        okButton.gameObject.SetActive(true);

        string text = num switch
        {
            1 => "When two similar objects are rubbed with the same material, they acquire similar types of charges. Such similarly charged objects repel each other.",
            2 => "After rubbing with the same material, both balloons acquire like charges and move away from each other.",
            3 => "The balloon and refill acquire opposite charges when they are rubbed with the woollen cloth. Due to these opposite charges. A charged refill attracts a charged balloon.",
            _ => ""
        };
        messageText.text = text;
    }

    private void HighlightRefill()
    {
        arrowPointer1.SetActive(true);
       // arrowPointer.transform.position = ballPenRefill1.transform.position + Vector3.up * 0.5f;
    }

    private void HighlightWoollenCloth()
    {
        arrowPointer2.SetActive(true);
       // arrowPointer.transform.position = woollenCloth.transform.position + Vector3.up * 0.5f;
    }

    private void HighlightRefillForAttraction()
    {
        arrowPointer3.SetActive(true);
       // arrowPointer.transform.position = attractionRefill.transform.position + Vector3.up * 0.5f;
    }
    #endregion

    #region Quiz System
    private void DisplayQuestion(List<Question> questionList, Action onFinish)
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager_AMD>().Initialize(questionList, onFinish);
    }
    #endregion

    #region Audio
    private void PlayVO(int num)
    {
        Debug.Log($"Playing VO{num}");
        AudioManager_AMD.instance.Play(num);
        // Replace with your actual AudioManager
        // AudioManager.instance.Play("VO" + num);
    }
    #endregion
}