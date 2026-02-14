using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;

public class GetTranslation : MonoBehaviour
{
    private TMP_Text tmpText; // The TMP_Text component
    private LocalisationManager translator; // Reference to LocalisationManager
    private string previousText; // Track text changes
    private float fontSize;
    public TMP_FontAsset originalFont; // English font
    public FontStyles style;

    private void OnEnable()
    {
        translator = FindObjectOfType<LocalisationManager>();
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

        if(activeLanguage == "Gujarati" && STATIC._ignoreWords.Contains(tmpText.text))
        {
            tmpText.text = originalText;
            tmpText.font = originalFont;
            tmpText.fontStyle = style;
            return;
        }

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
            string translatedText;
            if (originalText == "Activity 1" || originalText == "Activity 2" || originalText == "Incorrect! it is translucent and helps spread light evenly without glare." || originalText == "Correct! Frosted glass is translucent and hence it helps spread light evenly without glare." || originalText == "VF5FTSM6 ")
            {
                if(originalText == "Incorrect! it is translucent and helps spread light evenly without glare." && activeLanguage == "Gujarati")
                {
                    translatedText = "BM8]\\4 N}lWIM SFR 5FZEF;S K[ VG[ R/SF8 lJGF ;DFG~5[ ›SFX O[,FJJFDF\\ DNN SZ[ K[P";
                }
                else
                {
                    translatedText = translator.GetTranslation(originalText, activeLanguage,1);
                }
            }
            else
            {
                if (originalText == "BM8]\\4 N}lWIM SFR 5FZEF;S K[ VG[ R/SF8 lJGF ;DFG~5[ ›SFX O[,FJJFDF\\ DNN SZ[ K[P" && activeLanguage != "Gujarati")
                {
                    translatedText = "Incorrect! it is translucent and helps spread light evenly without glare.";
                }
                else if(originalText == "BM8]\\4 N}lWIM SFR 5FZEF;S K[ VG[ R/SF8 lJGF ;DFG~5[ ›SFX O[,FJJFDF\\ DNN SZ[ K[P" && activeLanguage == "Gujarati")
                {
                    translatedText = "BM8]\\4 N}lWIM SFR 5FZEF;S K[ VG[ R/SF8 lJGF ;DFG~5[ ›SFX O[,FJJFDF\\ DNN SZ[ K[P";
                }
                else
                {
                    translatedText = translator.GetTranslation(originalText, activeLanguage,0.9f);
                }
            }
            tmpText.text = translatedText;
            tmpText.font = GetLanguageFont(activeLanguage);
            tmpText.fontStyle = style;
        }
        tmpText.fontSize = fontSize;
    }

    private bool ContainsNumber(string text)
    {
        // Regex to check for any sequence of digits (e.g., "5", "12", "123")
        if(text.Length > 3)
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