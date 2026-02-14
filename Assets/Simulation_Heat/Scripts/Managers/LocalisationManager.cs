using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using System;

public class LocalisationManager : MonoBehaviour
{
    [SerializeField] public TMP_FontAsset HindiFont;
    [SerializeField] public TMP_FontAsset GujratiFont;
    [SerializeField] public TMP_FontAsset EnglishFont;
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Button[] LangButtons;
    public string ActiveLanguage;
    public event Action OnLanguageChanged;
    public static LocalisationManager instance;

    private void Awake()
    {
        instance = this;
    }

    public void UpdateLanguagetexts()
    {
        OnLanguageChanged?.Invoke();
    }

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string url = Application.absoluteURL;
        Dictionary<string, string> parameters = GetQueryParameters(url);
        string displayText = "";

        if (parameters.ContainsKey("lang"))
        {
            string langValue = parameters["lang"].ToLower(); // Case-insensitive comparison
            if (langValue == "english")
            {
                displayText = "Language: english";
                SetLang("english"); // Call the method with "english"
            }
            else if (langValue == "gujrati")
            {
                displayText = "Language: gujrati";
                SetLang("gujrati"); // Call the method with "gujrati"
            }
            else
            {
                displayText = "Invalid language. Use 'english' or 'gujrati'.";
            }
        }
        else
        {
            displayText = "No 'lang' parameter found.";
        }

#else

#endif

        SetCommonWords();
        //AddTranslationsManually();
        List<TMP_Text> AllTexts = GetAllTMPTextsInScene();
        foreach (var t in AllTexts)
        {
            if (t.gameObject.name != "LanguageName" && t.gameObject.name != "TotalTimeText" &&
                t.gameObject.name != "CurrentTimeText" && t.gameObject.name != "Value")
            {
                t.gameObject.AddComponent<GetTranslation>();
            }
        }
    }
    void SetCommonWords()
    {
        // Helper method to update or add a TranslationSet
        void UpdateOrAddTranslation(string english, string gujarati)
        {
            var existingTranslation = translationSets.FirstOrDefault(t => t.English == english);
            if (existingTranslation != null)
            {
                // Update the existing Gujarati value
                existingTranslation.Gujarati = gujarati;
            }
            else
            {
                // Add new TranslationSet if it doesn't exist
                translationSets.Add(new TranslationSet { English = english, Gujarati = gujarati });
            }
        }

        foreach (var t in STATIC._commonWords)
        {
            UpdateOrAddTranslation(t.Eng, t.Guj);
        }

        // Add or update translations
        UpdateOrAddTranslation("Introduction", "5lZRI");
        UpdateOrAddTranslation("Label", ",[A,");
        UpdateOrAddTranslation("Experiment", "›IMU");
        UpdateOrAddTranslation("Practice", "›[lS8;");
        UpdateOrAddTranslation("Continue", "RF,] ZFBM");
        UpdateOrAddTranslation("Quiz", "›X|MøZL");
        UpdateOrAddTranslation("Activity", "›J'ltT");
        UpdateOrAddTranslation("Observation", "VJ,MSG");
        UpdateOrAddTranslation("Submit", ";AlD8");
        UpdateOrAddTranslation("OK", "AZFAZ");
        UpdateOrAddTranslation("Incorrect", "BM8]");
        UpdateOrAddTranslation("Correct", ";FR]");
        UpdateOrAddTranslation("Click on Show Process button.", "XM ›M;[; A8G 5Z lS,S SZMP");
        UpdateOrAddTranslation("Labels", ",[A,");
        UpdateOrAddTranslation("Let us recall", "RF,M 5]GZFJT\"G SZLV[");
        UpdateOrAddTranslation("Let us explore", "RF,M JW] HF6LV[");
        UpdateOrAddTranslation("Today is a new learning day", "VFHGM lNJ; S\\.S GJ]\\ XLBJFGM K[P");
        UpdateOrAddTranslation("Let us discuss", "RF,M RRF\" SZLV[");

        UpdateOrAddTranslation("Conduction of Heat", "pQDFG]\\ JCG");
        UpdateOrAddTranslation("Heat conduction is the process where heat energy is transferred from a hotter object to a cooler one, mainly through direct contact. This is common in metals, which are good conductors of heat.", "pQDFG]\\ JCG V[ V[S ›lS|IF K[4 H[DF\\ pQDFG]\\ UZD 5NFY\"DF\\YL 9\\0F 5NFY\"DF\\ D]bItJ[ ;LWF ;\\5S\" £FZF lJlGDI YFI K[P VF WFT]VMDF\\ ;FDFgI K[4 H[ pQDFGF ;FZF JFCS K[P");
        UpdateOrAddTranslation("Activity", "›J'lø");
        UpdateOrAddTranslation("Click the metal rod to clamp it to the stand.", "WFT]GF ;l/IFG[ :8[g0 ;FY[ 5S0 DF8[ T[GF 5Z lS,S SZMP");
        UpdateOrAddTranslation("Stick iron nails on the metal rod with the help of wax.", "DL6GL DNNYL WFT]GF ;l/IF\\ 5Z ,MB\\0GF BL,F RM\\8F0MP");
        UpdateOrAddTranslation("Stick iron nails", ",MB\\0GF BL,F RM\\8F0M");
        UpdateOrAddTranslation("Click the burner to light it and place it at the end of the metal rod.", "AG\"ZG[ ›HJl,T SZJF DF8[ T[GF 5Z lS,S SZM VG[ T[G[ WFT]GF ;l/IFGF K[0[ D}SMP");
        UpdateOrAddTranslation("Click on the Show Process button.", "›lS|IF ATFJM A8G 5Z lS,S SZMP");
        UpdateOrAddTranslation("Good Conductors", ";]JFCS");
        UpdateOrAddTranslation("Poor Conductors", "D\\N pQDFJFCS");
        UpdateOrAddTranslation("Start burners", "AG\"ZG[ RF,] SZM");
        UpdateOrAddTranslation("Reset", "›J'lø ZL;[8 SZM");
        UpdateOrAddTranslation("Hot water rises, while the colder water from the sides moves downward toward the heat source. This colder water then gets heated and rises, creating a continuous cycle until the entire body of water is heated. This mode of heat transfer is known as convection.", "UZD 5F6L p5Z TZO R0[ K[4 HIFZ[ AFH]VMYL 9\\0] 5F6L pQDFGF :+MT TZO GLR[ TZO HFI K[P VF 9\\0] 5F6L UZD Y.G[ p5Z R0[ K[4 H[ ;TT RÃ AGFJ[ K[ HIF\\ ;]WL ;DU| 5F6L UZD G Y. HFIP pQDFGF ›;Z6GL VF 5£lTG[ pQDFGIG TZLS[ VM/BJFDF\\ VFJ[ K[P");
        UpdateOrAddTranslation("Click measure button and measure temperature of dark container.", "DF5 A8G 5Z lS,S SZM VG[ xIFD 5F+G]\\ TF5DFG DF5MP");
        UpdateOrAddTranslation("Measure", "DF5");
        UpdateOrAddTranslation("68.9°C", "&(P) l0U|L ;[P");
        UpdateOrAddTranslation("38.7°C", "#(P* l0U|L ;[P");
        UpdateOrAddTranslation("Which of these materials is the best conductor of heat?", "VFDF\\YL SIM 5NFY\" pQDFGM z[Q9 JFCS K[m");
        UpdateOrAddTranslation("copper rod", "TF\\AFGF ;l/IFG]\\");
        UpdateOrAddTranslation("wood rod", ",FS0FGF ;l/IFG]\\");
        UpdateOrAddTranslation("plastic rod", "%,Fl:8S ;l/IFG]\\");
        UpdateOrAddTranslation("glass rod", "SFRGF ;l/IFG]\\");
        UpdateOrAddTranslation("Incorrect! Wood is a poor conductor of heat.", "BM8]\\4 ,FS0]\\ D\\N pQDFJFCS K[P");
        UpdateOrAddTranslation("Incorrect! Plastic is a poor conductor of heat.", "BM8]\\4 %,Fl:8S D\\N pQDFJFCS K[P");
        UpdateOrAddTranslation("Incorrect! Glass is a poor conductor of heat.", "BM8]\\4 SFR D\\N pQDFJFCS K[P");
        UpdateOrAddTranslation("Why do we wear woolen clothes in winter?", "V56[ lXIF/FDF\\ ÈGGF S50F\\ S[D 5C[ZLV[ KLV[m");
        UpdateOrAddTranslation("Wool is a good conductor of heat and keeps us warm.", "ÈG pQDFG]\\ ;]JFCS K[ VG[ VF56G[ UZD ZFB[ K[P");
        UpdateOrAddTranslation("Wool traps air, which reduces heat loss by conduction and convection.", "ÈG CJFG[ HS0[ K[4 H[ pQDFJCG VG[ pQDFGIG £FZF pQDFG[ VJU6[ K[P");
        UpdateOrAddTranslation("Wool reflects sunlight and prevents heat loss by radiation.", "ÈG ;}I\"›SFXG[ ›lTlA\\lAT SZ[ K[ VG[ pQDFlJlSZ6 £FZF pQDFG[ 38TF\\ ZMS[ K[P");
        UpdateOrAddTranslation("Wool absorbs sweat and keeps us cool.", "ÈG 5Z;[JM XMQFL ,[ K[ VG[ VF56G[ 9\\0S VF5[ K[P");
        UpdateOrAddTranslation("Correct! Wool has air pockets that act as insulators, preventing heat loss from the body.", ";FR]\\4 ÈGDF\\ CJFGF SF6F CMI K[4 H[ VJFCSM TZLS[ SFD SZ[ K[ VG[ XZLZDF\\YL pQDFG[ 38TF\\ ZMS[ K[P");
        UpdateOrAddTranslation("Incorrect! Wool is a poor conductor of heat, which is why it keeps us warm, not because it conducts heat.", "BM8]\\4 ÈG D\\N pQDFJFCS K[4 T[YL H T[ VF56G[ UZD ZFB[ K[4 V[8,F DF8[ GCL\\ S[ T[ pQDFJCG SZ[ K[P");
        UpdateOrAddTranslation("Incorrect! Wool does not significantly reflect heat; its insulating property is more important in keeping us warm.", "BM8]\\4 ÈG pQDFG[ GM\\W5F+ ZLT[ ›lTlA\\lAT SZT]\\ GYL; VF56G[ UZDL VF5JFDF\\ T[GF VJFCS U]6WDM\" JW] DCtJ5}\"6 K[P");
        UpdateOrAddTranslation("Incorrect! Wool does absorb some moisture, but its primary function in winter is insulation, not cooling.", "BM8]\\4 ÈG YM0M E[H XMQFL ,[ K[4 5Z\\T] lXIF/FDF\\ T[G]\\ D]bI SFI\" T[ VJFCS K[4 9\\0S VF5T]\\ GYLP");
        UpdateOrAddTranslation("Light colours reflect heat and loose clothes allow air circulation.", "C/JF Z\\UM UZDLG[ ›lTlA\\lAT SZ[ K[4 VG[ -L,F S50F\\ CJFG[ HJF N[ K[P");
        UpdateOrAddTranslation("Light colours absorb heat, and loose clothes trap warmth.", "C/JF Z\\UM UZDLG[ ›lTlA\\lAT SZ[ K[ VG[ -L,F S50F\\ CJFG[ HJF N[ K[P");
        UpdateOrAddTranslation("Loose clothes prevent heat from escaping, keeping us warm.", "C/JF Z\\UM UZDL XMQFL ,[ K[4 VG[ -L,F S50F\\ UZDLG[ ZMS[ K[P");
        UpdateOrAddTranslation("Light colours reflect heat and loose clothes make the body warmer.", "-L,F S50F\\ UZDLG[ ACFZ GLS/TF\\ V8SFJ[ K[4 H[GF SFZ6[ VF56[ UZD ZCLV[ KLV[P");
        UpdateOrAddTranslation("Correct! Light colours reflect solar radiation, reducing heat absorption, and loose clothes allow better airflow, which helps in cooling.", ";FR]\\4 C/JF Z\\UM ;¡Z pQDFlJlSZ6G[ ›lTlA\\lAT SZ[ K[4 UZDLG]\\ XMQF6 38F0[ K[4 VG[ -L,F S50F\\ CJFGF ›JFCG[ JW] ;FZL ZLT[ ;]lGlù|T SZ[ K[4 H[ XZLZG[ 9\\0] ZFBJFDF\\ DNN SZ[ K[P");
        UpdateOrAddTranslation("Incorrect! Light colours do not absorb heat; dark colours do.", "BM8]\\4 C/JF Z\\UM pQDF XMQFTF GYL; 3F8F Z\\UM pQDF XMQFL ,[ K[P");
        UpdateOrAddTranslation("Incorrect! Loose clothes allow heat to escape rather than prevent it.", "BM8]\\4 -L,F S50F\\ pQDFG[ ZMSJFG[ AN,[ V[G[ ACFZ GLS/JFGL TS VF5[ K[P");
        UpdateOrAddTranslation("Incorrect! While dark colours and tight clothes may feel uncomfortable in summer, the primary reason for choosing light colours and loose clothes is their reflective and breathable properties, not just discomfort.", "BM8]\\4 pGF/FDF\\ 3F8F Z\\UM VG[ R]:T S50F\\ V:J:YTF VG]EJL XS[ K[4 5Z\\T] C/JF Z\\UM VG[ -L,F S50F\\ 5;\\N SZJFG]\\ D]bI SFZ6 DF+ V:J:YTF GCL\\4 56 T[DGF ›lTlA\\lAT VG[ ùF; ,[JFI V[JF U]6WDM\" 56 K[P");
        UpdateOrAddTranslation("Correct", ";FR]\\");
        UpdateOrAddTranslation("Incorrect", "BM8]\\");
        UpdateOrAddTranslation("Correct!", ";FR]\\");
        UpdateOrAddTranslation("Incorrect!", "BM8]\\");
        UpdateOrAddTranslation("Let us explore", "RF,M JW] HF6LV[");
        UpdateOrAddTranslation("Labels", ",[A<;");
        UpdateOrAddTranslation("Label", ",[A<;");
        UpdateOrAddTranslation("Conclusion: The clinical thermometer is specifically designed to measure only the temperature of the human body, which is between 35°C and 42 °C.", "lGQSQF\"o lS,GLS, YZDMDL8Z BF; SZLG[ DFGJ XZLZG]\\ TF5DFG DF5JF DF8[ ZRFI[, K[4 H[ #5 l0U|L ;[P VG[ $Z l0U|L ;[P GL JrR[ CMI K[P");
        UpdateOrAddTranslation("OK", "AZFAZ");
        UpdateOrAddTranslation("Ok", "AZFAZ");
        UpdateOrAddTranslation("The mercury is stable", "5FZM l:YZ K[");
        UpdateOrAddTranslation("Activity-1", "›J'tlT 1");
        UpdateOrAddTranslation("Activity 1", "›J'tlT 1");
        UpdateOrAddTranslation("True", ";FR]\\");
        UpdateOrAddTranslation("Transfer of vibrations from the tuning fork to the water", "wJlGvRLl5IFYL 5F6LDF\\ S\\5GG]\\ ›;FZ6");
        UpdateOrAddTranslation("Click on the torch.", "8M\"R 5Z lS,S SZMP");
        UpdateOrAddTranslation("If no light can pass through an object, it is an opaque object.", "HM SM. ›SFX 5NFY\"DF\\YL 5;FZ Y. XSTM GYL4 TM T[ V5FZNX\"S 5NFY\" K[P");
        UpdateOrAddTranslation("Suppose you want to wrap a gift but still want the recipient to see what’s inside. Which material should you use?", "WFZM S[ TDFZ[ SM. E[8G[ ,5[8LG[ 5[S SZJL K[ 5Z\\T] T[D KTF\\ TD[ .rKM KM S[ ›F%TSTF\" V\\NZ X]\\ K[ T[ HM. XS[P TM TD[ SIF 5NFY\"GM p5IMU SZXMm");
        UpdateOrAddTranslation("Why do shopkeepers often use clear plastic or glass for display cases?", "N]SFGNFZM ›NX\"GGF 5F+M DF8[ :5Q8 %,Fl:8S VYJF SFRGM p5IMU XF DF8[ SZ[ K[m");
        UpdateOrAddTranslation("Because plastic and glass are cheaper than wood", "SFZ6 S[ %,Fl:8S VG[ SFR V[ ,FS0F SZTF\\ ;:T]\\ K[");
        UpdateOrAddTranslation("Incorrect! Frosted glass is translucent and helps spread light evenly without glare.", "BM8]\\4 N}lWIM SFR 5FZEF;S K[ VG[ R/SF8 lJGF ;DFGZ]5[ ›SFX O[,FJJFDF\\ DNN SZ[ K[P");
        UpdateOrAddTranslation("Hide ray diagram", "lSZ6GL VFS'lT K]5FJM");
        UpdateOrAddTranslation("Hide Ray Diagram", "lSZ6GL VFS'lT K]5FJM");
        UpdateOrAddTranslation("Mark Point", "lA\\N] lRlÓT SZM");
        UpdateOrAddTranslation("Click on the Mark point button.", "lA\\N] lRlÓT SZM A8G 5Z lS,S SZMP");
        UpdateOrAddTranslation("opposite", "lJZ]£");
        UpdateOrAddTranslation("A person stands before a mirror and shines a flashlight straight at it. If the light hits the mirror without any tilt (at 0 degrees), what will be the angle of reflection?", "V[S jIlST VZL;F ;FD[ ÈEM ZCL T[GF 5Z ;LWM 8MR\"GM ›SFX 5F0[ K[P HM ›SFX SM. 56 J/F\\S lJGF VZL;F 5Z VF5FT YFI s_ V\\X 5Zf4 TM 5ZFJT\"G SM6 S[8,M CX[m");
        UpdateOrAddTranslation("180°", "180°");
        UpdateOrAddTranslation("A light ray is incident on a plane mirror at an angle of 20° to the normal. What will be the angle of reflection?", "V[S ›SFXG]\\ lSZ6 V[ ;DT, VZL;F 5Z ,\\AYL Z_ l0U|LGF B}6F 5Z VF5FT YFI K[P 5ZFJT\"G SM6 X]\\ CX[m");
        UpdateOrAddTranslation("Correct! The law of reflection states that the angle of incidence equals the angle of reflection.", ";FRM HJFA4 5ZFJT\"GGM lGID H6FJ[ K[ S[ VF5FTSM6 5ZFJT\"GSM6 H[8,M K[P");
        UpdateOrAddTranslation("Regular reflection", "lGIlDT 5ZFJT\"G");
        UpdateOrAddTranslation("Diffused reflection", "VlGIlDT 5ZFJT\"G");
        UpdateOrAddTranslation("No reflection", "SM. 5ZFJT\"G GCL\\");
        UpdateOrAddTranslation("Scattered reflection", "K}8]\\KJFI]\\ 5ZFJT\"G");
        UpdateOrAddTranslation("Regular Reflection", "lGIlDT 5ZFJT\"G");
        UpdateOrAddTranslation("Diffused Reflection", "VlGIlDT 5ZFJT\"G");
        UpdateOrAddTranslation("No Reflection", "SM. 5ZFJT\"G GCL\\");
        UpdateOrAddTranslation("Scattered Reflection", "K}8]\\KJFI]\\ 5ZFJT\"G");
        UpdateOrAddTranslation("Incorrect! Diffused reflection happens on rough surfaces, like a wall.", "BM8M HJFA4 NLJF,M H[JL BZAR0L ;5F8L 5Z VlGIlDT 5ZFJT\"G HMJF D/[ K[P");
        UpdateOrAddTranslation("Correct! The reflective surface ensures drivers can see the signs clearly at night.", ";FRM HJFA4 5ZFJT\"S ;5F8LVM BFTZL SZ[ K[ S[ 0=F.JZM ZF+[ ;\\S[TM :5Q8 ZLT[ HM. XS[ K[P");
        UpdateOrAddTranslation("Incorrect! The signs reflect light, they do not store and emit it.", "BM8M HJFA4 5ZFJT\"S ;5F8LVM BFTZL SZ[ K[ S[ 0=F.JZM ZF+[ ;\\S[TM :5Q8 ZLT[ HM. XS[ K[P");

        UpdateOrAddTranslation("Activity 1", "›J'lø !");
        UpdateOrAddTranslation("Activity 2", "›J'lø Z");
        UpdateOrAddTranslation("Bacteria", "A[S8[lZIF");
        UpdateOrAddTranslation("Fungi", "O}U");
        UpdateOrAddTranslation("Algae", ",L,");
        UpdateOrAddTranslation("Protozoa", "›“J");
        UpdateOrAddTranslation("પેરામિશીયમ", "5[ZFlDXLID");
        UpdateOrAddTranslation("યુગ્લીના", "I]u,LGF");
        UpdateOrAddTranslation("અમીબા", "VDLAF");
        UpdateOrAddTranslation("Correct! The given organism is the algae Spirogyra which is multicellular.", ";FRM HJFA4 VF5[, ;}1D“J ,L, :5FIZMUFIZF K[4 H[ AC]SMQFL K[P");
        UpdateOrAddTranslation("Start", "X~VFT SZM");
        UpdateOrAddTranslation("Click on the Store Data button.", "DFlCTL ;\\U|C A8G 5Z lS,S SZMP");
        UpdateOrAddTranslation("Reset Activity", "›J'lø ZL;[8 SZM");
    }
    void SetLang(string language)
    {
        if(language == "gujrati")
        {
            Invoke(nameof(SetGujratiAsLang), 1);
        }
        else
        {
            Invoke(nameof(SetEnglishAsLang), 1);
        }
    }

    void SetGujratiAsLang()
    {
        SetLanguage(1);
    }
    void SetEnglishAsLang()
    {
        SetLanguage(0);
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

    [Serializable]
    public class TranslationSet
    {
        public string English;
        public string Gujarati;
        public string Hindi;
        public char[] charsForNextLine; // Array of characters that trigger a newline before them
        public bool isNextLine;
        public bool includeFirstOccurrence; // New field to control newline before first occurrence

        public TranslationSet(string english, string gujarati, string hindi, char[] nextLineChars = null,
            bool useNextLine = false, bool includeFirstOccurrence = false)
        {
            English = english;
            Gujarati = gujarati;
            Hindi = hindi;
            charsForNextLine = nextLineChars ?? new char[0]; // Default to empty array if null
            isNextLine = useNextLine;
            this.includeFirstOccurrence = includeFirstOccurrence;
        }

        public TranslationSet()
        {
        }

        // Check if the set contains the input string with at least 90% similarity
        public bool Contains(string input, float similarityThreshold = 0.9f)
        {
            return GetSimilarity(English, input) >= similarityThreshold ||
                   GetSimilarity(Gujarati, input) >= similarityThreshold ||
                   GetSimilarity(Hindi, input) >= similarityThreshold;
        }

        // Get the translation for the specified language with next-line formatting
        public string GetTranslation(string targetLanguage)
        {
            string rawTranslation;
            switch (targetLanguage.ToLower())
            {
                case "english": rawTranslation = English; break;
                case "gujarati": rawTranslation = Gujarati; break;
                case "hindi": rawTranslation = Hindi; break;
                default: return null;
            }

            if (isNextLine && charsForNextLine.Length > 0)
            {
                return FormatWithNextLine(rawTranslation, charsForNextLine);
            }
            return rawTranslation;
        }

        // Format the text by adding newlines before any of the specified characters
        private string FormatWithNextLine(string text, char[] nextLineChars)
        {
            if (string.IsNullOrEmpty(text) || nextLineChars.Length == 0) return text;

            List<char> textChars = text.ToCharArray().ToList();
            System.Text.StringBuilder formattedText = new System.Text.StringBuilder();

            bool addNewlineBefore = includeFirstOccurrence; // Start with includeFirstOccurrence value
            for (int i = 0; i < textChars.Count; i++)
            {
                char currentChar = textChars[i];

                if (nextLineChars.Contains(currentChar))
                {
                    if (addNewlineBefore)
                    {
                        formattedText.Append("\n"); // Add newline before the character
                    }
                    else
                    {
                        addNewlineBefore = true; // For subsequent occurrences, add newline
                    }
                }

                formattedText.Append(currentChar);
            }

            return formattedText.ToString().Trim(); // Trim to remove excess whitespace
        }

        // Calculate similarity between two strings using a simple percentage match
        private float GetSimilarity(string source, string target)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target)) return 0f;
            int distance = ComputeLevenshteinDistance(source, target);
            float maxLength = Mathf.Max(source.Length, target.Length);
            return 1f - (distance / maxLength); // Similarity as a percentage (1 = identical, 0 = completely different)
        }

        // Levenshtein Distance calculation
        private int ComputeLevenshteinDistance(string s, string t)
        {
            int[,] d = new int[s.Length + 1, t.Length + 1];
            for (int i = 0; i <= s.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= t.Length; j++) d[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = (s[i - 1] == t[j - 1]) ? 0 : 1;
                    d[i, j] = Mathf.Min(
                        d[i - 1, j] + 1, // Deletion
                        d[i, j - 1] + 1, // Insertion
                        d[i - 1, j - 1] + cost // Substitution
                    );
                }
            }
            return d[s.Length, t.Length];
        }
    }

    public TMP_Text HeadingLangText;

    public void SetLanguage(int index)
    {
        if (index == 0)
        {
            ActiveLanguage = "English";
            HeadingLangText.font = EnglishFont;
            HeadingLangText.text = "English";
            AudioManager.instance.SetAudiosToEnglish();
            LangButtons[0].GetComponent<Image>().sprite = ButtonSprites[1];
            LangButtons[1].GetComponent<Image>().sprite = ButtonSprites[0];
        }
        else if (index == 1)
        {
            ActiveLanguage = "Gujarati";
            HeadingLangText.font = GujratiFont;
            HeadingLangText.text = "U]HZFTL";
            AudioManager.instance.SetAudiosToGujarati();
            LangButtons[0].GetComponent<Image>().sprite = ButtonSprites[0];
            LangButtons[1].GetComponent<Image>().sprite = ButtonSprites[1];
        }
        else if (index == 2)
        {
            // Add Hindi logic here if needed
        }
        OnLanguageChanged?.Invoke();
    }

    public List<TranslationSet> translationSets;


    public List<TMP_Text> GetAllTMPTextsInScene()
    {
        List<TMP_Text> tmpTexts = new List<TMP_Text>();
        GameObject[] allObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject obj in allObjects)
        {
            TMP_Text[] textsInObject = obj.GetComponentsInChildren<TMP_Text>(true);
            tmpTexts.AddRange(textsInObject);
        }
        return tmpTexts;
    }

    // Method to get translation from any input language to target language with similarity
    public string GetTranslation(string input, string targetLanguage, float similarityThreshold = 0.9f)
    {
        // Find the translation set that contains the input string with at least 90% similarity
        float passedSimilarity = similarityThreshold;
        if (input.Contains("Correct") || input.Contains("Incorrect") || input == "Regular reflection" || input == "Diffused reflection  " || input == "lGIlDT 5ZFJT\"G" || input == "VlGIlDT 5ZFJ\"TG  " || input == "Irregular reflection")
        {
            passedSimilarity = 1;
        }
        TranslationSet matchingSet = translationSets.FirstOrDefault(set => set.Contains(input, passedSimilarity));

        if (matchingSet != null)
        {
            string result = matchingSet.GetTranslation(targetLanguage);
            if (result != null)
            {
                return result;
            }
            else
            {
                Debug.LogWarning($"Target language '{targetLanguage}' not supported.");
                return input; // Return input if target language is invalid
            }
        }

        //Debug.LogWarning($"No translation found for input: '{input}' with {similarityThreshold * 100}% similarity.");
        return input; // Return input if no match found
    }
}