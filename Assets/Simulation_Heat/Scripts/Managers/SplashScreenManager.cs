using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class SplashScreenManager : MonoBehaviour
{
    public GameObject Logo;
    public GameObject ProgressSlider;
    public Slider slider; // Reference to the Slider component
    public TMP_Text progressText; // Reference to the text displaying percentage
    public GameObject DefaultModel;

    [Header("Model_1")]
    public GameObject HeatModel_1;
    public GameObject MenuPanel;
    public UnityEvent OnMenuOpen;
    public LeanTweenType ease;
    public float SpeedFactor;

    void Start()
    {
        HeatModel_1.SetActive(false);
        MenuPanel.SetActive(false);
        GetComponent<CanvasGroup>().alpha = 1;
        InitSplashPage();
    }

    void InitSplashPage()
    {
        LeanTween.scale(Logo, Vector3.one, 0.001f).setEase(ease).setOnComplete(() =>
        {
            LeanTween.scale(ProgressSlider, Vector3.one, 0.001f).setEase(ease).setOnComplete(() =>
            {
                StartCoroutine(UpdateProgress());
            });
        });
    }

    IEnumerator UpdateProgress()
    {
        float duration = 3f / SpeedFactor;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float progress = Mathf.Lerp(0, 1, elapsedTime / duration);
            slider.value = progress;
            progressText.text = Mathf.RoundToInt(progress * 100) + "%"; // Show percentage
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        slider.value = 1;
        progressText.text = "100%";

        OnProgressComplete(); // Call when loading is complete
    }

    void OnProgressComplete()
    {
        gameObject.SetActive(false);
        MenuPanel.SetActive(true);
        if(DefaultModel != null)
        {
            DefaultModel.SetActive(true);
        }
        OnMenuOpen?.Invoke();
    }
}