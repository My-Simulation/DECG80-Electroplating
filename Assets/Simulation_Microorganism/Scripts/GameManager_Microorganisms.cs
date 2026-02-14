using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager_Microorganisms : MonoBehaviour
{
    public static GameManager_Microorganisms instance;
    private void Awake()
    {
        instance = this;
    }
    public GameObject Microorganisms_LabelsGameobject;
    public GameObject Microorganisms_Gameobject;
    public GameObject LabelInfoPrefab;

    public void SetLabelInfoText(string _mesg , string _mesg1)
    {
        Transform t = GameObject.Find("Canvas").transform;
        ClearAllPreviousLabelInfos();
        if(!string.IsNullOrEmpty(_mesg))
        {
           // Instantiate(LabelInfoPrefab,t,false).GetComponent<LabelBoxHandler>().Initialise(_mesg , _mesg1);
         //  GameObject g =  Instantiate(LabelInfoPrefab,t,false);
          LabelInfoPrefab.SetActive(true);
            LabelInfoPrefab.GetComponent<LabelBoxHandler>().Initialise(_mesg, _mesg1);
           //g.gameObject.transform.SetAsFirstSibling();
        }
    }
    public void ClearAllPreviousLabelInfos()
    {
        LabelBoxHandler[] allLabels = FindObjectsByType<LabelBoxHandler>(FindObjectsSortMode.None);
        if (allLabels.Length > 0)
        {
            for (int i = 0; i < allLabels.Length; i++)
            {
               //ss Destroy(allLabels[i].gameObject);
                allLabels[i].gameObject.SetActive(false)    ;
            }
        }
    }
}