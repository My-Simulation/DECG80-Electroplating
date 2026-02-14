using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager;

public class Menu_LOR : MonoBehaviour, IMenu
{
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Sprite[] MenuSprites;

    [SerializeField] Button _menuButton;
    [SerializeField] Button _introductionButton;
    [SerializeField] Button _labelButton;
    [SerializeField] Button _activityButton;
    [SerializeField] Button _quizButton;
    public Button MenuButton { get => _menuButton; set => _menuButton = value; }
    public Button IntroductionButton { get => _introductionButton; set => _introductionButton = value; }
    public Button LabelButton { get => _labelButton; set => _labelButton = value; }
    public Button ActivityButton { get => _activityButton; set => _activityButton = value; }
    public Button QuizButton { get => _quizButton; set => _quizButton = value; }

    public List<Button> AllButtons = new List<Button>();

    void Start()
    {
        MenuButton.onClick.AddListener(OnClick_MenuButton);
        IntroductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ActivityButton.onClick.AddListener(OnClick_ActivityButton);
        QuizButton.onClick.AddListener(OnClick_QuizButton);
        if(NumericalButton != null)
        {
            NumericalButton.onClick.AddListener(OnClick_NumericalsButton);
        }
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        if(NumericalButton != null)
        {
            AllButtons.Add(NumericalButton);
        }
        //Find and assign your activity from here
        Activity = FindObjectOfType<Activity_LOR>();
        if(SceneManager.GetActiveScene().name == "Simulation_TTO")
        {
            Activity = FindObjectOfType<Activity_TTO>();
        }
        else if(SceneManager.GetActiveScene().name == "Simulation_KE")
        {
            Activity = FindObjectOfType<Activity_KE>();
        }
    }

    #region ResetRegion
    public void ResetOthers(Button btn)
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        foreach(var b in AllButtons)
        {
            if(b != btn)
            {
                UnBoldMe(b);
                if(b.GetComponent<Image>().sprite == ButtonSprites[1])
                {
                    //we need to reset this part and then move forward
                    if(b == IntroductionButton)
                    {
                        IntroductionPanel.SetActive(false);
                    }
                    else if(b == ActivityButton)
                    {
                        Activity.ResetActivity();
                    }
                    else if(b == QuizButton || b == NumericalButton)
                    {
                        QuizPanel.SetActive(false);
                    }
                    b.GetComponent<Image>().sprite = ButtonSprites[0];
                }
            }
        }
    }
    #endregion

    #region Button Clicks
    public IActivity Activity;
    public void OnClick_ActivityButton()
    {
        OnClick_MenuButton();
        ResetOthers(ActivityButton);
        ActivityButton.GetComponent<Image>().sprite = ButtonSprites[1];
        BoldMe(ActivityButton);
        Activity.ResetActivity();
        Activity.StartActivity();
    }

    public GameObject IntroductionPanel;
    public void OnClick_IntroductionButton()
    {
        OnClick_MenuButton();
        if (SceneManager.GetActiveScene().name == "Simulation_KE")
        {
            FindFirstObjectByType<Activity_KE>().ObservationTable.SetActive(false);
            UnBoldMe(FindFirstObjectByType<Activity_KE>().ObservationTableButton);
            FindFirstObjectByType<Activity_KE>().ObservationTableButton.GetComponent<Image>().sprite = ButtonSprites[0];
        }
        ResetOthers(IntroductionButton);
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
        IntroductionPanel.SetActive(true);
        if (SceneManager.GetActiveScene().name == "Simulation_KE")
        {
            AudioManager.instance.Play(3);
        }
        else
        {
            AudioManager.instance.Play(1);
        }
    }
    public void OnClickContinueIntro()
    {
        UnBoldMe(IntroductionButton);
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        IntroductionPanel.SetActive(false);
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
    }

    public void OnClick_LabelButton()
    {
        //Not available in this simulation.
    }

    [SerializeField] GameObject EssentialsPanel;
    public void OnClick_MenuButton()
    {
        if(MenuButton.GetComponent<Image>().sprite == MenuSprites[0])
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[1];
            EssentialsPanel.SetActive(true);
            if(STATIC.FindObjectByName("HeaderPopup").activeInHierarchy)
            {
                STATIC.FindObjectByName("HeaderPopup").SetActive(false);
            }
        }
        else
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[0];
            EssentialsPanel.SetActive(false);
        }
    }

    public List<Question> QuizQuestions;
    public GameObject QuizPanel;
    public void OnClick_QuizButton()
    {
        OnClick_MenuButton();
        ResetOthers(QuizButton);
        QuizButton.GetComponent<Image>().sprite = ButtonSprites[1];
        BoldMe(QuizButton);
        //Do the actual thing here
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions, null);
        if(SceneManager.GetActiveScene().name == "Simulation_KE")
        {
            FindFirstObjectByType<Activity_KE>().ObservationTable.SetActive(false);
            UnBoldMe(FindFirstObjectByType<Activity_KE>().ObservationTableButton);
            FindFirstObjectByType<Activity_KE>().ObservationTableButton.GetComponent<Image>().sprite = ButtonSprites[0];
        }
        if (SceneManager.GetActiveScene().name != "Simulation_KE")
        {
            AudioManager.instance.Play(7);
        }
    }

    public Button NumericalButton;
    public List<Question> NumericalQuestions;
    public void OnClick_NumericalsButton()
    {
        OnClick_MenuButton();
        ResetOthers(NumericalButton);
        NumericalButton.GetComponent<Image>().sprite = ButtonSprites[1];
        BoldMe(NumericalButton);
        //Do the actual thing here
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(NumericalQuestions, null);
        AudioManager.instance.Play(4);
    }

    public void ResetAllMenuButtons()
    {
        //Not implemented
    }
    #endregion

    #region Camera Focuses
    public void CameraFocusForActivity()
    {

    }

    public void CameraFocusForIntroduction()
    {

    }

    public void CameraFocusForLabel()
    {

    }

    public void CameraFocusForMenu()
    {

    }

    public void CameraFocusForQuiz()
    {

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

    #region Audio
    public List<Question> HookQuestion;
    public void WelcomeAudio()
    {
        StartCoroutine(PlayWelcomeAudio());
    }
    IEnumerator PlayWelcomeAudio()
    {
        yield return new WaitForSeconds(1);
        AudioManager.instance.Play(0);
        if(HookQuestion.Count != 0)
        {
            //This is special case starting from KE for Hook activity
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion,OnHookQuestionAnswered, "Let us explore");
        }
        else if(SceneManager.GetActiveScene().name == "Simulation_TTO")
        {
            Desc2Box.SetActive(true);
            Desc2Text.text = "<b>Let us explore</b><br>Have you ever wondered why we can see through some materials while others completely block our view?";
        }
    }
    public GameObject Desc2Box;
    public TMP_Text Desc2Text;
    IEnumerator WaitAndRun(Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
    }
    void OnHookQuestionAnswered()
    {
        if(SceneManager.GetActiveScene().name == "Simulation_LOR")
        {
            MenuButton.interactable = true;
            STATIC.FindObjectByName("HeaderPopup").SetActive(true);
            STATIC.FindObjectByName("HeaderPopup").transform.GetChild(0).GetComponent<TMP_Text>().text = "Click on the bottom left corner of your screen";
            return;
        }
        else
        {
            AudioManager.instance.Play(1);
            float length = AudioManager.instance.sounds[1].clip.length;
            Invoke(nameof(PlayWelcomeLate), length);
        }
    }
    public void OnClickNextInTTO()
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        MenuButton.interactable = true;
        FindObjectOfType<Activity_TTO>().HeaderPopup.SetActive(true);
        FindObjectOfType<Activity_TTO>().HeaderText.text = "Click on the bottom left corner of your screen";
    }
    void PlayWelcomeLate()
    {
        AudioManager.instance.Play(2);
        MenuButton.interactable = true;
    }
    #endregion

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

    #region Utility
    public TMP_FontAsset Bold;
    public TMP_FontAsset Normal;
    public void BoldMe(Button b)
    {
        b.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Bold;
    }
    public void UnBoldMe(Button b)
    {
        b.transform.GetChild(0).GetComponent<GetTranslation>().style = FontStyles.Normal;
    }

    public GameObject LangDropdown;
    public GameObject Arrow;
    public void OnClick_LangButton()
    {
        LangDropdown.SetActive(!LangDropdown.activeInHierarchy);
        if(LangDropdown.activeInHierarchy)
        {
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        }
        else
        {
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        }
    }
    #endregion
}
