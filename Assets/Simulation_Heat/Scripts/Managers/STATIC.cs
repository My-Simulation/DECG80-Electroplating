using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class STATIC
{
    public static List<CommonWords> _commonWords;
    public static List<string> _ignoreWords;
    [Serializable]
    public class CommonWords
    {
        public string Eng;
        public string Guj;
    }
    static STATIC()
    {
        _commonWords = new List<CommonWords>
        {
            new CommonWords { Eng = "Click on the bottom left corner of your screen", Guj = "TDFZL :ÃLGGF GLR[GF 0FAF B}6F 5Z lS,S SZMP" },
            new CommonWords { Eng= "Store Data", Guj = "DFlCTL ;\\U|C"}
        };
        _ignoreWords = new List<string>
        {
            "180°","90°","0°","45°","20°","40°","90°","10°","90°","30°"
        };
    }
    public static void ShowHeaderMessage(string message)
    {
        FindObjectByName("HeaderPopup").SetActive(true);
        FindObjectByName("HeaderPopup").transform.GetChild(0).GetComponent<TMP_Text>().text = message;
    }
    public static void ResetAudioTotalTime()
    {
        FindObjectByName("AudioController").GetComponent<AudioSourceController>().totalTimeText.text = "0:00";
    }
    public static GameObject FindObjectByName(string objectName)
    {
        // Get all root GameObjects in the scene
        GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        // Search through each root and its children
        foreach (GameObject root in rootObjects)
        {
            // Check the root object itself
            if (root.name == objectName)
            {
                return root;
            }

            // Recursively search through all children
            GameObject result = FindObjectInChildren(root.transform, objectName);
            if (result != null)
            {
                return result;
            }
        }

        // Return null if no object is found
        return null;
    }

    // Helper method to recursively search through children
    private static GameObject FindObjectInChildren(Transform parent, string objectName)
    {
        // Check all children of the parent
        foreach (Transform child in parent)
        {
            if (child.name == objectName)
            {
                return child.gameObject;
            }

            // Recursively search deeper in the hierarchy
            GameObject result = FindObjectInChildren(child, objectName);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }
}
