using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;

public class Activity_Conduction : MonoBehaviour
{
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public List<Coroutine> ActiveRoutines = new List<Coroutine>();
    public void StartActivity()
    {
        FindObjectOfType<MenuController>().isInPracticeMode = true;
        HeaderPopup.SetActive(true);
        AudioManager.instance.Play(0);
        HeaderText.text = $"Click the metal rod to clamp it on the stand.";
    }

    #region Step 1
    [Header("Step_1")]
    public GameObject StickNailsButton;
    public void OnClick_Step1()
    {
        Coroutine cr = StartCoroutine(SetFree(5, OnStep_1_Success));
        ActiveRoutines.Add(cr);
    }

    private void OnStep_1_Success()
    {
        HeaderText.text = $"Stick iron nails on the rod with the help of wax.";
        AudioManager.instance.Play(21);
        StickNailsButton.SetActive(true);
        StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
        StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Stick iron nails";
        StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            OnClick_Step2();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        });
    }
    #endregion

    #region Step 2
    public void OnClick_Step2()
    {
        StickNailsButton.SetActive(false);
        Nail[] nails = FindObjectsByType<Nail>(FindObjectsSortMode.None);
        StartCoroutine(MoveNails(nails));
    }
    IEnumerator MoveNails(Nail[] nails)
    {
        foreach(var nail in nails)
        {
            nail.Move();
            yield return new WaitForSecondsRealtime(1);
        }
        Coroutine cr = StartCoroutine(SetFree(2, OnStep_2_Success));
        ActiveRoutines.Add(cr);
    }

    private void OnStep_2_Success()
    {
        HeaderText.text = $"Click the burner to light it and place it at the end of the metal rod.";
        Arrow.SetActive(true);
    }
    #endregion
    #region Step 3
    [Header("Step 3 Assets")]
    [SerializeField] GameObject Arrow;
    [SerializeField] GameObject Fire;
    [SerializeField] GameObject Burner;
    [SerializeField] Vector3 InitialBurnerPosition;
    [SerializeField] Vector3 FinalBurnerPosition;
    [SerializeField] float TimeForBurnerMovement;
    [SerializeField] Nail[] SequentialNails;
    [SerializeField] Material heatMaterial;
    [SerializeField] GameObject rod;
    [SerializeField] float heatTravelTime;
    [SerializeField] List<Question> questions;
    public void OnClick_Step_3()
    {
        //Need to move the burner under the rod and burn the burner once the burner reaches destination
        HeaderPopup.SetActive(false);
        Coroutine cr = StartCoroutine(MoveTheBurnerAndLightIt());
        ActiveRoutines.Add(cr);
    }
    IEnumerator MoveTheBurnerAndLightIt()
    {
        Vector3 startPos = InitialBurnerPosition;
        float t = 0;

        while (t < TimeForBurnerMovement)
        {
            t += Time.deltaTime;
            Burner.transform.localPosition = Vector3.Lerp(startPos, FinalBurnerPosition, t / TimeForBurnerMovement);
            yield return null;
        }
        Burner.transform.localPosition = FinalBurnerPosition;
        Fire.SetActive(true);

        ShowProcessButton();
        //rod.GetComponent<Rod>().HeatTheRod(OnQuizCompleted);
    }

    void ShowProcessButton()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = $"Click on the Show Process button.";
//        GameManager.instance.SetLabelInfoText("Metal is a good conductor of heat, so heat travels from the hotter to the colder end. The red-hot region slowly spreads along the rod, showing heat transfer. As heat moves along the rod, it melts the wax, causing each nail to fall off when the red-hot region reaches it. This process continues, with each iron nail falling one by one until the entire rod becomes red-hot.");
        StickNailsButton.SetActive(true);
        StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
        StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Show Process";
        StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            rod.GetComponent<Rod>().HeatTheRod(OnQuizCompleted);
            HeaderPopup.SetActive(false);
            StickNailsButton.SetActive(false);
            GameManager.instance.ClearAllPreviousLabelInfos();
        });
    }
    void OnQuizCompleted()
    {
        //Let's proceed with next simulation in conduction
        Start_Step_4();
    }
    #endregion
    #region Step 4
    [Header("Models")]
    public GameObject MainModel;
    public GameObject DL;
    public GameObject SubModel_1;
    public GameObject SubModel_2;
    public Transform CamFocusPoint;

    public void Start_Step_4()
    {
        CameraController.instance.model = CamFocusPoint;
        MoveMainModelInSide(10000);
        Nail[] nails = FindObjectsByType<Nail>(FindObjectsSortMode.InstanceID);
        foreach(var n in nails)
        {
            n.InitialiseNail();
        }
        GameManager.instance.GoodConductorsTab.SetActive(true);
        GameManager.instance.BadConductorsTab.SetActive(true);
        MolecularTube_1.SetActive(false);
        MolecularTube_2.SetActive(false);
        SubModel_1.SetActive(true);
        SubModel_2.SetActive(true);
        HeaderPopup.SetActive(true);
        HeaderText.text = $"Select the different conductors to compare the heat conduction.";
        AudioManager.instance.Play(5);

        //Reset Tubes
        isMolecularView = false;
        SolidTube_1.GetComponent<MeshRenderer>().enabled = true;
        SolidTube_2.GetComponent<MeshRenderer>().enabled = true;
        MolecularTube_1.SetActive(false);
        MolecularTube_2.SetActive(false);
        Fire_1.SetActive(false);
        Fire_2.SetActive(false);
        StickNailsButton.SetActive(false);
    }
    public void CheckMaterialsSetting()
    {
        Subactivity_Conduction[] subactivity_Conductions = FindObjectsByType<Subactivity_Conduction>(FindObjectsSortMode.None);
        bool canStart = true;
        foreach(var s in subactivity_Conductions)
        {
            if(!s.isMaterialSet)
            {
                canStart = false;
            }
        }

        if(canStart)
        {
            HeaderPopup.SetActive(true);
            HeaderText.text = $"Click on the start burners button to light both burners.";

            StickNailsButton.SetActive(true);
            StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
            StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Start Burners";
            AudioManager.instance.Play(7);
            StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnClickLightBurners();
                HeaderPopup.SetActive(false);
                AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            });
        }
    }
    [Header("Burners")]
    public GameObject Fire_1;
    public GameObject Fire_2;
    void OnClickLightBurners()
    {
        Fire_1.SetActive(true);
        Fire_2.SetActive(true);
        StickNailsButton.SetActive(false);
        StartBothSubActivity();
    }
    void StartBothSubActivity()
    {
        Subactivity_Conduction[] subactivity_Conductions = FindObjectsByType<Subactivity_Conduction>(FindObjectsSortMode.None);
        foreach (var s in subactivity_Conductions)
        {
            s.MaterialDropdown.gameObject.SetActive(false);
            s.StartConduction();
        }
        TabManager.instance.DisableButtons();
    }
    public bool isMadeInvisible;
    public void MoveMainModelInSide(int xUnits)
    {
        if(xUnits > 0)
        {
            isMadeInvisible = true;
            DL.SetActive(false);
            MainModel.transform.localPosition = new Vector3(9999, 9999, 9999);
        }
        else
        {
            isMadeInvisible = false;
            DL.SetActive(true);
            MainModel.transform.localPosition = new Vector3(-9, 0, 0);
        }
        
    }
    public void SetHeatSuccessAfterTSeconds(int _time)
    {
        StickNailsButton.SetActive(true);
        StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
        StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Molecular View";
        AudioManager.instance.Play(8);
        StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            Switch();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        });
        Coroutine cr = StartCoroutine(EnableResetButtonOnHeatSuccess(_time));
        ActiveRoutines.Add(cr);
    }
    IEnumerator EnableResetButtonOnHeatSuccess(float t)
    {
        yield return new WaitForSeconds(t);
        if(MenuController.instance.isInPracticeMode)
        {
            StickNailsButton.SetActive(true);
            StickNailsButton.GetComponent<Button>().onClick.RemoveAllListeners();
            StickNailsButton.GetComponentInChildren<TMP_Text>().text = "Reset Activity";
            AudioManager.instance.Play(9);
            StickNailsButton.GetComponent<Button>().onClick.AddListener(() =>
            {
                Reset_Subactivity();
                AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            });
        }
    }
    public Subactivity_Conduction[] _Conductions;
    public void Reset_Subactivity()
    {
        TabManager.instance.EnableButtons();
        Subactivity_Conduction[] subactivity_Conductions = FindObjectsByType<Subactivity_Conduction>(FindObjectsSortMode.None);
        foreach (var s in subactivity_Conductions)
        {
            s.MaterialDropdown.gameObject.SetActive(true);
            s.isMaterialSet = false;
        }
        if (!_Conductions[0].gameObject.activeInHierarchy)
        {
            _Conductions[0].gameObject.SetActive(true);
            _Conductions[0].ResetThis();
            _Conductions[0].gameObject.SetActive(true);
        }
        else
        {
            _Conductions[0].ResetThis();
        }
        if (!_Conductions[1].gameObject.activeInHierarchy)
        {
            _Conductions[1].gameObject.SetActive(true);
            _Conductions[1].ResetThis();
            _Conductions[1].gameObject.SetActive(true);
        }
        else
        {
            _Conductions[1].ResetThis();
        }
        StickNailsButton.SetActive(false);
        Fire_1.SetActive(false);
        Fire_2.SetActive(false);
        Start_Step_4();
        if(isMolecularView)
        {
            Switch();
        }
    }
    #endregion
    #region Molecular Section
    public bool isMolecularView;
    public GameObject MolecularTube_1;
    public GameObject MolecularTube_2;
    public GameObject SolidTube_1;
    public GameObject SolidTube_2;

    public void Switch()
    {
        if(isMolecularView)
        {
            isMolecularView = false;
            SolidTube_1.GetComponent<MeshRenderer>().enabled = true;
            SolidTube_2.GetComponent<MeshRenderer>().enabled = true;
            MolecularTube_1.SetActive(false);
            MolecularTube_2.SetActive(false);
        }
        else
        {
            isMolecularView = true;
            SolidTube_1.GetComponent<MeshRenderer>().enabled = false;
            SolidTube_2.GetComponent<MeshRenderer>().enabled = false;
            MolecularTube_1.SetActive(true);
            MolecularTube_2.SetActive(true);

        }
    }
    #endregion
    #region Utility
    IEnumerator SetFree(float t, Action callback)
    {
        yield return new WaitForSeconds(t);
        callback.Invoke();
    }

    public void ResetConductionActivity(bool isSoftReset = false)
    {
        //Ever reseting means we are out of activity
        foreach(var cr in ActiveRoutines)
        {
            StopCoroutine(cr);
        }
        ActiveRoutines.Clear();
        Fire.SetActive(false);
        Burner.transform.localPosition = InitialBurnerPosition;
        if(rod.GetComponent<Rod>()._HeatRoutine != null)
        {
            StopCoroutine(rod.GetComponent<Rod>()._HeatRoutine);
        }
        if (rod.GetComponent<Rod>()._MoveRoutine != null)
        {
            StopCoroutine(rod.GetComponent<Rod>()._MoveRoutine);
        }
        rod.transform.localPosition = rod.GetComponent<Rod>().InitialPosition;
        rod.GetComponent<MeshRenderer>().material = rod.GetComponent<Rod>().InitialMaterial;
        rod.GetComponent<Rod>().isClicked = false;
        GameManager.instance.ConductionSub_1.GetComponent<Subactivity_Conduction>().ResetThis();
        MolecularTube_1.SetActive(false);
        GameManager.instance.ConductionSub_2.GetComponent<Subactivity_Conduction>().ResetThis();
        MolecularTube_2.SetActive(false);
        GameManager.instance.ConductionSub_1.SetActive(false);
        GameManager.instance.ConductionSub_2.SetActive(false);
        GameManager.instance.GoodConductorsTab.SetActive(false);
        GameManager.instance.BadConductorsTab.SetActive(false);
        GameManager.instance.ClearAllPreviousLabelInfos();
        StickNailsButton.SetActive(false);
        HeaderPopup.SetActive(false);
        MoveMainModelInSide(-10000);
        if(!isSoftReset)
        {
            FindObjectOfType<MenuController>().isInPracticeMode = false;
        }
    }
    #endregion
}
