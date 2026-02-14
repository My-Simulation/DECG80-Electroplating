using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;

public class MenuController_Microorganisms : MonoBehaviour
{
    public GameObject Activity_Gameobject;
    public GameObject Microorganisms_Gameobject;
    public GameObject Microorganism_FirstArrow;
    #region Unity Essentials
    public static MenuController_Microorganisms instance;
    private void Awake()
    {
        instance = this;
        originalScale = _menuPanel.transform.localScale;
        _menuPanel.transform.localScale = Vector3.zero;
        _menuPanel.SetActive(false);
    }

    private void Start()
    {
        //Write code here for start
        LabelButton.onClick.AddListener(OnClick_LabelButton);
        Label2Button.onClick.AddListener(OnClickLabelType2);
        _quizButton.onClick.AddListener(OnClickQuizButton);
        _menuButton.onClick.AddListener(OnClick_MenuButton);
        _audioButton.onClick.AddListener(OnClick_AudioButton);
        _introductionButton.onClick.AddListener(OnClickIntroButton);
        _practiceButton.onClick.AddListener(OnClickPracticeButton);
    }
    #endregion

    #region Label Button Handling
    public Button LabelButton;
    public GameObject MicroorganismsLabels;
    public GameObject[] MicroorganismsForLabel1;
    public GameObject[] MicroorganismsForLabel2;
    public GameObject[] AllMicroorganisms;
    public Sprite[] ButtonSprites;
    private int _labelIndex;
    public void OnClick_LabelButton()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        AudioManager.instance.Play(2);
        ResetQuiz();
        OnClick_MenuButton();
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];
        Label2Button.GetComponent<Image>().sprite = ButtonSprites[0];
        _introductionPanel.SetActive(false);
        ResetAllButtonsTextStyle();
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[1];
        Activity_Gameobject.SetActive(false);
        MicroorganismsLabels.SetActive(true);
        TurnOffAllMicroorganisms();
        TurnOnLabel1Microorganisms();
        LabelButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Bold;
        TipsManager.instance.ResetAllLabels();
    }
    public Button Label2Button;
    public void OnClickLabelType2()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        ResetQuiz();
        OnClick_MenuButton();
        FocusOnBaseActivity();
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _introductionPanel.SetActive(false);
        ResetAllButtonsTextStyle();

        Label2Button.GetComponent<Image>().sprite = ButtonSprites[1];
        Activity_Gameobject.SetActive(false);
        MicroorganismsLabels.SetActive(true);
        TurnOffAllMicroorganisms();
        TurnOnLabel2Microorganisms();
        Label2Button.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Bold;

    }
    void TurnOffAllMicroorganisms()
    {
        foreach(var g in AllMicroorganisms)
        {
            g.SetActive(false);
        }
    }
    void TurnOnLabel1Microorganisms()
    {
        foreach(var g in MicroorganismsForLabel1)
        {
            g.SetActive(true);
        }
    }
    void TurnOnLabel2Microorganisms()
    {
        foreach (var g in MicroorganismsForLabel2)
        {
            g.SetActive(true);
        }
    }
    public void ResetLabels()
    {
        _labelIndex = 0;
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        MicroorganismsLabels.SetActive(false);
    }
    #endregion

    #region Menu Button Handling
    [Header("Menu Button")]
    [SerializeField] Button _menuButton;
    [SerializeField] Sprite[] _menuButtonSprites;
    [SerializeField] GameObject _menuPanel;

    private int _menuButtonState;
    private Vector3 originalScale;

    public void OnClick_MenuButton()
    {
        //Things to do in game when we want to go in menu
        GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();

        if (_menuButtonState == 0)
        {
            _menuPanel.SetActive(true);
            _menuPanel.transform.localScale = Vector3.one;
            _menuButtonState = 1;
            if(STATIC.FindObjectByName("HeaderPopup").activeInHierarchy)
            {
                STATIC.FindObjectByName("HeaderPopup").SetActive(false);
            }
        }
        else
        {
            _menuPanel.SetActive(false);
            _menuButtonState = 0;
        }
        _menuButton.GetComponent<Image>().sprite = _menuButtonSprites[_menuButtonState];
    }
    #endregion

    #region Quiz Button Handling
    public Button _quizButton;
    public GameObject QuizPanel;
    public List<Question> questions;
    public List<GameObject> organismModels;
    bool isInQuiz;
    int currentQuesIndex = 0;
    public void OnClickQuizButton()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        AudioManager.instance.Play(4);
        ResetLabels();
        OnClick_MenuButton();
        FocusOnBaseActivity();
        _introductionPanel.SetActive(false);
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];
        Label2Button.GetComponent<Image>().sprite = ButtonSprites[0];
        ResetAllButtonsTextStyle();
        Activity_Gameobject.SetActive(false);
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[1];
        GameManager_Microorganisms.instance.Microorganisms_Gameobject.SetActive(false);

        currentQuesIndex = 0;
        foreach (var g in organismModels)
        {
            g.SetActive(false);
        }


        organismModels[currentQuesIndex].SetActive(true);
        isInQuiz = true;
        //we need to init the quiz
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(questions, null);
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[1];
        _quizButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Bold;
    }
    public void OnCorrectAnswer()
    {
        currentQuesIndex++;
        foreach (var g in organismModels)
        {
            g.SetActive(false);
        }
        if (organismModels.Count == currentQuesIndex)
        {
            ResetQuiz();
        }
        else
        {
            organismModels[currentQuesIndex].SetActive(true);
            GameManager_Microorganisms.instance.Microorganisms_Gameobject.SetActive(false);
        }
    }
    public void ResetQuiz()
    {
        isInQuiz = false;
        QuizPanel.SetActive(false);
        currentQuesIndex = 0;
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        foreach (var g in organismModels)
        {
            g.SetActive(false);
        }
        GameManager_Microorganisms.instance.Microorganisms_Gameobject.SetActive(true);
    }
    #endregion

    #region Introducton Button Handling
    public Button _introductionButton;
    public GameObject _introductionPanel;
    public void OnClickIntroButton()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        OnClick_MenuButton();
        ResetQuiz();
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];
        Label2Button.GetComponent<Image>().sprite = ButtonSprites[0];
        ResetAllButtonsTextStyle();
        ResetForIntroButton();
        AudioManager.instance.Play(1);
        _introductionPanel.SetActive(true);
        QuizPanel.SetActive(false);
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
        TurnOffAllMicroorganisms();
        TurnOnLabel1Microorganisms();
    }
    public void OnClickContinueIntro()
    {
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _introductionPanel.SetActive(false);
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
    }
    public void ResetForIntroButton()
    {
        ResetLabels();
        FocusOnBaseActivity();
        CameraController.instance.ResetFocus();
        Activity_Gameobject.SetActive(false);
        Microorganisms_Gameobject.SetActive(true);
    }
    #endregion

    [SerializeField] Transform MicroorganismActivityFocusPoint;
    [SerializeField] Transform BaseFocusPoint;
    public void FocusOnMicroorganismsActivity()
    {
        CameraController.instance.model = MicroorganismActivityFocusPoint;
        CameraController.instance.ResetFocus();
    }
    public void FocusOnBaseActivity()
    {
        CameraController.instance.model = BaseFocusPoint;
        CameraController.instance.ResetFocus();
    }
    #region AudioButton Handling
    public Sprite[] AudioSprites;
    public Button _audioButton;
    public Slider _audioSlider;
    bool isMute;
    public void OnClick_AudioButton()
    {
        if (isMute)
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[0];
            AudioManager.instance.Unmute();
            _audioSlider.interactable = true;
            isMute = false;
            _audioButton.GetComponent<Hover>().enabled = true;
        }
        else
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[1];
            _audioSlider.interactable = false;
            AudioManager.instance.Mute();
            isMute = true;
            _audioButton.GetComponent<Hover>().enabled = false;
        }
    }
    #endregion

    #region Language Button Handling
    public GameObject ArrowIcon;
    public GameObject LanguageDropdown;
    public void OnClick_LanguageButton()
    {
        if(LanguageDropdown.activeInHierarchy)
        {
            ArrowIcon.transform.localRotation = Quaternion.Euler(0, 0, 180);
            LanguageDropdown.SetActive(false);
        }
        else
        {
            ArrowIcon.transform.localRotation = Quaternion.Euler(0, 0, 0);
            LanguageDropdown.SetActive(true);
        }
    }
    #endregion

    #region Practice Button handling
    public Button _practiceButton;
    public void OnClickPracticeButton()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        ResetLabels();
        ResetQuiz();
        OnClick_MenuButton();
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _quizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        Label2Button.GetComponent<Image>().sprite = ButtonSprites[0];
        ResetAllButtonsTextStyle();
        Microorganism[] mrs = FindObjectsByType<Microorganism>(FindObjectsSortMode.InstanceID);
        foreach(var m in mrs)
        {
            m.Reset();
        }
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[1];
        Microorganisms_Gameobject.SetActive(false);
        Activity_Gameobject.SetActive(true);
        CameraController.instance.ResetFocus();
        AudioManager.instance.Play(0);
        FocusOnMicroorganismsActivity();
        Microorganism_FirstArrow.SetActive(true);
        _introductionPanel.SetActive(false);
        _practiceButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Bold;
    }
    #endregion

    #region Font Styling
    public TMP_FontAsset SimpleFont;
    public TMP_FontAsset BoldFont;
    public void ResetAllButtonsTextStyle()
    {
        _quizButton.transform.GetChild(0).GetComponent<GetTranslation>().style= FontStyles.Normal;
        _introductionButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Normal;
        LabelButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Normal;
        Label2Button.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Normal;
        _practiceButton.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Normal;
    }
    public void ResetToBaseGameModels()
    {
        TurnOffAllMicroorganisms();
        TurnOnLabel1Microorganisms();
    }
    #endregion

    public void DelayedAudioForWelcome()
    {
        Invoke(nameof(PlayWelcomeAudio), 1);
    }
    void PlayWelcomeAudio()
    {
        AudioManager.instance.Play(7);
        _menuButton.interactable = true;
        STATIC.FindObjectByName("HeaderPopup").SetActive(true);
        STATIC.FindObjectByName("HeaderPopup").transform.GetChild(0).GetComponent<TMP_Text>().text = "Click on the bottom left corner of your screen";
    }
}