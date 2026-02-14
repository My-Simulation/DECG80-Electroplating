using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    public Sprite activeSprite;
    public Sprite inactiveSprite;
    public Vector2 activeSizeDelta;
    public Vector2 inactiveSizeDelta;

    public static TabManager instance;
    private void Awake()
    {
        instance = this;
    }

    [Header("Buttons")]
    public List<Button> buttons;
    private void Start()
    {
        ResetAllButtons();
    }
    public void ResetAllButtons()
    {
        foreach(var button in buttons)
        {
            button.GetComponent<Image>().sprite = inactiveSprite;
            button.GetComponent<RectTransform>().sizeDelta = inactiveSizeDelta;
        }
    }
    public void OnClickContinueButtonInIntro()
    {
        OnClickButtons(0);
        Invoke(nameof(DelayedIntroPlay), 1);
    }
    void DelayedIntroPlay()
    {
        AudioManager.instance.Play(18);
        STATIC.FindObjectByName("HeaderPopup").SetActive(true);
        STATIC.FindObjectByName("HeaderPopup").transform.GetChild(0).GetComponent<TMP_Text>().text = "Click on the bottom left corner of your screen";
    }
    [SerializeField] public GameObject[] MolecularRods;
    public void OnClickButtons(int index)
    {
        if(AudioManager.instance.lastPlayedAudio != 18)
        {
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        }
        ResetAllButtons();
        MenuController.instance.ResetAllActivities(true);
        buttons[index].GetComponent<Image>().sprite = activeSprite;
        buttons[index].GetComponent<RectTransform>().sizeDelta = activeSizeDelta;
        GameManager.instance.TurnOffAll();
        MenuController.instance.TurnOffAllLabels();
        CameraController.instance.ResetFocus();
        if(index == 0)
        {
            StateManager.instance.ChangeState(StateManager.GameState.Conduction);
            //All the other things that needs to be updated goes here like camera will go around here from now.
            CameraController.instance.model = GameManager.instance.FocusPoint_Conduction.transform;
            GameManager.instance.Conduction_Activity_GO.SetActive(true);
            if(MenuController.instance.IsLabelsOn)
            {
                MenuController.instance._conductionLabels.SetActive(true);
            }
            else if(MenuController.instance.isInPracticeMode)
            {
                GameManager.instance.Conduction_Activity_GO.transform.GetChild(0).GetComponent<Activity_Conduction>().StartActivity();
            }
        }
        else if (index == 1)
        {
            StateManager.instance.ChangeState(StateManager.GameState.Convection);
            CameraController.instance.model = GameManager.instance.FocusPoint_Convection.transform;
            GameManager.instance.Convection_Activity_GO.SetActive(true);
            if (MenuController.instance.IsLabelsOn)
            {
                MenuController.instance._convectionLabels.SetActive(true);
            }
            else if(MenuController.instance.isInPracticeMode)
            {
                GameManager.instance.Convection_Activity_GO.GetComponent<Activity_Convection>().StartActivity();
            }

            //Turn off the molecular rods explicitely
            MolecularRods[0].SetActive(false);
            MolecularRods[1].SetActive(false);
        }
        else if (index == 2)
        {
            StateManager.instance.ChangeState(StateManager.GameState.Radiation);
            CameraController.instance.model = GameManager.instance.FocusPoint_Radiation.transform;
            GameManager.instance.Radiation_Activity_GO.SetActive(true);
            if (MenuController.instance.IsLabelsOn)
            {
                MenuController.instance._radiationLabels.SetActive(true);
            }
            else if(MenuController.instance.isInPracticeMode)
            {
                GameManager.instance.Radiation_Activity_GO.GetComponent<Activity_Radiation>().StartActivity();
            }
            //Turn off the molecular rods explicitely
            MolecularRods[0].SetActive(false);
            MolecularRods[1].SetActive(false);
        }
        if(IntroductionController.instance)
        {
            if(IntroductionController.instance.gameObject.activeInHierarchy)
            {
                IntroductionController.instance.UpdateTheText();
            }
        }
    }

    public void DisableButtons()
    {
        foreach(var b in buttons)
        {
            b.interactable = false;
        }
    }
    public void EnableButtons()
    {
        foreach (var b in buttons)
        {
            b.interactable = true;
        }
    }
}
