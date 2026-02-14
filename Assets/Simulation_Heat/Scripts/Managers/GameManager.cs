using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Variables
    [Header("All Game's Data")]
    public Game heatMain;
    public Game heatConduction;
    public Game heatConvection;
    public Game heatRadiation;

    public GameObject HeatMain_GO;
    public GameObject Convection_Activity_GO;
    public GameObject Conduction_Activity_GO;
    public GameObject Radiation_Activity_GO;
    public GameObject FocusPoint_Convection;
    public GameObject FocusPoint_Conduction;
    public GameObject FocusPoint_Radiation;
    public GameObject ConductionSub_1;
    public GameObject ConductionSub_2;

    public GameObject GoodConductorsTab;
    public GameObject BadConductorsTab;
    #endregion

    #region Quiz Sections
    public GameObject QuizPanel;
    #endregion

    #region Utils
    public void TurnOffAll()
    {
        Convection_Activity_GO.SetActive(false);
        Conduction_Activity_GO.SetActive(false);
        Radiation_Activity_GO.SetActive(false);
        ConductionSub_1.SetActive(false);
        ConductionSub_2.SetActive(false);
        HeatMain_GO.SetActive(false);
    }
    public void OnClick_StartActivity()
    {
        MenuController.instance.TurnOffAllLabels();
        if(StateManager.instance.ActiveState == StateManager.GameState.Conduction)
        {
            Conduction_Activity_GO.GetComponentInChildren<Activity_Conduction>().StartActivity();
        }
        else if(StateManager.instance.ActiveState == StateManager.GameState.Convection)
        {
            Convection_Activity_GO.GetComponent<Activity_Convection>().StartActivity();
        }
        else if (StateManager.instance.ActiveState == StateManager.GameState.Radiation)
        {
            Radiation_Activity_GO.GetComponent<Activity_Radiation>().StartActivity();
        }
    }
    #endregion

    #region Singleton Section
    public static GameManager instance;
    private void Awake()
    {
        instance = this;
    }
    public GameObject LabelInfoPrefab;
    public void SetLabelInfoText(string _mesg , string _mesg1)
    {
        Transform t = GameObject.Find("Canvas").transform;
        ClearAllPreviousLabelInfos();
        if(!string.IsNullOrEmpty(_mesg))
        {
            Instantiate(LabelInfoPrefab, t, false).GetComponent<LabelBoxHandler>().Initialise(_mesg, _mesg1);
        }
        else
        {
            ClearAllPreviousLabelInfos();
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