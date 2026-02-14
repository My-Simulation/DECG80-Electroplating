using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager;

public class Menu_POS : MonoBehaviour, IMenu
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
        LabelButton.onClick.AddListener(OnClick_LabelButton);
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        AllButtons.Add(LabelButton);
        
        //Find and assign your activity from here
        Activity = FindObjectOfType<Activity_POS>();
        if (SceneManager.GetActiveScene().name == "Simulation_TTO")
        {
            Activity = FindObjectOfType<Activity_TTO>();
        }
        else if (SceneManager.GetActiveScene().name == "Simulation_KE")
        {
            Activity = FindObjectOfType<Activity_KE>();
        }
    }

    #region ResetRegion
    public void ResetOthers(Button btn)
    {
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
        QuizPanel.SetActive(false);
        foreach (var b in AllButtons)
        {
            if (b != btn)
            {
                UnBoldMe(b);
                if (b.GetComponent<Image>().sprite == ButtonSprites[1])
                {
                    //we need to reset this part and then move forward
                    if (b == IntroductionButton)
                    {
                        IntroductionPanel.SetActive(false);
                    }
                    else if (b == ActivityButton)
                    {
                        Activity.ResetActivity();
                    }
                    else if (b == QuizButton)
                    {
                        QuizPanel.SetActive(false);
                    }
                    else if(b == LabelButton)
                    {
                        LabelsHolder.SetActive(false);
                        CameraController_LOR.instance.ResetFocus();
                        GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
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
        //Do the actual thing here
        Activity.ResetActivity();
        Activity.StartActivity();
        AudioManager.instance.Play(13);
        BoldMe(ActivityButton);
    }

    public GameObject IntroductionPanel;
    public void OnClick_IntroductionButton()
    {
        OnClick_MenuButton();
        ResetOthers(IntroductionButton);
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
        IntroductionPanel.SetActive(true);
        AudioManager.instance.Play(5);
        //BoldMe(IntroductionButton);

    }
    public void OnClickContinueIntro()
    {
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        IntroductionPanel.SetActive(false);
        AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
    }
    public GameObject LabelsHolder;
    public void OnClick_LabelButton()
    {
        ResetOthers(LabelButton);
        OnClick_MenuButton();
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[1];
        //Do the actual thing here
        LabelsHolder.SetActive(true);
        AudioManager.instance.Play(6);
        BoldMe(LabelButton);
        TipsManager.instance.ResetAllLabels();
    }

    [SerializeField] GameObject EssentialsPanel;
    public void OnClick_MenuButton()
    {
        if (MenuButton.GetComponent<Image>().sprite == MenuSprites[0])
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[1];

            //Do the actual thing here
            EssentialsPanel.SetActive(true);
            if (STATIC.FindObjectByName("HeaderPopup"))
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

        //Do the actual thing here
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(QuizQuestions, null);
        AudioManager.instance.Play(7);
        BoldMe(QuizButton);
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

    #region Audio
    public void WelcomeAudio()
    {
        StartCoroutine(PlayWelcomeAudio());
    }

    public List<Question> HookQuestion_1;
    public List<Question> HookQuestion_2;
    IEnumerator PlayWelcomeAudio()
    {
        //Let do the hook activity here.
        yield return new WaitForSeconds(1);
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion_1, HookQuiz_1_Completed);
        yield return new WaitForSeconds(1);
        AudioManager.instance.Play(0);
    }
    void HookQuiz_1_Completed()
    {
        AudioManager.instance.Play(1);
        float length = AudioManager.instance.sounds[1].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager.instance.Play(2), length));
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager>().Initialize(HookQuestion_2, HookQuiz_2_Completed);
    }
    void HookQuiz_2_Completed()
    {
        AudioManager.instance.Play(3);
        float length = AudioManager.instance.sounds[3].clip.length;
        StartCoroutine(WaitAndRun(() =>
        {
            AudioManager.instance.Play(4);
            MenuButton.interactable = true;
            QuizPanel.SetActive(false);
            STATIC.ShowHeaderMessage("Click on the bottom left corner of your screen");
        },
        length));
        
    }
    IEnumerator WaitAndRun(System.Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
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
        if (LangDropdown.activeInHierarchy)
        {
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        }
        else
        {
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        }
    }
}
