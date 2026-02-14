using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class GetTranslation_MOT : MonoBehaviour
{
    private TMP_Text tmpText; // The TMP_Text component
    private LocalisationManager_MOT translator; // Reference to LocalisationManager
    private string previousText; // Track text changes
    private float fontSize;
    private TMP_FontAsset originalFont; // English font
    internal FontStyles style;

    private void OnEnable()
    {
        translator = FindObjectOfType<LocalisationManager_MOT>();
        if (translator != null)
        {
            translator.OnLanguageChanged += TranslateText;
        }
        TranslateText();
    }

    private void OnDisable()
    {
        if (translator != null)
        {
            translator.OnLanguageChanged -= TranslateText;
        }
    }

    void Start()
    {
        tmpText = GetComponent<TMP_Text>();
        originalFont = tmpText.font; // Store the default English font
        fontSize = tmpText.fontSize;
        if (tmpText == null)
        {
            Debug.LogError("No TMP_Text component found on this GameObject!", this);
            return;
        }

        previousText = tmpText.text;
        TranslateText();
    }

    private void Update()
    {
        if (tmpText.text != previousText)
        {
            TranslateText();
            previousText = tmpText.text;
        }
    }

    public void TranslateText()
    {
        if (tmpText == null || translator == null) return;

        string originalText = tmpText.text;
        string activeLanguage = translator.ActiveLanguage;

        // Check if the text contains any number
        if (ContainsNumber(originalText))
        {
            // Skip translation, use original text and English font
            tmpText.text = originalText;
            tmpText.font = originalFont;
            tmpText.fontStyle = style;
        }
        else
        {
            // Translate the text and use the language-specific font
            tmpText.fontStyle = style;
            if(originalText.Contains("°C") && originalText.Length < 20)
            {
                tmpText.text = originalText;
                tmpText.font = originalFont;
                return;
            }
            string translatedText = translator.GetTranslation(originalText, activeLanguage);
            tmpText.text = translatedText;
            tmpText.font = GetLanguageFont(activeLanguage);
        }

        tmpText.fontSize = fontSize;
    }

    private bool ContainsNumber(string text)
    {
        // Regex to check for any sequence of digits (e.g., "5", "12", "123")
        if (text.Length > 3)
        {
            return false;
        }
        string pattern = @"\d+";
        return Regex.IsMatch(text, pattern);
    }

    private TMP_FontAsset GetLanguageFont(string language)
    {
        if (language == "Hindi")
        {
            return translator.HindiFont;
        }
        else if (language == "Gujarati")
        {
            return translator.GujratiFont;
        }
        return originalFont; // Default to English font
    }
}
