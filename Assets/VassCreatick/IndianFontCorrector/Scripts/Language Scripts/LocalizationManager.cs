

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System;
using System.Linq;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using System.Text;

/// <summary>
/// LocalizationManager (STRICT matching)
/// - Uses each replacer's AuthoringText/AuthoringLanguage for lookups
/// - Replaces text ONLY if there is an exact normalized match in JSON
/// - Preserves original text when no JSON entry exists
/// </summary>
[System.Serializable]
public class TextData
{
    public int index;
    public string title;
    public string english;
    public string hindi;
    public string marathi;
    public string telugu;
    public string gujarati;
}

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager instance;

    private List<TextData> allData = new List<TextData>();
    private Dictionary<string, TextData> lookup = new Dictionary<string, TextData>(StringComparer.Ordinal);

    // registered replacers
    private readonly List<LanguageReplacer> registeredReplacers = new List<LanguageReplacer>();

    public Language currentLanguage = Language.English;

    [Tooltip("How often (seconds) to check registered TMP components for external text changes.")]
    public float monitorInterval = 0.08f; // slightly increased for robustness

    [Tooltip("How many verification attempts (re-applying translations) to attempt when switching languages.")]
    public int verificationAttempts = 6;

    public bool isEnglishLanguageSelected = true;
    public string ActiveLanguage;
    [Header("UI Elements")]
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Button[] LangButtons;
    public TMP_Text HeadingLangText;

    void Awake()
    {
        if (instance == null) instance = this;
        currentLanguage = Language.English;
    }

    void Start()
    {
        LoadJsonData();
        BuildLookupDictionary();
        DiscoverAndAttachReplacers();

        // Check URL parameters for language selection
#if UNITY_WEBGL && !UNITY_EDITOR
        string url = Application.absoluteURL;
        Dictionary<string, string> parameters = GetQueryParameters(url);
        
        // 1. Process ?Langs= parameter to determine which buttons should be visible
        // We capture this into a HashSet of enabled button indices
        HashSet<int> enabledButtonIndices = new HashSet<int>();
        enabledButtonIndices.Add(0); // English (index 0) is COMPULSORY and always enabled
        
        bool hasLangsParam = false;
        string langsValue = null;
        
        // Support case-insensitive parameter keys: Langs, langs, LANGS
        foreach (var kvp in parameters)
        {
            if (kvp.Key.Equals("langs", StringComparison.OrdinalIgnoreCase))
            {
                hasLangsParam = true;
                langsValue = kvp.Value;
                break;
            }
        }

        if (hasLangsParam && !string.IsNullOrEmpty(langsValue))
        {
            string[] requestedLangs = langsValue.Split(',');
            bool foundValidLang = false;
            
            foreach (string rl in requestedLangs)
            {
                Language? detectedLang = GetLanguageFromCode(rl.Trim());
                if (detectedLang.HasValue)
                {
                    int index = LanguageToDropdownIndex(detectedLang.Value);
                    enabledButtonIndices.Add(index);
                    foundValidLang = true;
                }
            }

            // If ?Langs was provided but contained NO valid language codes (e.g. ?Langs=xyz), 
            // fallback to enabling all buttons.
            if (!foundValidLang)
            {
                enabledButtonIndices.Add(1); // Gujarati
                enabledButtonIndices.Add(2); // Hindi
                enabledButtonIndices.Add(3); // Marathi
                enabledButtonIndices.Add(4); // Telugu
            }
        }
        else
        {
            // If ?Langs was not provided at all, fallback to enabling all buttons
            enabledButtonIndices.Add(1); // Gujarati
            enabledButtonIndices.Add(2); // Hindi
            enabledButtonIndices.Add(3); // Marathi
            enabledButtonIndices.Add(4); // Telugu
        }

        // Apply visibility to LangButtons based on enabledButtonIndices
        if (LangButtons != null)
        {
            for (int i = 0; i < LangButtons.Length; i++)
            {
                if (LangButtons[i] != null)
                {
                    bool isEnabled = enabledButtonIndices.Contains(i);
                    LangButtons[i].gameObject.SetActive(isEnabled);
                }
            }
        }

        // 2. Process ?lan= parameter for default language
        bool languageSet = false;
        string defaultLangCode = null;

        // Check for 'lan' or 'lang' parameter (case-insensitive keys)
        foreach (var kvp in parameters)
        {
            if (kvp.Key.Equals("lan", StringComparison.OrdinalIgnoreCase) || 
                kvp.Key.Equals("lang", StringComparison.OrdinalIgnoreCase))
            {
                defaultLangCode = kvp.Value;
                break;
            }
        }

        if (!string.IsNullOrEmpty(defaultLangCode))
        {
            Language? detectedLang = GetLanguageFromCode(defaultLangCode);
            if (detectedLang.HasValue)
            {
                int detectedIndex = LanguageToDropdownIndex(detectedLang.Value);
                
                // VALIDATION: Only set this language if its button is enabled!
                // (e.g. if ?Langs=gu&lan=hi, Hindi is not enabled, fallback to English)
                if (enabledButtonIndices.Contains(detectedIndex))
                {
                    SetLanguageFromParam(detectedLang.Value);
                    languageSet = true;
                }
                else
                {
                    Debug.LogWarning($"LocalizationManager: Requested lan={defaultLangCode} is not in the allowed Langs list! Falling back to English.");
                }
            }
        }
        
        // Default to English if no valid language parameter was found, or if it wasn't in the allowed Langs
        if (!languageSet)
        {
            SetLanguageFromParam(Language.English);
        }
#else
        // In Editor or non-WebGL builds, default to English
        SetLanguageFromParam(Language.English);
#endif

        StartCoroutine(MonitorRegisteredReplacers());
    }

    /// <summary>
    /// Parse URL query parameters and return as a dictionary
    /// </summary>
    private Dictionary<string, string> GetQueryParameters(string url)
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

    /// <summary>
    /// Get Language enum from short code
    /// </summary>
    private Language? GetLanguageFromCode(string code)
    {
        if (string.IsNullOrEmpty(code)) return null;

        switch (code.ToLower())
        {
            case "en":
                return Language.English;

            case "gu":
                return Language.Gujrathi;

            case "hi":
                return Language.Hindi;

            case "mr":
                return Language.Marathi;

            case "te":
                return Language.Telugu;

            default:
                return null;
        }
    }

    /// <summary>
    /// Set language from URL parameter (called during Start)
    /// </summary>
    private void SetLanguageFromParam(Language lang)
    {
        Debug.Log($"LocalizationManager: Setting language from param: {lang}");
        currentLanguage = lang;

        if (LanguageController.instance != null)
        {
            LanguageController.instance.Language = lang;
            LanguageController.instance.ChangeLanguage = true;
        }

        ApplyLanguageToAll(lang);

        // isEnglishLanguageSelected = lang == Language.English;

        // Update ActiveLanguage string and UI button mappings
        int buttonUiIndex = -1;
        switch (lang)
        {
            case Language.English:
                ActiveLanguage = "English";
                buttonUiIndex = 0;
                break;

            case Language.Gujrathi:
                ActiveLanguage = "Gujarati";
                buttonUiIndex = 1;
                break;

            case Language.Hindi:
                ActiveLanguage = "Hindi";
                buttonUiIndex = 2;
                break;

            case Language.Marathi:
                ActiveLanguage = "Marathi";
                buttonUiIndex = 3;
                break;

            case Language.Telugu:
                ActiveLanguage = "Telugu";
                buttonUiIndex = 4;
                break;
        }

        // Set audio and update UI
        SetAudioForLanguage(lang);
        UpdateLanguageButtonUI(buttonUiIndex);
        UpdateHeadingLanguageText(lang);
        Menu_AMD.Instance.OnLanguageChanged();
        LanguagePanel.SetActive(false);
        FadeScreen?.SetActive(false);
        arrowLanguage.transform.rotation = Quaternion.Euler(180, 0, 0);
        isOn = true;

    }

    // public TMP_Text HeadingLangText;
    [SerializeField] public GameObject arrowLanguage;
    [SerializeField] public GameObject FadeScreen;

    public GameObject LanguagePanel;
    bool isOn = true;

    public void OnLanguageButton()
    {
        if (isOn)
        {
            LanguagePanel.SetActive(true);
            FadeScreen.SetActive(true);
            arrowLanguage.transform.rotation = Quaternion.Euler(0, 0, 0);
            isOn = false;
        }
        else
        {
            LanguagePanel.SetActive(false);
            FadeScreen?.SetActive(false);
            arrowLanguage.transform.rotation = Quaternion.Euler(180, 0, 0);
            isOn = true;
        }
    }
    /// <summary>
    /// Set audio clips based on selected language
    /// </summary>
    private void SetAudioForLanguage(Language lang)
    {
        if (AudioManager_AMD.instance == null)
        {
            Debug.LogError("LocalizationManager: AudioManager_SUM.instance is NULL! Audio cannot be changed.");
            return;
        }

        Debug.Log($"LocalizationManager: Changing audio to: {lang}");
        switch (lang)
        {
            case Language.English:
                AudioManager_AMD.instance.SetAudiosToEnglish();
                break;

            case Language.Gujrathi:
                AudioManager_AMD.instance.SetAudiosToGujarati();
                break;

            case Language.Hindi:
                AudioManager_AMD.instance.SetAudiosToHindi();
                break;

            case Language.Marathi:
                AudioManager_AMD.instance.SetAudiosToMarathi();
                break;

            case Language.Telugu:
                AudioManager_AMD.instance.SetAudiosToTelugu();
                break;
        }
    }

    /// <summary>
    /// Update language button UI (first button = English, second button = Gujarati)
    /// </summary>
    private void UpdateLanguageButtonUI(int selectedIndex)
    {
        if (LangButtons == null || LangButtons.Length == 0)
        {
            Debug.LogWarning("LocalizationManager: LangButtons array is empty or null.");
            return;
        }

        if (ButtonSprites == null || ButtonSprites.Length < 2)
        {
            Debug.LogWarning("LocalizationManager: ButtonSprites array is missing selection sprites.");
            return;
        }

        Debug.Log($"LocalizationManager: Updating Button UI, target index: {selectedIndex}");

        // Reset all buttons to unselected state (index 0 of ButtonSprites)
        for (int i = 0; i < LangButtons.Length; i++)
        {
            if (LangButtons[i] != null)
            {
                LangButtons[i].GetComponent<Image>().sprite = ButtonSprites[0];
            }
        }

        // Set selected button (index 1 of ButtonSprites)
        // Note: For Gujarati, the index might be 4 in the enum/dropdown but 1 in the buttons array if only 2 buttons exist.
        // We should try to find the button that was actually clicked or use the mapped index.
        if (selectedIndex >= 0 && selectedIndex < LangButtons.Length && LangButtons[selectedIndex] != null)
        {
            LangButtons[selectedIndex].GetComponent<Image>().sprite = ButtonSprites[1];
        }
    }

    /// <summary>
    /// Update heading language text based on selected language
    /// </summary>
    private void UpdateHeadingLanguageText(Language lang)
    {
        if (HeadingLangText == null)
        {
            Debug.LogWarning("LocalizationManager: HeadingLangText reference is missing!");
            return;
        }

        Debug.Log($"LocalizationManager: Updating Heading Text for: {lang}");

        switch (lang)
        {
            case Language.English:
                HeadingLangText.text = "English";
                HeadingLangText.font = (TMP_FontAsset)Resources.Load("TamilFont/Duplicate_Poppins-SemiBold SDF");
                break;

            case Language.Gujrathi:
                HeadingLangText.text = "ગુજરાતી";
                HeadingLangText.font = (TMP_FontAsset)Resources.Load("GujrathiFonts/NotoSansGujarati-Bold SDF");
                break;

            case Language.Hindi:
                HeadingLangText.text = "हिंदी";
                HeadingLangText.font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Semi Bold");
                break;

            case Language.Marathi:
                HeadingLangText.text = "मराठी";
                HeadingLangText.font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Semi Bold");
                break;

            case Language.Telugu:
                HeadingLangText.text = "తెలుగు";
                HeadingLangText.font = (TMP_FontAsset)Resources.Load("TamilFont/Duplicate_Poppins-SemiBold SDF");
                break;
        }
    }

    #region JSON Loading & Lookup

    private void Update()
    {
        /* if (HeadingLangText != null)
         {
             // HeadingLangText.text = ActiveLanguage == "English" ? "English" : "Gujarati";
             if (ActiveLanguage == "English")
             {
                 HeadingLangText.text = "English";
             }
             else if (ActiveLanguage == "Gujarati")
             {
                 HeadingLangText.text = "ગુજરાતી";
             }
             else
             {
                 Debug.Log("No language selected");
             }
         } */
    }
    private void LoadJsonData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("JsonTexts/MyData");
        if (jsonFile == null)
        {
            Debug.LogError("LocalizationManager: MyData.json was not found in Resources/JsonTexts/MyData.json");
            return;
        }

        try
        {
            var wrap = JsonUtility.FromJson<Wrapper>(jsonFile.text);
            if (wrap != null && wrap.Items != null)
            {
                allData = wrap.Items;
                Debug.Log($"LocalizationManager: Loaded {allData.Count} entries from JSON.");
            }
            else
            {
                allData = new List<TextData>();
                Debug.LogWarning("LocalizationManager: JSON parsed but wrapper or items were null.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("LocalizationManager: Failed to parse JSON: " + ex);
        }
    }

    private void BuildLookupDictionary()
    {
        lookup.Clear();

        if (allData == null) return;

        foreach (var d in allData)
        {
            AddLookupEntry(d, Language.English, d.english);
            AddLookupEntry(d, Language.Hindi, d.hindi);
            AddLookupEntry(d, Language.Marathi, d.marathi);
            AddLookupEntry(d, Language.Telugu, d.telugu);
            AddLookupEntry(d, Language.Gujrathi, d.gujarati);
        }

        Debug.Log($"LocalizationManager: Built lookup dictionary with {lookup.Count} normalized keys.");
    }

    private void AddLookupEntry(TextData d, Language lang, string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        string norm = NormalizeForLookup(text, lang);
        if (string.IsNullOrEmpty(norm)) return;
        string key = MakeKey(lang, norm);
        if (!lookup.ContainsKey(key)) lookup.Add(key, d);
    }

    private static string MakeKey(Language lang, string txt) => ((int)lang).ToString() + "|" + txt;

    /// <summary>
    /// Normalize for lookup: remove zero-width, collapse whitespace, strip tags for key, Unicode normalize
    /// (keeps lowercase for English)
    /// </summary>
    private string NormalizeForLookup(string s, Language lang)
    {
        if (string.IsNullOrEmpty(s)) return "";

        // remove zero-width / invisible marks
        string withoutZW = RemoveZeroWidthAndControl(s);

        // collapse whitespace
        string collapsed = Regex.Replace(withoutZW, @"\s+", " ").Trim();

        // remove tags for key
        string withoutTags = Regex.Replace(collapsed, "<.*?>", "");

        // unicode normalize
        string normalized = withoutTags.Normalize(NormalizationForm.FormC);

        if (lang == Language.English)
            normalized = normalized.ToLowerInvariant();

        return normalized;
    }

    private static string RemoveZeroWidthAndControl(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        char[] remove = new char[] { '\u200C', '\u200D', '\u200B', '\uFEFF', '\u200E', '\u200F' };
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            if (Array.IndexOf(remove, ch) >= 0) continue;
            if (char.IsControl(ch) && ch != '\n' && ch != '\r' && ch != '\t') continue;
            sb.Append(ch);
        }
        return sb.ToString();
    }

    /// <summary>
    /// STRICT mapping: try exact normalized key only (optionally handle simple outer tag rewrap).
    /// Returns a translation string re-wrapped with outer tags/whitespace if needed.
    /// Returns null if no exact JSON match exists for the authoring string.
    /// </summary>
    public string GetTranslationStrict(string sourceText, Language sourceLang, Language targetLang)
    {
        if (string.IsNullOrEmpty(sourceText)) return null;
        if (sourceLang == targetLang) return sourceText;
        if (IsNumericText(sourceText)) return sourceText;

        // Normalize full string to create key
        string normalized = NormalizeForLookup(sourceText, sourceLang);
        string key = MakeKey(sourceLang, normalized);
        if (lookup.TryGetValue(key, out var data))
        {
            string target = GetFieldByLanguage(data, targetLang);
            if (target == null) return null;
            // rewrap outer tags if source had them
            var wrap = ExtractOuterTagPair(sourceText);
            if (wrap.found)
            {
                return wrap.leading + wrap.openTag + target + wrap.closeTag + wrap.trailing;
            }
            return target;
        }

        // If key didn't match, try inner-only if there is a simple outer tag
        var tagWrap = ExtractOuterTagPair(sourceText);
        if (tagWrap.found)
        {
            string innerNorm = NormalizeForLookup(tagWrap.inner, sourceLang);
            string innerKey = MakeKey(sourceLang, innerNorm);
            if (lookup.TryGetValue(innerKey, out var data2))
            {
                string targetInner = GetFieldByLanguage(data2, targetLang);
                if (targetInner == null) return null;
                return tagWrap.leading + tagWrap.openTag + targetInner + tagWrap.closeTag + tagWrap.trailing;
            }
        }

        // STRICT: no other fallbacks
        return null;
    }

    private bool IsNumericText(string s) => Regex.IsMatch(s ?? "", @"^\s*[\d\.\,\%]+\s*$");

    private string GetFieldByLanguage(TextData d, Language lang)
    {
        if (d == null) return null;
        switch (lang)
        {
            case Language.English: return d.english;
            case Language.Hindi: return d.hindi;
            case Language.Marathi: return d.marathi;
            case Language.Telugu: return d.telugu;
            case Language.Gujrathi: return d.gujarati;
            default: return null;
        }
    }

    [Serializable]
    private class Wrapper { public List<TextData> Items; }

    #endregion

    #region Discovery & Registration

    void DiscoverAndAttachReplacers()
    {
        var allTexts = UnityEngine.Object.FindObjectsOfType<TMP_Text>(true);

        foreach (var t in allTexts)
        {
            if (t == null || t.gameObject == null) continue;
            if (!t.gameObject.scene.isLoaded) continue;

            // SKIP the heading lang text object if it's assigned
            if (HeadingLangText != null && t == HeadingLangText)
            {
                Debug.Log($"LocalizationManager: Skipping localization for HeadingLangText component: {t.gameObject.name}");
                continue;
            }

            if (t.gameObject.CompareTag("Non_LocalisezText"))
            {
                Debug.Log($"Skipping localization for TMP_Text with tag 'Non_LocalisezText' on GameObject: {t.gameObject.name}");
            }
            else
            {
                var replacer = t.GetComponent<LanguageReplacer>();
                if (replacer == null) replacer = t.gameObject.AddComponent<LanguageReplacer>();
                replacer.Initialize();
                RegisterReplacer(replacer);
            }
        }

        var allInputs = UnityEngine.Object.FindObjectsOfType<TMP_InputField>(true);
        foreach (var inp in allInputs)
        {
            if (inp == null || inp.gameObject == null) continue;
            if (!inp.gameObject.scene.isLoaded) continue;
            if (inp.gameObject.CompareTag("Non_LocalisezText"))
            {
                Debug.Log($"Skipping localization for TMP_Text with tag 'Non_LocalisezText' on GameObject: {inp.gameObject.name}");
            }
            else
            {
                var replacer = inp.GetComponent<LanguageReplacer>();
                if (replacer == null) replacer = inp.gameObject.AddComponent<LanguageReplacer>();
                replacer.Initialize();
                RegisterReplacer(replacer);
            }
        }

        var allDropdowns = UnityEngine.Object.FindObjectsOfType<TMP_Dropdown>(true);
        foreach (var dd in allDropdowns)
        {
            if (dd == null || dd.gameObject == null) continue;
            if (!dd.gameObject.scene.isLoaded) continue;
            if (dd.gameObject.CompareTag("Non_LocalisezText"))
            {
                Debug.Log($"Skipping localization for TMP_Text with tag 'Non_LocalisezText' on GameObject: {dd.gameObject.name}");
            }
            else
            {
                var replacer = dd.GetComponent<LanguageReplacer>();
                if (replacer == null) replacer = dd.gameObject.AddComponent<LanguageReplacer>();
                replacer.Initialize();
                RegisterReplacer(replacer);
            }
        }

        /* foreach (var t in allTexts)
         {
             if (t == null || t.gameObject == null) continue;
             if (!t.gameObject.scene.isLoaded) continue;
             var replacer = t.GetComponent<LanguageReplacer>();
             if (replacer == null) replacer = t.gameObject.AddComponent<LanguageReplacer>();
             replacer.Initialize();
             RegisterReplacer(replacer);
         }

         var allInputs = UnityEngine.Object.FindObjectsOfType<TMP_InputField>(true);
         foreach (var inp in allInputs)
         {
             if (inp == null || inp.gameObject == null) continue;
             if (!inp.gameObject.scene.isLoaded) continue;
             var replacer = inp.GetComponent<LanguageReplacer>();
             if (replacer == null) replacer = inp.gameObject.AddComponent<LanguageReplacer>();
             replacer.Initialize();
             RegisterReplacer(replacer);
         }

         var allDropdowns = UnityEngine.Object.FindObjectsOfType<TMP_Dropdown>(true);
         foreach (var dd in allDropdowns)
         {
             if (dd == null || dd.gameObject == null) continue;
             if (!dd.gameObject.scene.isLoaded) continue;
             var replacer = dd.GetComponent<LanguageReplacer>();
             if (replacer == null) replacer = dd.gameObject.AddComponent<LanguageReplacer>();
             replacer.Initialize();
             RegisterReplacer(replacer);
         } */
    }

    public void RegisterReplacer(LanguageReplacer replacer)
    {
        if (replacer == null) return;
        if (!registeredReplacers.Contains(replacer))
        {
            registeredReplacers.Add(replacer);
            replacer.OnRegistered(currentLanguage);
        }
    }

    #endregion

    #region Language change & application

    int LanguageToDropdownIndex(Language lang)
    {
        switch (lang)
        {
            case Language.English: return 0;
            case Language.Gujrathi: return 1;
            case Language.Hindi: return 2;
            case Language.Marathi: return 3;
            case Language.Telugu: return 4;
            default: return 0;
        }
    }

    public void SelectLanguage(int index)
    {
        Language newLang;
        switch (index)
        {
            case 0: newLang = Language.English; break;
            case 1: newLang = Language.Gujrathi; break;
            case 2: newLang = Language.Hindi; break;
            case 3: newLang = Language.Marathi; break;
            case 4: newLang = Language.Telugu; break;
            default:
                Debug.LogError($"Invalid language index {index} selected.");
                return;
        }

        currentLanguage = newLang;

        if (LanguageController.instance != null)
        {
            LanguageController.instance.Language = newLang;
            LanguageController.instance.ChangeLanguage = true;
        }

        ApplyLanguageToAll(newLang);

        //LocalizedDropdown[] allDropdowns =
        //    FindObjectsOfType<LocalizedDropdown>(true);

        //foreach (var drop in allDropdowns)
        //{
        //    drop.RefreshDropdown();
        //}



        // Re-apply + verify loop (stronger)
        StartCoroutine(MultipleReapplies(newLang, 3, 0.15f));
        StartCoroutine(VerifyAllReplaced(newLang));

        isEnglishLanguageSelected = newLang == Language.English;

        //  if (MenuController.instance != null && MenuController.instance.Arrow != null)
        // MenuController_SUM.Instance.Arrow.transform.localRotation = Quaternion.Euler(0, 0, 180);

        // Update ActiveLanguage string for other scripts that might use it
        switch (newLang)
        {
            case Language.English: ActiveLanguage = "English"; break;
            case Language.Gujrathi: ActiveLanguage = "Gujarati"; break;
            case Language.Hindi: ActiveLanguage = "Hindi"; break;
            case Language.Marathi: ActiveLanguage = "Marathi"; break;
            case Language.Telugu: ActiveLanguage = "Telugu"; break;
        }

        // Use helper methods to update Audio, Button UI and Heading Text
        SetAudioForLanguage(newLang);
        UpdateLanguageButtonUI(index);
        UpdateHeadingLanguageText(newLang);
        Menu_AMD.Instance.OnLanguageChanged();
        LanguagePanel.SetActive(false);
        FadeScreen?.SetActive(false);
        arrowLanguage.transform.rotation = Quaternion.Euler(180, 0, 0);
        isOn = true;
    }

    private IEnumerator MultipleReapplies(Language targetLanguage, int count, float delay)
    {
        for (int i = 0; i < count; i++)
        {
            yield return new WaitForSeconds(delay);
            ApplyLanguageToAll(targetLanguage);
        }
    }

    /// <summary>
    /// Apply language strictly using replacer's AuthoringText as the lookup key.
    /// If no match in JSON, keep authoring text as-is (do not convert it).
    /// </summary>
    public void ApplyLanguageToAll(Language targetLanguage)
    {
        foreach (var r in registeredReplacers.ToList())
        {
            if (r == null) continue;

            // Use AuthoringText (the original authoring string captured on Initialize) if available.
            string authoring = !string.IsNullOrEmpty(r.AuthoringText) ? r.AuthoringText : r.GetCurrentDisplayedText();
            Language authorLang = r.AuthoringLanguage;

            if (string.IsNullOrEmpty(authoring))
            {
                // Nothing to do
                continue;
            }

            // Strict exact lookup using authoring text
            string translation = GetTranslationStrict(authoring, authorLang, targetLanguage);

            if (translation != null)
            {
                // We found a strict JSON mapping -> apply that translation for the selected language
                r.LastRawAppliedFromJson = translation; // store what we applied
                r.ApplyTranslation(translation, targetLanguage);
                // Keep AuthoringText unchanged (so future toggles use the same key)
            }
            else
            {
                // NO mapping found -> show original authoring text unchanged (do not convert)
                r.LastRawAppliedFromJson = null;

                // Ensure displayed text is authoring text (if some previous step changed it)
                // Also ensure font matches authoring language so text remains readable
                r.IgnoreNextMonitor = true; // suppress monitor for this forced write
                r.SetTextWithoutConversion(authoring, authorLang);
                r.IgnoreNextMonitor = false;

                // Keep LastDisplayedText updated
                r.LastDisplayedText = r.GetCurrentDisplayedText();
            }
        }
    }

    /// <summary>
    /// Verify every replacer reaches the target language (or remains the authoring text if no JSON mapping).
    /// Will re-apply up to verificationAttempts times.
    /// </summary>
    private IEnumerator VerifyAllReplaced(Language targetLanguage)
    {
        int attempt = 0;

        while (attempt < verificationAttempts)
        {
            yield return new WaitForSeconds(Math.Max(monitorInterval * 1.5f, 0.05f));

            bool allGood = true;
            var unmatched = new List<string>();

            foreach (var r in registeredReplacers.ToList())
            {
                if (r == null) continue;
                string displayed = r.GetCurrentDisplayedText();
                if (string.IsNullOrEmpty(displayed)) continue;

                // If this replacer had a mapping, displayed should be targetLanguage (or numeric)
                if (!string.IsNullOrEmpty(r.LastRawAppliedFromJson))
                {
                    Language detected = r.DetectLanguageFromString(displayed);
                    if (detected != targetLanguage && !IsNumericText(displayed))
                    {
                        allGood = false;
                        unmatched.Add($"{r.gameObject.name}: '{displayed}' (detected {detected})");
                    }
                }
                else
                {
                    // No mapping -> should remain authoring text (we assume authoring text is acceptable)
                    string authoring = r.AuthoringText ?? "";
                    if (!string.Equals(NormalizeForLookup(displayed, r.AuthoringLanguage), NormalizeForLookup(authoring, r.AuthoringLanguage), StringComparison.Ordinal))
                    {
                        allGood = false;
                        unmatched.Add($"{r.gameObject.name}: displayed='{displayed}' expected authoring='{authoring}'");
                    }
                }
            }

            if (allGood)
            {
                Debug.Log("LocalizationManager: Verification passed - all texts are in expected form for " + targetLanguage);
                yield break;
            }
            else
            {
                Debug.LogWarning($"LocalizationManager: Verification attempt {attempt + 1} failed. Re-applying language. Unmatched count: {unmatched.Count}");
                ApplyLanguageToAll(targetLanguage);
            }

            attempt++;
        }

        Debug.LogWarning("LocalizationManager: Verification completed with remaining mismatches after maximum attempts.");
    }

    #endregion

    public void SetLocalizedText(TMP_Text target, string englishKey)
    {
        string translated = GetTranslationStrict(englishKey, Language.English, currentLanguage);
        var replacer = target.GetComponent<LanguageReplacer>();
        if (replacer != null)
        {
            replacer.ApplyTranslation(translated, currentLanguage);
            replacer.AuthoringText = englishKey;
            replacer.AuthoringLanguage = Language.English;
        }
    }

    #region Monitoring external changes

    private IEnumerator MonitorRegisteredReplacers()
    {
        var wait = new WaitForSecondsRealtime(Math.Max(0.02f, monitorInterval));
        while (true)
        {
            var snapshot = registeredReplacers.ToArray();
            foreach (var r in snapshot)
            {
                if (r == null) continue;
                try
                {
                    var displayed = r.GetCurrentDisplayedText();
                    //Debug.Log("Yat 1 Localization");

                    // If this change was caused by our own ApplyTranslation recently, skip once
                    if (r.IgnoreNextMonitor)
                    {
                        r.IgnoreNextMonitor = false;
                        r.LastDisplayedText = displayed ?? "";
                        continue;
                    }

                    // If nothing changed, continue
                    if (string.Equals(displayed, r.LastDisplayedText, StringComparison.Ordinal))
                        continue;

                    // If displayed text changed externally (user edited in inspector or runtime), treat it as new authoring text
                    // Capture it as authoring so future translations will use it as source key.
                    r.AuthoringText = displayed ?? "";
                    r.AuthoringLanguage = r.DetectLanguageFromString(r.AuthoringText);
                    r.LastDisplayedText = displayed ?? "";

                    // After capturing new authoring text, attempt to re-apply current language
                    string strictTranslation = GetTranslationStrict(r.AuthoringText, r.AuthoringLanguage, currentLanguage);
                    if (strictTranslation != null)
                    {
                        r.LastRawAppliedFromJson = strictTranslation;
                        r.ApplyTranslation(strictTranslation, currentLanguage);
                        Debug.Log($"Yat 2 Localization:  ");
                    }
                    else
                    {
                        r.LastRawAppliedFromJson = null;
                        // keep authoring text shown and font matching authoring language
                        r.IgnoreNextMonitor = true;
                        r.SetTextWithoutConversion(r.AuthoringText, r.AuthoringLanguage);
                        r.IgnoreNextMonitor = false;
                        r.LastDisplayedText = r.GetCurrentDisplayedText();
                        Debug.Log("Yat 3 Localization");

                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError("LocalizationManager monitor error: " + ex);
                }
            }

            yield return wait;
        }
    }

    #endregion

    #region Helpers for tags

    // Detect single outer tag wrap like: leadingWhitespace + <tag ...> inner </tag> + trailingWhitespace
    private (bool found, string leading, string openTag, string inner, string closeTag, string trailing) ExtractOuterTagPair(string s)
    {
        if (string.IsNullOrEmpty(s)) return (false, "", "", "", "", "");
        var m = Regex.Match(s, @"^(\s*)(<(?<tag>\w+)[^>]*>)(.*?)(</\k<tag>>)(\s*)$", RegexOptions.Singleline);
        if (!m.Success) return (false, "", "", "", "", "");
        return (true, m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value, m.Groups[4].Value, m.Groups[5].Value);
    }

    #endregion
}