using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static QuizManager;

public class Activity_TTO : MonoBehaviour, IActivity
{
    public List<GameObject> AllElements;
    public int ActiveElementIndex;
    public GameObject LightArrow;
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public bool IsInPracticeMode;
    public GameObject MaterialDropdown;
    public void StartActivity()
    {
        ResetActivity();
        IsInPracticeMode = true;
        MaterialDropdown.SetActive(true);
        HeaderPopup.SetActive(true);
        HeaderText.text = "Choose any of the given materials.";
        AudioManager.instance.Play(3);
    }

    public List<Question> OnArrowQuestion;
    public GameObject QuizPanel;
    int currentCorrectAnswerIndex;
    string correctAnswerInfo;
    public void OnClickArrow()
    {
        foreach(var g in AllElements)
        {
            g.SetActive(false);
        }
        AllElements[ActiveElementIndex].SetActive(true);
        AllElements[ActiveElementIndex].GetComponent<Element>().TurnOnLight();
        QuizPanel.SetActive(true);
        currentCorrectAnswerIndex = AllElements[ActiveElementIndex].GetComponent<Element>().AnswerIndex;
        OnArrowQuestion[0].correctAnswerIndex = currentCorrectAnswerIndex;
        correctAnswerInfo = OnArrowQuestion[0].feedbacks[currentCorrectAnswerIndex];
        for (int i = 0; i < 3; i++)
        {
            OnArrowQuestion[0].feedbacks[i] = "Incorrect";
        }
        OnArrowQuestion[0].feedbacks[currentCorrectAnswerIndex] = "Correct";
        MaterialDropdown.SetActive(false);
        QuizPanel.GetComponent<QuizManager>().Initialize(OnArrowQuestion, OnArrowQuestionComplete);
    }

    public GameObject DescriptionBox;
    public TMP_Text DescriptionText;

    public List<string> Answersss;
    void OnArrowQuestionComplete()
    {
        DescriptionBox.SetActive(true);
        DescriptionText.text = $"{Answersss[currentCorrectAnswerIndex]}";
        MaterialDropdown.SetActive(true);
    }

    public void OnSelectElement(int index)
    {
        foreach (var g in AllElements)
        {
            g.SetActive(false);
        }
        ActiveElementIndex = index;
        AllElements[ActiveElementIndex].SetActive(true);
        AllElements[ActiveElementIndex].GetComponent<Element>().TurnOffLight();
        HeaderPopup.SetActive(false);
        if (IsInPracticeMode)
        {
            LightArrow.SetActive(true);
            HeaderPopup.SetActive(true);
            HeaderText.text = "Click on the torch.";
            AudioManager.instance.Play(2);
        }
        else
        {
            Debug.Log("Something here");
        }
    }

    public void OnDescriptionClose()
    {
        if (IsInPracticeMode)
        {
            HeaderPopup.SetActive(true);
            HeaderText.text = "Choose any of the given materials.";
            AudioManager.instance.Play(3);
        }
        else
        {
            HeaderPopup.SetActive(false);
        }
    }

    public void ResetActivity()
    {
        foreach(var e in AllElements)
        {
            e.SetActive(false);
        }
        AllElements[0].SetActive(true);
        AllElements[0].GetComponent<Element>().TurnOffLight();
        ActiveElementIndex = 0;
        LightArrow.SetActive(false);
        IsInPracticeMode = false;
        MaterialDropdown.SetActive(false);
        HeaderPopup.SetActive(false);
        QuizPanel.SetActive(false);
    }
}
