using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Activity_Radiation : MonoBehaviour
{
    #region Unity Essentials
    #endregion

    #region Activity Startup
    [SerializeField] Sun sun;
    [SerializeField] float timeToHeat;
    [SerializeField] GameObject CommonButton;
    [SerializeField] GameObject HeaderPopup;
    [SerializeField] TMP_Text HeaderText;
    public List<Coroutine> ActiveRoutines = new List<Coroutine>();
    public void StartActivity()
    {
        FindObjectOfType<MenuController>().isInPracticeMode = true;
        ShowProcess();
        //_sun.SetActive(true);
        //sun.StartSun();
        //Coroutine cr = StartCoroutine(Step_1(timeToHeat));
        //ActiveRoutines.Add(cr);
        //Coroutine cr2 = StartCoroutine(RotateClock(timeToHeat));
        //ActiveRoutines.Add(cr2);
    }
    public void ShowProcess()
    {
//        GameManager.instance.SetLabelInfoText("● The sun emits sun rays, which transfer heat without needing a medium. ● The black container absorbs more heat because dark surfaces are better at absorbing radiation. ● The glass container absorbs heat to a lesser extent, as transparent materials allow some radiation to pass through. ● A thermometer measures the temperature rise in both containers over time. ● The black container heats up faster, proving that darker surfaces absorb more heat energy as compared to transparent or reflective surfaces like glass.");

        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on Show Process button.";
        CommonButton.SetActive(true);
        //CommonButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(130,-675);
        Button b = CommonButton.GetComponent<Button>();
        b.onClick.RemoveAllListeners();
        b.onClick.AddListener(() =>
        {
            HeaderPopup.SetActive(false);
            GameManager.instance.ClearAllPreviousLabelInfos();
            //CommonButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(130, -550);
            CommonButton.SetActive(false);
            _sun.SetActive(true);
            sun.StartSun();
            Coroutine cr = StartCoroutine(Step_1(timeToHeat));
            ActiveRoutines.Add(cr);
            Coroutine cr2 = StartCoroutine(RotateClock(timeToHeat));
            ActiveRoutines.Add(cr2);
        });
    }
    IEnumerator RotateClock(float _time)
    {
        float t = 0;
        while(t<_time)
        {
            t += Time.deltaTime;
            yield return null;
            Quaternion newRotation = Quaternion.Euler(0f, 0f, t * 6);
            if (ClockNeedle)
            {
                ClockNeedle.transform.localRotation = newRotation;
            }
        }

    }
    #endregion

    #region Step 1 (Heat the water and turn on the steam effects)
    [SerializeField] GameObject SteamVFX_1;
    [SerializeField] GameObject SteamVFX_2;
    [SerializeField] float timeToLetUserMeasureTemparature;
    public GameObject ClockNeedle;
    public IEnumerator Step_1(float _time)
    {
        yield return new WaitForSeconds(_time * 0.66f);
        if (MenuController.instance.isInPracticeMode)
        {
            SteamVFX_1.SetActive(true);
        }
        yield return new WaitForSeconds(_time * 0.33f);
        if (MenuController.instance.isInPracticeMode)
        {
            SteamVFX_2.SetActive(true);
        }
        if(MenuController.instance.isInPracticeMode)
        {
            StartCoroutine(Step_2(timeToLetUserMeasureTemparature));
        }
    }
    #endregion

    #region Step 2 (Show Button to enable temparature measuring)
    [SerializeField] Thermometer thermometer;
    [SerializeField] GameObject _sun;
    IEnumerator Step_2(float t)
    {
        yield return new WaitForSeconds(t);
        if(MenuController.instance.isInPracticeMode)
        {
            _sun.SetActive(false);
            HeaderPopup.SetActive(true);
            HeaderText.text = "Click 'MEASURE' Button and measure temparature of dark container";

            CommonButton.SetActive(true);
            CommonButton.GetComponent<Button>().onClick.RemoveAllListeners();
            CommonButton.GetComponentInChildren<TMP_Text>().text = "MEASURE";
            AudioManager.instance.Play(23);
            CommonButton.GetComponent<Button>().onClick.AddListener(() =>
            {
                HeaderPopup.SetActive(false);
                MeasureDarkContainersTemparature();
                CommonButton.SetActive(false);
                AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            });
        }
    }
    void MeasureDarkContainersTemparature()
    {
        thermometer.MeasureDarkContainersTemperature(OnDarkContainerSuccess);
    }

    void OnDarkContainerSuccess()
    {
        if(!MenuController.instance.isInPracticeMode)
        {
            return;
        }
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click 'MEASURE' Button and measure temparature of glass container";
        AudioManager.instance.Play(22);
        CommonButton.SetActive(true);
        CommonButton.GetComponent<Button>().onClick.RemoveAllListeners();
        CommonButton.GetComponentInChildren<TMP_Text>().text = "MEASURE";
        CommonButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            HeaderPopup.SetActive(false);
            MeasureGlassContainersTemparature();
            CommonButton.SetActive(false);
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        });
    }
    void MeasureGlassContainersTemparature()
    {
        thermometer.MeasureGlassContainersTemperature(OnGlassContainerSuccess);
    }
    void OnGlassContainerSuccess()
    {
        if (!MenuController.instance.isInPracticeMode)
        {
            return;
        }
        CommonButton.SetActive(true);
        CommonButton.GetComponent<Button>().onClick.RemoveAllListeners();
        CommonButton.GetComponentInChildren<TMP_Text>().text = "Reset Activity";
        CommonButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            //ResetRadiation();
            CommonButton.SetActive(false);
            TabManager.instance.OnClickButtons(2);
        });
    }
    #endregion

    #region Utils
    public void ResetRadiation(bool softreset = false)
    {
        foreach(var cr in ActiveRoutines)
        {
            StopCoroutine(cr);
        }
        SteamVFX_1.SetActive(false);
        SteamVFX_2.SetActive(false);
        _sun.SetActive(false);
        thermometer.ResetThermometer();
        CommonButton.gameObject.SetActive(false);
        HeaderPopup.SetActive(false);
        if(!softreset)
        {
            MenuController.instance.isInPracticeMode = false;
        }
        GameManager.instance.ClearAllPreviousLabelInfos();
    }
    #endregion
}
