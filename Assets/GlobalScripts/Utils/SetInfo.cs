using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SetInfo : MonoBehaviour
{
    [SerializeField] private string _infoText;
    [SerializeField] private string _infoText1;

    public void SetInfoOnScreen()
    {
        if(GameManager_Microorganisms.instance != null)
        {
            GameManager_Microorganisms.instance.SetLabelInfoText(_infoText , _infoText1);
        }
        else if(GameManager.instance)
        {
            GameManager.instance.SetLabelInfoText(_infoText, _infoText1);
        }
        else
        {
            Activity_AMD amd = FindFirstObjectByType<Activity_AMD>();
            Activity_MOT mot = FindFirstObjectByType<Activity_MOT>();
            if(!string.IsNullOrEmpty(_infoText) && amd != null)
            {
                amd.SetLabelInfoText(_infoText , _infoText1);
            }
            else if(!string.IsNullOrEmpty(_infoText) && mot != null)
            {
                mot.SetLabelInfoText(_infoText);
            }

            if(string.IsNullOrEmpty(_infoText))
            {
                if (GameManager_Microorganisms.instance != null)
                {
                    GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
                }
                else if (GameManager.instance)
                {
                    GameManager.instance.ClearAllPreviousLabelInfos();
                }
                else if (SceneManager.GetActiveScene().name == "Simulation_MOT")
                {
                    FindObjectOfType<Activity_MOT>().ClearAllPreviousLabelInfos();
                }
                else if (SceneManager.GetActiveScene().name == "Simulation_AMD")
                {
                    FindObjectOfType<Activity_AMD>().ClearAllPreviousLabelInfos();
                }
            }
        }
    }
}