using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using IndianFontCorrector.ConvertLanguage; // keep original dependency
using System.Text.RegularExpressions;

/// <summary>
/// LanguageReplacer — conservative behavior:
/// - Captures AuthoringText/AuthoringLanguage at Initialize
/// - Provides SetTextWithoutConversion(authoringText, authorLang) to show authoring text unchanged
/// - ApplyTranslation(...) is used only when LocalizationManager found a strict JSON mapping
/// </summary>
public class LanguageReplacer : MonoBehaviour
{
    [HideInInspector] public TMP_Text _Text;
    [HideInInspector] public TMP_InputField _InputField;
    [HideInInspector] public TMP_Dropdown _DropDown;

    // The original authoring string captured once (or when user edits externally)
    [HideInInspector] public string AuthoringText = "";
    [HideInInspector] public Language AuthoringLanguage = Language.English;

    [HideInInspector] public string LastDisplayedText = "";
    [HideInInspector] public bool IgnoreNextMonitor = false;

    // store the raw JSON translation that we applied (pre-conversion)
    [HideInInspector] public string LastRawAppliedFromJson = null;

    private TMP_FontAsset English;
    private TMP_FontAsset Tamil;
    private TMP_FontAsset Hindi;
    private TMP_FontAsset Telugu;
    private TMP_FontAsset Kannada;
    private TMP_FontAsset Malayalam;
    private TMP_FontAsset Bengali;
    private TMP_FontAsset Gujrathi;
    private TMP_FontAsset Marathi;

    private Language _Language = Language.English;
    [HideInInspector] public string Convertedvalue = "";
    private bool initialized = false;

    [Header("Font Control")]
    public bool IgnoreFontChange = false;

    void Awake()
    {
        // Awake intentionally light
    }

    void Start()
    {
        Initialize();
        if (LocalizationManager.instance != null)
        {
            LocalizationManager.instance.RegisterReplacer(this);
        }
    }

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;

        _Text = GetComponent<TMP_Text>();
        _InputField = GetComponent<TMP_InputField>();
        _DropDown = GetComponent<TMP_Dropdown>();


        if (CompareTag("MenuButton"))
            IgnoreFontChange = true;



        if (gameObject.CompareTag("Semi_Bold_Text"))
        {
            English = (TMP_FontAsset)Resources.Load("TamilFont/Duplicate_Poppins-SemiBold SDF");
            Tamil = (TMP_FontAsset)Resources.Load("TamilFont/NotoSansTamil-Regular SDF");
            Hindi = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Bold SDF");
            Telugu = (TMP_FontAsset)Resources.Load("TeluguFonts/NotoSansTelugu-Regular SDF");
            Kannada = (TMP_FontAsset)Resources.Load("KannadaFont/NotoSans Kannada Regular SDF");
            Malayalam = (TMP_FontAsset)Resources.Load("MalayalamFont/NotoSansMalayalam-Regular SDF");
            Bengali = (TMP_FontAsset)Resources.Load("BengaliFonts/NotoSansBengali-Regular SDF");
            Gujrathi = (TMP_FontAsset)Resources.Load("GujrathiFonts/NotoSansGujarati-SemiBold");
            Marathi = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Bold SDF");
        }
        else
        {
            English = (TMP_FontAsset)Resources.Load("TamilFont/Poppins-Light SDF");
            Tamil = (TMP_FontAsset)Resources.Load("TamilFont/NotoSansTamil-Regular SDF");
            Hindi = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
            Telugu = (TMP_FontAsset)Resources.Load("TeluguFonts/NotoSansTelugu-Regular SDF");
            Kannada = (TMP_FontAsset)Resources.Load("KannadaFont/NotoSans Kannada Regular SDF");
            Malayalam = (TMP_FontAsset)Resources.Load("MalayalamFont/NotoSansMalayalam-Regular SDF");
            Bengali = (TMP_FontAsset)Resources.Load("BengaliFonts/NotoSansBengali-Regular SDF");
            Gujrathi = (TMP_FontAsset)Resources.Load("GujrathiFonts/NotoSansGujarati-Regular SDF");
            Marathi = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
        }
        // Capture authoring text exactly once (or later the monitor will capture external edits)
        if (string.IsNullOrEmpty(AuthoringText))
        {
            AuthoringText = GetCurrentDisplayedText() ?? "";
            AuthoringLanguage = DetectLanguageFromString(AuthoringText);
        }

        LastDisplayedText = GetCurrentDisplayedText() ?? "";
    }

    void OnEnable()
    {
        if (_Text == null) _Text = GetComponent<TMP_Text>();
        if (_InputField == null) _InputField = GetComponent<TMP_InputField>();
        if (_DropDown == null) _DropDown = GetComponent<TMP_Dropdown>();
    }

    public void OnRegistered(Language currentLanguage)
    {
        _Language = currentLanguage;
        // Do not change text here; LocalizationManager will call ApplyLanguageToAll
    }

    /// <summary>
    /// Apply translation to the component. This method should be called only when LocalizationManager
    /// resolved an exact JSON mapping to use for replacement.
    /// </summary>
    public void ApplyTranslation(string value, Language targetLanguage)
    {
        if (value == null) value = "";

        // Suppress monitor immediately
        IgnoreNextMonitor = true;

        // Write to the UI component
        if (_Text != null)
        {
            _Text.text = value;
            _Text.ForceMeshUpdate();
        }
        else if (_InputField != null)
        {
            _InputField.text = value;
        }
        else if (_DropDown != null)
        {
            if (_DropDown.captionText != null) _DropDown.captionText.text = value;
            if (_DropDown.itemText != null) _DropDown.itemText.text = value;
        }

        Convertedvalue = value;
        _Language = targetLanguage;

        // Apply fonts/conversion for the language (UpdateMe may convert)
        if (targetLanguage != Language.English)
        {
            ChangeLanguage(targetLanguage); // this will call UpdateMe -> conversion
        }
        else
        {
            // For English, ensure font is English but don't call ConvertLang
            ApplyFontForLanguage(targetLanguage);
        }

        // Update LastDisplayedText to the final displayed
        LastDisplayedText = GetCurrentDisplayedText() ?? value;
    }

    /// <summary>
    /// Set text to authoring string without performing a conversion to target language.
    /// This is used when no JSON mapping exists and we must keep showing the original authoring text.
    /// We set the font to match the authoring language so the text is readable.
    /// </summary>
    public void SetTextWithoutConversion(string authoringText, Language authorLang)
    {
        if (authoringText == null) authoringText = "";

        if (_Text != null)
        {
            _Text.text = authoringText;
            ApplyFontForLanguage(authorLang);
            _Text.ForceMeshUpdate();
        }
        else if (_InputField != null)
        {
            _InputField.text = authoringText;
            // Input field font is applied via font asset
            ApplyFontForLanguage(authorLang);
        }
        else if (_DropDown != null)
        {
            if (_DropDown.captionText != null) _DropDown.captionText.text = authoringText;
            if (_DropDown.itemText != null) _DropDown.itemText.text = authoringText;
            ApplyFontForLanguage(authorLang);
        }

        LastDisplayedText = GetCurrentDisplayedText();
    }
    // private float originalFontSize = -1;
    //private void ApplyFontForLanguage(Language language)
    //{
    //    if (IgnoreFontChange) return;   // 🔥 IMPORTANT LINE
    //    TMP_FontAsset fontToUse = GetFontForLanguage(language);

    //    if (_Text != null && fontToUse != null) _Text.font = fontToUse;
    //    if (_InputField != null && fontToUse != null) _InputField.fontAsset = fontToUse;
    //    if (_DropDown != null && fontToUse != null)
    //    {
    //        if (_DropDown.captionText != null) _DropDown.captionText.font = fontToUse;
    //        if (_DropDown.itemText != null) _DropDown.itemText.font = fontToUse;
    //    }
    //}
    private float originalFontSize = -1;

    private void ApplyFontForLanguage(Language language)
    {
        TMP_FontAsset fontToUse = GetFontForLanguage(language);

        // Capture original size once
        if (originalFontSize == -1)
        {
            if (_Text != null)
                originalFontSize = _Text.fontSize;
            else if (_InputField != null && _InputField.textComponent != null)
                originalFontSize = _InputField.textComponent.fontSize;
            else if (_DropDown != null && _DropDown.captionText != null)
                originalFontSize = _DropDown.captionText.fontSize;
        }

        // Default size
        float targetFontSize = originalFontSize;

        // Increase size for Hindi & Marathi
        if (language == Language.Hindi || language == Language.Marathi)
        {
            targetFontSize += 3f;
        }

        // TEXT
        if (_Text != null)
        {
            // Change font only if allowed
            if (!IgnoreFontChange && fontToUse != null)
                _Text.font = fontToUse;

            // Always apply size
            _Text.fontSize = targetFontSize;
        }

        // INPUT FIELD
        if (_InputField != null)
        {
            if (!IgnoreFontChange && fontToUse != null)
                _InputField.fontAsset = fontToUse;

            if (_InputField.textComponent != null)
                _InputField.textComponent.fontSize = targetFontSize;
        }

        // DROPDOWN
        if (_DropDown != null)
        {
            if (_DropDown.captionText != null)
            {
                if (!IgnoreFontChange && fontToUse != null)
                    _DropDown.captionText.font = fontToUse;

                _DropDown.captionText.fontSize = targetFontSize;
            }

            if (_DropDown.itemText != null)
            {
                if (!IgnoreFontChange && fontToUse != null)
                    _DropDown.itemText.font = fontToUse;

                _DropDown.itemText.fontSize = targetFontSize;
            }
        }
    }

    private TMP_FontAsset GetFontForLanguage(Language language)
    {
        switch (language)
        {
            case Language.English: return English;
            case Language.Tamil: return Tamil;
            case Language.Hindi: return Hindi;
            case Language.Telugu: return Telugu;
            case Language.Kannada: return Kannada;
            case Language.Malayalam: return Malayalam;
            case Language.Bengali: return Bengali;
            case Language.Gujrathi: return Gujrathi;
            case Language.Marathi: return Marathi;
            default: return English;
        }
    }

    public string GetCurrentDisplayedText()
    {
        if (_Text != null) return _Text.text ?? "";
        if (_InputField != null) return _InputField.text ?? "";
        if (_DropDown != null) return _DropDown.captionText != null ? _DropDown.captionText.text ?? "" : "";
        return "";
    }

    public void ChangeLanguage(Language language)
    {
        _Language = language;
        ApplyFontForLanguage(language);

        // Convert display when language needs conversion (non-English)
        if (language != Language.English)
        {
            UpdateMe();
        }
    }

    public void UpdateMe()
    {
        string value = GetCurrentDisplayedText();
        if (string.IsNullOrEmpty(value)) return;

        ConvertLang.SetLanguage(_Language);
        value = ConvertLang.Convert(value);

        if (_Text != null)
        {
            _Text.text = value ?? "";
            _Text.ForceMeshUpdate();
        }
        else if (_InputField != null)
        {
            _InputField.text = value ?? "";
        }
        else if (_DropDown != null && _DropDown.captionText != null)
        {
            _DropDown.captionText.text = value ?? "";
        }

        Convertedvalue = value ?? "";
        LastDisplayedText = value ?? "";
        IgnoreNextMonitor = true;
    }

    public Language DetectLanguageFromString(string s)
    {
        if (string.IsNullOrEmpty(s)) return Language.English;

        int latin = 0, devanagari = 0, tamil = 0, telugu = 0, kannada = 0, malayalam = 0, bengali = 0, gujarati = 0;

        foreach (char c in s)
        {
            int code = (int)c;
            if (code >= 0x0900 && code <= 0x097F) devanagari++;
            else if (code >= 0x0B80 && code <= 0x0BFF) tamil++;
            else if (code >= 0x0C00 && code <= 0x0C7F) telugu++;
            else if (code >= 0x0C80 && code <= 0x0CFF) kannada++;
            else if (code >= 0x0D00 && code <= 0x0D7F) malayalam++;
            else if (code >= 0x0980 && code <= 0x09FF) bengali++;
            else if (code >= 0x0A80 && code <= 0x0AFF) gujarati++;
            else if ((code >= 0x0000 && code <= 0x007F) || (code >= 0x0080 && code <= 0x00FF)) latin++;
        }

        int max = Mathf.Max(latin, devanagari, tamil, telugu, kannada, malayalam, bengali, gujarati);
        if (max == devanagari) return Language.Hindi;
        if (max == gujarati) return Language.Gujrathi;
        if (max == telugu) return Language.Telugu;
        if (max == tamil) return Language.Tamil;
        if (max == kannada) return Language.Kannada;
        if (max == malayalam) return Language.Malayalam;
        if (max == bengali) return Language.Bengali;
        return Language.English;
    }
}
