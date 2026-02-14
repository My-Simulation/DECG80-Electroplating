using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StringCollector : MonoBehaviour
{
    public List<string> AllString;
    public bool Fetch;
    void Update()
    {
        if(Fetch)
        {
            Fetch = !Fetch;
            List<TMP_Text> AllTexts = new List<TMP_Text>();
            AllTexts = GetAllTMPTextsInScene();
            foreach(var t in AllTexts)
            {
                if(!string.IsNullOrEmpty(t.text))
                {
                    if(!AllString.Contains(t.text))
                    {
                        AllString.Add(t.text);
                    }
                }
            }
        }
    }
    public List<TMP_Text> GetAllTMPTextsInScene()
    {
        // Create a new list to store all TMP_Text components
        List<TMP_Text> tmpTextList = new List<TMP_Text>();

        // Get all root GameObjects in the active scene
        GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        // Iterate through each root GameObject
        foreach (GameObject root in rootObjects)
        {
            // Get all TMP_Text components in this root object and its children
            // includeInactive = true ensures we get components even from disabled GameObjects
            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);

            // Add all found components to our list
            tmpTextList.AddRange(texts);
        }

        return tmpTextList;
    }
}
