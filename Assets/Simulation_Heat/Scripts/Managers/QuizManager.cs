using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [Serializable]
    public class Question
    {
        public string questionText;
        public string[] answers;
        public string[] feedbacks;
        public int correctAnswerIndex;
    }
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public Button[] answerButtons;          // For answers ≤ 23 characters
    public Button[] answerButtons_TwoLines; // For answers 24–45 characters
    public Button[] answerButtons_ThreeLines; // For answers > 45 characters
    public Button continueButton;
    public Button submitButton;
    public Sprite defaultSprite;    // Default button sprite
    public Color SelectedColor;
    public Color SelectedIncorrectColor;
    public Color SelectedCorrectColor;
    public Color FeedbackCorrectColor;
    public Color FeedbackIncorrectColor;

    private List<Question> questions;
    private int currentQuestionIndex;
    private bool isQuizCompleted;
    private Action _onQuizCompleted;
    private int selectedAnswerIndex = -1; // Tracks the selected answer (-1 means none selected)
    private Button[] activeButtonsPerIndex; // Tracks the active button for each answer index

    public float LengthLimit_1;
    public float LengthLimit_2;

    public GameObject QuizResultScreen;
    public int totalQuestions;
    int correctAnswers;
    public TMP_Text HeadingText;

    public void Initialize(List<Question> questionList, Action OnQuizCompleted, string questionHeading = "Question")
    {
        HeadingText = transform.GetChild(0).GetComponent<TMP_Text>();
        HeadingText.text = questionHeading;
        totalQuestions = questionList.Count;
        correctAnswers = 0;
        // Stop any running coroutines to prevent interference
        StopAllCoroutines();

        // Remove existing listeners to avoid duplicates
        continueButton.onClick.RemoveAllListeners();
        submitButton.onClick.RemoveAllListeners();

        // Reset quiz state variables
        isQuizCompleted = false;
        _onQuizCompleted = OnQuizCompleted;
        questions = questionList;
        currentQuestionIndex = 0;
        selectedAnswerIndex = -1;

        // Initialize activeButtonsPerIndex with the maximum possible size
        activeButtonsPerIndex = new Button[answerButtons.Length]; // Max size based on button arrays

        // Reset all buttons and UI elements to their default state
        DeactivateAllButtons();
        ResetButtonStates();
        questionText.text = "";
        feedbackText.text = "";
        continueButton.gameObject.SetActive(false);
        submitButton.gameObject.SetActive(false);

        // Add new listeners
        continueButton.onClick.AddListener(() =>
        {
            OnClick_NextButton();
            AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            if (isQuizCompleted && _onQuizCompleted != null)
            {
                _onQuizCompleted.Invoke();
            }
        });
        submitButton.onClick.AddListener(OnSubmitAnswer);

        // Start the quiz
        ShowQuestion();
        SetButtonsState(true);
    }

    private void ShowQuestion()
    {
        if (currentQuestionIndex < questions.Count)
        {
            continueButton.gameObject.SetActive(false);
            submitButton.gameObject.SetActive(false);
            selectedAnswerIndex = -1; // Reset selected answer
            Question currentQuestion = questions[currentQuestionIndex];
            questionText.text = currentQuestion.questionText;
            if (questionText.text.Length > 165)
            {
                RectTransform rt = questionText.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 145);
            }
            else if(questionText.text.Length > 160)
            {
                RectTransform rt = questionText.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 130);
            }
            else if (questionText.text.Length > 105)
            {
                RectTransform rt = questionText.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 85);
            }
            else if(questionText.text.Length > 90)
            {
                RectTransform rt = questionText.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 80);
            }
            else
            {
                RectTransform rt = questionText.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 70);
            }
            // Deactivate all buttons initially
            DeactivateAllButtons();

            // Get the number of answers for the current question
            int numAnswers = currentQuestion.answers.Length;

            // Ensure we don’t exceed the available buttons
            if (numAnswers > answerButtons.Length)
            {
                Debug.LogError($"Question {currentQuestionIndex} has more answers ({numAnswers}) than available buttons ({answerButtons.Length})!");
                return;
            }

            // Set up buttons based on the number of answers
            for (int i = 0; i < numAnswers; i++)
            {
                int buttonIndex = i;
                int answerLength = currentQuestion.answers[i].Length;

                // Choose the appropriate button array based on length
                Button targetButton;
                if (answerLength <= LengthLimit_1)
                {
                    targetButton = answerButtons[i];
                }
                else if (answerLength <= LengthLimit_2)
                {
                    targetButton = answerButtons_TwoLines[i];
                }
                else
                {
                    targetButton = answerButtons_ThreeLines[i];
                }

                // Store the active button for this index
                activeButtonsPerIndex[i] = targetButton;

                // Configure the selected button
                int sizingRatio = answerLength / 15; // For font sizing if FixFontSizing is used
                // FixFontSizing(targetButton.GetComponentInChildren<TMP_Text>(), sizingRatio);
                targetButton.GetComponentInChildren<TMP_Text>().text = currentQuestion.answers[i];
                targetButton.gameObject.SetActive(true);
                targetButton.GetComponent<Image>().sprite = defaultSprite;
                targetButton.GetComponent<Image>().color = Color.white;
                targetButton.onClick.RemoveAllListeners();
                targetButton.onClick.AddListener(() => OnAnswerSelected(buttonIndex));
            }

            // Deactivate unused buttons
            for (int i = numAnswers; i < answerButtons.Length; i++)
            {
                answerButtons[i].gameObject.SetActive(false);
                answerButtons_TwoLines[i].gameObject.SetActive(false);
                answerButtons_ThreeLines[i].gameObject.SetActive(false);
            }

            feedbackText.text = "";
            AdjustParentSize(); // Adjust layout after setting buttons
            if(HeatLocalisation.instance)
            {
                HeatLocalisation.instance.UpdateLanguagetexts();
            }
            else if(LocalisationManager.instance)
            {
                LocalisationManager.instance.UpdateLanguagetexts();
            }
        }
        else
        {
            Debug.Log("Quiz Finished");
        }
    }

    public void OnAnswerSelected(int index)
    {
        if (selectedAnswerIndex != -1 && selectedAnswerIndex != index)
        {
            activeButtonsPerIndex[selectedAnswerIndex].GetComponent<Image>().color = Color.white; // Reset previous selection
        }

        // Disable correct/incorrect indicators while selecting
        feedbackText.text = "";
        int numAnswers = questions[currentQuestionIndex].answers.Length;
        for (int i = 0; i < numAnswers; i++)
        {
            if (activeButtonsPerIndex[i] != null)
            {
                activeButtonsPerIndex[i].transform.GetChild(1).gameObject.SetActive(false);
                activeButtonsPerIndex[i].transform.GetChild(2).gameObject.SetActive(false);
            }
        }

        selectedAnswerIndex = index;
        activeButtonsPerIndex[index].GetComponent<Image>().color = SelectedColor; // Highlight selection
        submitButton.gameObject.SetActive(true);
    }

    public void OnSubmitAnswer()
    {
        if (selectedAnswerIndex == -1) return;

        ResetButtonStates();
        Question currentQuestion = questions[currentQuestionIndex];

        if (selectedAnswerIndex == currentQuestion.correctAnswerIndex)
        {
            //For Correct Answer
            correctAnswers++;
            feedbackText.text = currentQuestion.feedbacks[selectedAnswerIndex];
            feedbackText.color = FeedbackCorrectColor;
            activeButtonsPerIndex[selectedAnswerIndex].GetComponent<Image>().color = SelectedCorrectColor;
            activeButtonsPerIndex[selectedAnswerIndex].transform.GetChild(1).gameObject.SetActive(true);
            continueButton.gameObject.SetActive(true);
            ProceedToNextQuestion();
            SetButtonsState(false);
            if(SceneManager.GetActiveScene().name == "Simulation_KE")
            {
                AudioManager.instance.Play(4);
            }
            else if(SceneManager.GetActiveScene().name == "Simulation_POS")
            {
                AudioManager.instance.Play(8);
            }
            else if(GameManager.instance)
            {
                AudioManager.instance.Play(16);
            }
            else
            {
                AudioManager.instance.Play(6);
            }
        }
        else
        {
            //For Incorrect Answer
            if(SceneManager.GetActiveScene().name == "Simulation_KE")
            {
                AudioManager.instance.Play(5);
            }
            else if (SceneManager.GetActiveScene().name == "Simulation_POS")
            {
                AudioManager.instance.Play(9);
            }
            else if (GameManager.instance)
            {
                AudioManager.instance.Play(17);
            }
            else
            {
                AudioManager.instance.Play(5);
            }
            activeButtonsPerIndex[currentQuestion.correctAnswerIndex].GetComponent<Image>().color = SelectedCorrectColor;
            activeButtonsPerIndex[currentQuestion.correctAnswerIndex].transform.GetChild(1).gameObject.SetActive(true);
            ProceedToNextQuestion();
            //if(!currentQuestion.feedbacks[currentQuestion.correctAnswerIndex].Contains("light"))
            //{
            //    feedbackText.text = "Incorrect!"+currentQuestion.feedbacks[currentQuestion.correctAnswerIndex].Replace("Correct!","");
            //}
            //else
            //{
            //    feedbackText.text = currentQuestion.feedbacks[currentQuestion.correctAnswerIndex];
            //}
            feedbackText.text = currentQuestion.feedbacks[selectedAnswerIndex];
            feedbackText.color = FeedbackIncorrectColor;
            activeButtonsPerIndex[selectedAnswerIndex].GetComponent<Image>().color = SelectedIncorrectColor;
            activeButtonsPerIndex[selectedAnswerIndex].transform.GetChild(2).gameObject.SetActive(true);
            continueButton.gameObject.SetActive(true);
            SetButtonsState(false);//If we don't want to hold user to answer the ques correctly
        }

        float length = AudioManager.instance.sounds[AudioManager.instance.lastPlayedAudio].clip.length;
        StartCoroutine(WaitAndRun(() => AudioManager.instance.StopAudioToBePlayedFromLanguageChange(), length));
        if (feedbackText.text.Length > 220)
        {
            RectTransform rt = feedbackText.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 185);
        }
        else if (feedbackText.text.Length > 165)
        {
            RectTransform rt = feedbackText.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 155);
        }
        else if (feedbackText.text.Length > 160)
        {
            RectTransform rt = feedbackText.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 140);
        }
        else if (feedbackText.text.Length > 90)
        {
            RectTransform rt = feedbackText.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 130);
        }
        else
        {
            RectTransform rt = feedbackText.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, 70);
        }
        AdjustParentSize();
        submitButton.gameObject.SetActive(false);
    }

    IEnumerator WaitAndRun(Action action, float _t)
    {
        yield return new WaitForSecondsRealtime(_t);
        action();
    }

    void SetButtonsState(bool isOn)
    {
        // Only affect buttons active for the current question
        int numAnswers = questions[currentQuestionIndex].answers.Length;
        for (int i = 0; i < numAnswers; i++)
        {
            if (activeButtonsPerIndex[i] != null)
            {
                activeButtonsPerIndex[i].interactable = isOn;
            }
        }
    }

    public void OnClick_NextButton()
    {
        ResetButtonStates();
        if (isQuizCompleted)
        {
            if(_onQuizCompleted == null)
            {
                QuizResultScreen.SetActive(true);
                QuizResultScreen.GetComponent<QuizResultsHandler>().InitUI(totalQuestions, correctAnswers);
                gameObject.SetActive(false);
                if(MenuController_Microorganisms.instance)
                {
                    MenuController_Microorganisms.instance.ResetQuiz();
                    MenuController_Microorganisms.instance.ResetToBaseGameModels();
                }
            }
            else
            {
                gameObject.SetActive(false);
            }
            if(AudioManager.instance)
            {
                AudioManager.instance.StopAudioToBePlayedFromLanguageChange();
            }
            if (AudioManager_AMD.instance)
            {
                AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
            }
            if (AudioManager_MOT.instance)
            {
                AudioManager_MOT.instance.StopAudioToBePlayedFromLanguageChange();
            }
            if (AudioManager_SUM.instance)
            {
                AudioManager_SUM.instance.StopAudioToBePlayedFromLanguageChange();
            }
        }
        else
        {
            ShowQuestion();
            SetButtonsState(true);
            if(MenuController_Microorganisms.instance)
            {
                MenuController_Microorganisms.instance.OnCorrectAnswer();
            }

        }
    }

    void ResetButtonStates()
    {
        // Reset only the active buttons for the current question
        int numAnswers = questions[currentQuestionIndex].answers.Length;
        for (int i = 0; i < numAnswers; i++)
        {
            if (activeButtonsPerIndex[i] != null)
            {
                activeButtonsPerIndex[i].transform.GetChild(1).gameObject.SetActive(false);
                activeButtonsPerIndex[i].transform.GetChild(2).gameObject.SetActive(false);
                activeButtonsPerIndex[i].GetComponent<Image>().color = Color.white;
                activeButtonsPerIndex[i].GetComponent<Image>().sprite = defaultSprite;
            }
        }
    }

    public void ProceedToNextQuestion()
    {
        if (currentQuestionIndex < questions.Count - 1)
        {
            currentQuestionIndex++;
        }
        else
        {
            isQuizCompleted = true;
        }
    }

    private void DeactivateAllButtons()
    {
        foreach (var b in answerButtons)
        {
            if (b != null)
            {
                b.transform.GetChild(1).gameObject.SetActive(false);
                b.transform.GetChild(2).gameObject.SetActive(false);
                b.gameObject.SetActive(false);
            }
        }
        foreach (var b in answerButtons_TwoLines) {
            if (b != null)
            {
                b.transform.GetChild(1).gameObject.SetActive(false);
                b.transform.GetChild(2).gameObject.SetActive(false);
                b.gameObject.SetActive(false);
            }
        }
        foreach (var b in answerButtons_ThreeLines)
        {
            if (b != null)
            {
                b.transform.GetChild(1).gameObject.SetActive(false);
                b.transform.GetChild(2).gameObject.SetActive(false);
                b.gameObject.SetActive(false);
            }
        }
    }

    private void AdjustParentSize()
    {
        if(SceneManager.GetActiveScene().name.Contains("Microorganism"))
        {
            return;
        }
        StartCoroutine(AdjustSize());
    }

    IEnumerator AdjustSize()
    {
        yield return new WaitForEndOfFrame();
        GetComponent<VerticalLayoutGroup>().enabled = false;
        GetComponent<ContentSizeFitter>().enabled = false;
        yield return new WaitForEndOfFrame();
        GetComponent<VerticalLayoutGroup>().enabled = true;
        GetComponent<ContentSizeFitter>().enabled = true;
        yield return new WaitForEndOfFrame();
        RectTransform rt = GetComponent<RectTransform>();
        float height = rt.sizeDelta.y;
        float yPos = height / 2;
        yPos *= -1;
        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, yPos);
    }
}