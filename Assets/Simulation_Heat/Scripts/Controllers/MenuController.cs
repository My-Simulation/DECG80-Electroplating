using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
using static QuizManager;

public class MenuController : MonoBehaviour
{
    #region Singleton
    public static MenuController instance;
    #endregion

    #region Unity Essentials
    [Header("Core Assets")]
    public bool isInPracticeMode;
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] GameObject _allButtonsHolder;
    [SerializeField] GameObject _allTabsHolder;
    [SerializeField] Button _practiceButton;
    private void Start()
    {
        _menuButton.onClick.AddListener(OnClick_MenuButton);
        _labelButton.onClick.AddListener(OnClick_LabelButton);
        _introductionButton.onClick.AddListener(OnClick_IntroductionButton);
        _audioButton.onClick.AddListener(OnClick_AudioButton);
        _practiceButton.onClick.AddListener(OnClickPracticeButton);
    }
    
    #endregion

    #region Menu Button Handling
    [Header("Menu Button")]
    [SerializeField] Button _menuButton;
    [SerializeField] Sprite[] _menuButtonSprites;
    [SerializeField] GameObject _menuPanel;
    [SerializeField] GameObject HeaderPopup;
    [SerializeField] GameObject CommonButton;
    private int _menuButtonState;
    private Vector3 originalScale;

    private void Awake()
    {
        instance = this;
        originalScale = _menuPanel.transform.localScale;
        _menuPanel.SetActive(false);
    }

    public void OnClick_MenuButton()
    {
        if (_menuButtonState == 0)
        {
            _menuPanel.SetActive(true);
            _menuButtonState = 1;
            if(STATIC.FindObjectByName("HeaderPopup").activeInHierarchy)
            {
                STATIC.FindObjectByName("HeaderPopup").SetActive(false);
            }
        }
        else
        {
            _menuPanel.SetActive(false);
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            _menuButtonState = 0;
        }
        _menuButton.GetComponent<Image>().sprite = _menuButtonSprites[_menuButtonState];
    }
    #endregion

    #region Labels Button Handling
    [Header("Labels Button")]
    [SerializeField] Button _labelButton;
    public GameObject _conductionLabels;
    public GameObject _convectionLabels;
    public GameObject _radiationLabels;
    public GameObject _commonButton;
    [SerializeField] Color GreyishTextColor;
    private int LabelIndex = 0;
    public bool IsLabelsOn;
    public void OnClick_LabelButton()
    {
        ResetCameraFocus();
        ResetAllButtonsState();
        OnClick_MenuButton();
        ResetAllActivities();
        ResetAllButtonsTextStyle();
        GameManager.instance.QuizPanel.SetActive(false);
        if(LabelIndex == 0)
        {
            LabelIndex = 1;
            _labelButton.GetComponent<Image>().sprite = ButtonSprites[LabelIndex];
            _labelButton.GetComponentInChildren<TMP_Text>().color = Color.white;
            _labelButton.transform.GetChild(0).GetComponent<TMP_Text>().font = BoldFont;
            SetLabels(true);
        }
        else
        {
            LabelIndex = 0;
            _labelButton.GetComponent<Image>().sprite = ButtonSprites[LabelIndex];
            _labelButton.GetComponentInChildren<TMP_Text>().color = GreyishTextColor;
            SetLabels(false);
        }
        TipsManager.instance.ResetAllLabels();
    }
    void SetLabels(bool isOn)
    {
        IsLabelsOn = isOn;
        TurnOffAllLabels();
        _commonButton.SetActive(false);
        if (isOn)
        {
            AudioManager.instance.Play(1);
            GameManager.instance.TurnOffAll();
            GameManager.instance.GoodConductorsTab.SetActive(false);
            GameManager.instance.BadConductorsTab.SetActive(false);
            if(StateManager.instance.ActiveState == StateManager.GameState.Conduction)
            {
                GameManager.instance.Conduction_Activity_GO.SetActive(true);
                if(GameManager.instance.Conduction_Activity_GO.transform.GetComponentInChildren<Activity_Conduction>().isMadeInvisible)
                {
                    GameManager.instance.Conduction_Activity_GO.GetComponentInChildren<Activity_Conduction>().MoveMainModelInSide(-10000);
                }
                FindObjectOfType<Activity_Conduction>().ResetConductionActivity();
                GameManager.instance.Conduction_Activity_GO.transform.localPosition = new Vector3(-9, 0, 0);
                _conductionLabels.SetActive(true);
                CameraController.instance.model = GameManager.instance.FocusPoint_Conduction.transform;
            }
            else if(StateManager.instance.ActiveState == StateManager.GameState.Convection)
            {
                GameManager.instance.Convection_Activity_GO.SetActive(true);
                _convectionLabels.SetActive(true);
                GameManager.instance.Convection_Activity_GO.GetComponent<Activity_Convection>().ResetConvectionActivity();
                CameraController.instance.model = GameManager.instance.FocusPoint_Convection.transform;
            }
            else if(StateManager.instance.ActiveState == StateManager.GameState.Radiation)
            {
                GameManager.instance.Radiation_Activity_GO.SetActive(true);
                _radiationLabels.SetActive(true);
                GameManager.instance.Radiation_Activity_GO.GetComponent<Activity_Radiation>().ResetRadiation();
                CameraController.instance.model = GameManager.instance.FocusPoint_Radiation.transform;
            }
        }
    }
    public void ResetAllActivities(bool isSoftReset = false)
    {
        if (StateManager.instance.ActiveState == StateManager.GameState.Radiation)
        {
            GameManager.instance.Radiation_Activity_GO.GetComponent<Activity_Radiation>().ResetRadiation(isSoftReset);
        }
        else if (StateManager.instance.ActiveState == StateManager.GameState.Convection)
        {
            GameManager.instance.Convection_Activity_GO.GetComponent<Activity_Convection>().ResetConvectionActivity(isSoftReset);
        }
        else if (StateManager.instance.ActiveState == StateManager.GameState.Conduction)
        {
            FindObjectOfType<Activity_Conduction>().ResetConductionActivity(isSoftReset);
        }
        TabManager.instance.EnableButtons();
        HeaderPopup.SetActive(false);
        CommonButton.SetActive(false);
    }
    public void TurnOffAllLabels()
    {
        _conductionLabels.SetActive(false);
        _convectionLabels.SetActive(false);
        _radiationLabels.SetActive(false);
    }
    #endregion

    #region Introduction Button Handling
    [Header("Introduction Button")]
    [SerializeField] Button _introductionButton;
    [SerializeField] GameObject _introductionPanel;

    public void OnClick_IntroductionButton()
    {
        QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _labelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];
        if(_menuPanel.activeInHierarchy)
        {
            OnClick_MenuButton();
        }
        TurnOffAllLabels();
        ResetAllActivities();
        ResetCameraFocus();
        ResetAllButtonsTextStyle();
        GameManager.instance.QuizPanel.SetActive(false);
        _introductionPanel.SetActive(true);
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
        _practiceButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Normal;
        QuizButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Normal;
        //_introductionButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Bold;
    }
    public void OnClickContinueInIntro()
    {
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        ResetAllActivities();
        _introductionPanel.SetActive(false);
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
    }
    #endregion

    #region Quiz Button Handling

    [Header("Quiz Section")]
    public Button QuizButton;
    public List<Question> questions;
    public void OnClick_QuizButton()
    {
        //Let's reset the buttons manually here except the given button
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _labelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];

        _introductionPanel.SetActive(false);

        ResetCameraFocus();
        OnClick_MenuButton();
        ResetAllActivities();
        TurnOffAllLabels();
        ResetAllButtonsTextStyle();
        //if (QuizButton.GetComponent<Image>().sprite == ButtonSprites[0])
        //{
        //    //We need to call the function here
        //    AudioManager.instance.Play(15);
        //    GameManager.instance.QuizPanel.SetActive(true);
        //    GameManager.instance.QuizPanel.GetComponent<QuizManager>().Initialize(questions, null);
        //    QuizButton.GetComponent<Image>().sprite = ButtonSprites[1];
        //    QuizButton.transform.GetChild(0).GetComponent<TMP_Text>().font = BoldFont;
        //}
        //else
        //{
        //    QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        //    GameManager.instance.QuizPanel.SetActive(false);
        //}
        AudioManager.instance.Play(15);
        GameManager.instance.QuizPanel.SetActive(true);
        GameManager.instance.QuizPanel.GetComponent<QuizManager>().Initialize(questions, null);
        QuizButton.GetComponent<Image>().sprite = ButtonSprites[1];
        _practiceButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Normal;
        QuizButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Bold;
        _introductionButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Normal;
    }

    public void ResetAllButtonsState()
    {
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _labelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[0];
        QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
    }
    public void ResetCameraFocus()
    {
        CameraController.instance.FocusOnChild(CameraController.instance.focusedObject);
    }
    #endregion

    #region AudioButton Handling
    public Sprite[] AudioSprites;
    public Button _audioButton;
    public Slider _audioSlider;
    bool isMute;
    public void OnClick_AudioButton()
    {
        if(isMute)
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

    #region PracticeButtonRegion
    public void OnClickPracticeButton()
    {
        OnClick_MenuButton();
        ResetAllButtonsTextStyle();
        _introductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _labelButton.GetComponent<Image>().sprite = ButtonSprites[0];
        QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
        _introductionPanel.SetActive(false);
        ResetAllActivities();
        ResetCameraFocus();
        GameManager.instance.QuizPanel.SetActive(false);
        GameManager.instance.OnClick_StartActivity();
        _practiceButton.GetComponent<Image>().sprite = ButtonSprites[1];
        _practiceButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Bold;
        QuizButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Normal;
        _introductionButton.transform.GetChild(0).GetComponent<GetTranslationsHeat>().style = FontStyles.Normal;
    }
    #endregion

    #region Language Button Handling
    public GameObject ArrowIcon;
    public GameObject LanguageDropdown;
    public void OnClick_LanguageButton()
    {
        if (LanguageDropdown.activeInHierarchy)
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

    public TMP_FontAsset SimpleFont;
    public TMP_FontAsset BoldFont;
    public void ResetAllButtonsTextStyle()
    {
        QuizButton.transform.GetChild(0).GetComponent<TMP_Text>().font = SimpleFont;
        _introductionButton.transform.GetChild(0).GetComponent<TMP_Text>().font = SimpleFont;
        _labelButton.transform.GetChild(0).GetComponent<TMP_Text>().font = SimpleFont;
        _practiceButton.transform.GetChild(0).GetComponent<TMP_Text>().font = SimpleFont;
    }
}
