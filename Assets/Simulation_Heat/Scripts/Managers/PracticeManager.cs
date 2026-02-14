using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PracticeManager : MonoBehaviour
{
    [SerializeField] Game practiceGame;
    [SerializeField] GameObject FirstArrow;
    [SerializeField] GameObject SecondArrow;
    
    public void StartActivity()
    {
        //Reset everything related to this activity.
        FindObjectOfType<MenuController>().isInPracticeMode = true;
        FirstArrow.SetActive(true);
    }
    #region Step 1
    [Header("Step_1")]
    public Animator SpoonAnimator;
    public void Step_1()//Move the spoon
    {
        SpoonAnimator.enabled = true;
        StartCoroutine(SetFree(8,OnStep_1_Success));
    }
    public void OnStep_1_Success()
    {
        SecondArrow.SetActive(true);
    }
    #endregion

    #region Step 2
    [Header("Step_2")]
    public GameObject BlueFireFlame;
    public Transform FireFocusPoint;
    public Transform FinalFocusPoint;
    public GameObject ShowProcessButton;
    public Water water;
    public void Step_2()
    {
        BlueFireFlame.SetActive(true);
        FindObjectOfType<CameraController>().FocusOnChild(FireFocusPoint);
        StartCoroutine(SetFree(2, OnStep_2_Success));
    }
    void OnStep_2_Success()
    {
        ShowProcessButton.SetActive(true);
        ShowProcessButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            FindObjectOfType<CameraController>().CustomZoomOut(2);
            FindObjectOfType<CameraController>().FocusOnChild(FinalFocusPoint);
            MixTheWater();
        });
    }
    void MixTheWater()
    {
        water.MixTheWaterNow = true;
    }
    #endregion

    #region Utility
    IEnumerator SetFree(float t, Action callback)
    {
        yield return new WaitForSeconds(t);
        callback.Invoke();
    }
    #endregion
}
