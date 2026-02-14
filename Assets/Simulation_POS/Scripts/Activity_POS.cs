using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;

public class Activity_POS : MonoBehaviour, IActivity
{
    public List<Question> QuestionsOnActivity1Finish;
    public List<Question> QuestionsOnActivity2Finish;

    public Button Activity_1_Button;
    public Button Activity_2_Button;

    public GameObject ActivityUI;
    public void StartActivity()
    {
        ActivityUI.SetActive(true);
        Activity_1_Button.interactable = true;
        Activity_2_Button.interactable = true;
    }

    public GameObject ArrowOverFork_1;
    public GameObject ArrowOverFork_2;

    public GameObject[] Activity_1_Objects;
    public GameObject[] Activity_2_Objects;
    public Animator ForkAnimator;
    public GameObject QuizPanel;
    public void OnClick_Activity_1()
    {
        MainAnimator.enabled = true;
        MainAnimator.Play("Activity_1", 0, 0f);
        StartCoroutine(WaitAndRun(() => MainAnimator.enabled = false, Time.deltaTime));
        ArrowOverFork_2.SetActive(false);
        ArrowOverFork_1.SetActive(true);
        WaterVFX.SetActive(false);
        DisableForkAnimation();
        Activity_1_Button.interactable = false;
        Activity_2_Button.interactable = false;
        foreach(var g in Activity_1_Objects)
        {
            g.SetActive(true);
        }
        foreach (var g in Activity_2_Objects)
        {
            g.SetActive(false);
        }
    }
    public void OnClick_Activity_2()
    {
        MainAnimator.enabled = true;
        MainAnimator.Play("Activity_2", 0, 0f);
        StartCoroutine(WaitAndRun(() => MainAnimator.enabled = false, Time.deltaTime));
        ArrowOverFork_1.SetActive(false);
        ArrowOverFork_2.SetActive(true);
        WaterVFX.SetActive(false);
        DisableForkAnimation();
        Activity_1_Button.interactable = false;
        Activity_2_Button.interactable = false;
        foreach (var g in Activity_2_Objects)
        {
            g.SetActive(true);
        }
        foreach (var g in Activity_1_Objects)
        {
            g.SetActive(false);
        }
    }
    IEnumerator WaitAndRun(Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
    }
    public void EnableForkAnimation()
    {
        ForkAnimator.enabled = true;
    }
    public void DisableForkAnimation()
    {
        ForkAnimator.enabled = false;
    }

    public GameObject WaterVFX;
    public void OnWaterReachedForA2()
    {
        MainAnimator.enabled = true;
        WaterVFX.SetActive(true);
        ShowQuizForActivity_2();
    }
    public void ShowQuizForActivity_1()
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(QuestionsOnActivity1Finish, OnQuiz_1_Finish);
        MainAnimator.SetBool("Activity_1", false);
    }
    public void ShowQuizForActivity_2()
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(QuestionsOnActivity2Finish, OnQuiz_2_Finish);
        MainAnimator.SetBool("Activity_2", false);
    }
    void OnQuiz_1_Finish()
    {
        Activity_1_Button.interactable = true;
        Activity_2_Button.interactable = true;
        AudioManager.instance.Play(12);
    }
    void OnQuiz_2_Finish()
    {
        Activity_1_Button.interactable = true;
        Activity_2_Button.interactable = true;
        AudioManager.instance.Play(12);
    }
    public Animator MainAnimator;
    public void OnClickArrowForActivity_1()
    {
        //Play Animation 1 and show question once we hit the wooden block
        MainAnimator.enabled = true;
        MainAnimator.Play("Activity_1", 0, 0f);
        MainAnimator.SetBool("Activity_1",true);
        MainAnimator.speed = 1f;
        MainAnimator.enabled = true;
        StartCoroutine(WaitAndRun(() => MainAnimator.SetBool("Activity_1", false), Time.deltaTime));
    }

    public void OnClickArrowForActivity_2()
    {
        //Play Animation 1 and show question once whole animation is completed
        MainAnimator.enabled = true;
        MainAnimator.Play("Activity_2", 0, 0f);
        MainAnimator.SetBool("Activity_2",true);
        MainAnimator.speed = 1f;
        MainAnimator.enabled = true;
        StartCoroutine(WaitAndRun(() => MainAnimator.SetBool("Activity_2", false), Time.deltaTime));
    }

    public void ResetActivity()
    {
        ActivityUI.SetActive(false);
        ArrowOverFork_1.SetActive(false);
        ArrowOverFork_2.SetActive(false);
        WaterVFX.SetActive(false);
        MainAnimator.Play("Activity_1", 0, 0f);
        DisableForkAnimation();
        StartCoroutine(WaitAndRun(() => MainAnimator.enabled = false, Time.deltaTime));
        foreach (var g in Activity_1_Objects)
        {
            g.SetActive(true);
        }
        foreach (var g in Activity_2_Objects)
        {
            g.SetActive(false);
        }
    }
}
