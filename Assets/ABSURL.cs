using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ABSURL : MonoBehaviour
{
    public TMP_Text textComponent; // Assign your TextMeshPro text component in the Inspector

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string url = Application.absoluteURL;
        Dictionary<string, string> parameters = GetQueryParameters(url);
        if (parameters.ContainsKey("key_1"))
        {
            string value1 = parameters["key_1"];
            textComponent.text = "Key 1: " + value1;
        }
        if (parameters.ContainsKey("key_2"))
        {
            string value2 = parameters["key_2"];
            textComponent.text += "\nKey 2: " + value2;
        }
#else
        Debug.Log("This is not a WebGL build.");
#endif
    }

    Dictionary<string, string> GetQueryParameters(string url)
    {
        Dictionary<string, string> parameters = new Dictionary<string, string>();
        int queryStart = url.IndexOf('?');
        if (queryStart != -1)
        {
            string query = url.Substring(queryStart + 1);
            string[] pairs = query.Split('&');
            foreach (string pair in pairs)
            {
                string[] keyValue = pair.Split('=');
                if (keyValue.Length == 2)
                {
                    parameters[keyValue[0]] = keyValue[1];
                }
            }
        }
        return parameters;
    }
}
