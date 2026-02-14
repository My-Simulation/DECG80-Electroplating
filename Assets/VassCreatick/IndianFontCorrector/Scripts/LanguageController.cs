// LanguageController.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageController : MonoBehaviour
{
    public Language Language;
    public static LanguageController instance;
    public bool ChangeLanguage = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(this.gameObject);

        // Set default language to English
        Language = Language.English;
    }

    void Start()
    {
    }
}