using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager_SUM;

public class MenuController_SUM : MonoBehaviour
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
    public GameObject Image_Q1;

    public List<Button> AllButtons = new List<Button>();

    void Start()
    {
        MenuButton.onClick.AddListener(OnClick_MenuButton);
        IntroductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ActivityButton.onClick.AddListener(OnClick_ActivityButton);
        QuizButton.onClick.AddListener(OnClick_QuizButton);
        LabelButton.onClick.AddListener(OnClick_LabelButton);
        _audioButton.onClick.AddListener(OnClick_AudioButton);
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        AllButtons.Add(LabelButton);

        Activity = FindObjectOfType<Activity_SUM>();
    }

    #region ResetRegion
    public void ResetOthers(Button btn)
    {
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
                    else if (b == LabelButton)
                    {
                        LabelsHolder.SetActive(false);
                        CameraController_SUM.instance.ResetFocus();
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
        FindObjectOfType<Activity_SUM>().ClearOldData();
        Image_Q1.SetActive(false);
        ResetOthers(ActivityButton);
        ActivityButton.GetComponent<Image>().sprite = ButtonSprites[1];
        //Do the actual thing here
        Activity.ResetActivity();
        Activity.StartActivity();
        AudioManager_SUM.instance.Play(13);
        BoldMe(ActivityButton);
        CameraController_SUM.instance.ResetFocus();
    }

    public GameObject IntroductionPanel;
    public void OnClick_IntroductionButton()
    {
        OnClick_MenuButton();
        Image_Q1.SetActive(false);
        ResetOthers(IntroductionButton);
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
        IntroductionPanel.SetActive(true);
        AudioManager_SUM.instance.Play(5);
        float len = AudioManager_SUM.instance.sounds[AudioManager_SUM.instance.lastPlayedAudio].clip.length;
        StartCoroutine(WaitAndRun(() =>
        {
            if(IntroductionPanel.activeInHierarchy)
            {
                AudioManager_SUM.instance.Play(6);
            }
        }, len));
        CameraController_SUM.instance.ResetFocus();
    }
    public void OnClickContinueIntro()
    {
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        IntroductionPanel.SetActive(false);
        AudioManager_SUM.instance.StopAudioToBePlayedFromLanguageChange();
    }
    public GameObject LabelsHolder;
    public void OnClick_LabelButton()
    {
        AudioManager_SUM.instance.StopAudioToBePlayedFromLanguageChange();
        AudioManager_SUM.instance.Play(11);
        ResetOthers(LabelButton);
        Image_Q1.SetActive(false);
        OnClick_MenuButton();
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[1];
        LabelsHolder.SetActive(true);
        BoldMe(LabelButton);
        CameraController_SUM.instance.ResetFocus();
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
            if(STATIC.FindObjectByName("HeaderPopup"))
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
        QuizPanel.GetComponent<QuizManager_SUM>().Initialize(QuizQuestions, null);
        AudioManager_SUM.instance.Play(7);
        BoldMe(QuizButton);
        CameraController_SUM.instance.ResetFocus();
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
    public GameObject DescriptionBox;
    public GameObject DescriptionBox_2;
    public TMP_Text DescriptionText;
    public TMP_Text DescriptionText_2;
    IEnumerator PlayWelcomeAudio()
    {
        //Let do the hook activity here.
        yield return new WaitForSeconds(1);
        if(HookQuestion_1.Count != 0)
        {
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager_SUM>().Initialize(HookQuestion_1, HookQuiz_1_Completed);
        }
        else
        {
            DescriptionText.text = "<b>Let us explore</b><br>Deepa measures her table with her handspan. She needs a table cover that is 5 handspans long. She goes to the market and buys a cloth measured by the shopkeeper’s handspan. When she arrives home, she finds the clothes are longer than the table. Why does this happen? How can she measure the cloth accurately?";
            DescriptionBox.SetActive(true);
            DescriptionBox.GetComponent<ContentSizeFitter>().enabled = false;
            StartCoroutine(WaitAndRun(() =>
            {
                DescriptionBox.GetComponent<ContentSizeFitter>().enabled = true;
            },Time.deltaTime));
        }
        yield return new WaitForSeconds(1);
        AudioManager_SUM.instance.Play(3);
    }

    public void OnClickNextButton()
    {
        AudioManager_SUM.instance.Play(2);
        DescriptionText_2.text = "The length of Deepa’s and shopkeeper’s hands are different which causes the confusion and results in faulty measurement. To make it accurate, we need some standard units of measurement.";

        DescriptionBox_2.SetActive(true);
        DescriptionBox_2.GetComponent<ContentSizeFitter>().enabled = false;
        StartCoroutine(WaitAndRun(() =>
        {
            DescriptionBox_2.GetComponent<ContentSizeFitter>().enabled = true;
        }, Time.deltaTime));
        FindObjectOfType<Activity_SUM>().HeaderPopup.SetActive(false);
    }
    public void OnClickCloseHook()
    {
        AudioManager_SUM.instance.Play(10);
        DescriptionBox_2.SetActive(false);
        MenuButton.interactable = true;
        FindObjectOfType<Activity_SUM>().HeaderPopup.SetActive(true);
        FindObjectOfType<Activity_SUM>().HeaderText.text = "Click on the bottom left corner of your screen";
    }
    void HookQuiz_1_Completed()
    {
        AudioManager_SUM.instance.Play(1);
        float length = AudioManager_SUM.instance.sounds[1].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager_SUM.instance.Play(2), length));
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
            AudioManager_SUM.instance.Unmute();
            _audioSlider.interactable = true;
            isMute = false;
            _audioButton.GetComponent<Hover>().enabled = true;
        }
        else
        {
            _audioButton.GetComponent<Image>().sprite = AudioSprites[1];
            _audioSlider.interactable = false;
            AudioManager_SUM.instance.Mute();
            isMute = true;
            _audioButton.GetComponent<Hover>().enabled = false;
        }
    }
    #endregion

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
    public void BoldMe(Button b)
    {
        b.transform.GetChild(0).GetComponent<GetTranslations_SUM>().style = FontStyles.Bold;
    }
    public void UnBoldMe(Button b)
    {
        b.transform.GetChild(0).GetComponent<GetTranslations_SUM>().style = FontStyles.Normal;
    }
}
