


// using System.Collections;
 using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static QuizManager_AMD;

public class Activity_Electroplating : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public GameObject messagePanel;
    public TMP_Text messageText;
    public Button okButton;

    public GameObject QuizPanel;
    public List<Question> Question1OnActivity1Finish;

    public GameObject arrowPointer;
    #endregion

    #region Interaction Elements
    //public GameObject battery;
    public Animator activityAnimator;

    // Molecule Icons (3D)
    public GameObject[] cuMolecules;
    public GameObject[] so4Molecules;
    public Vector3[] cuStartPositions;
    public Vector3[] so4StartPositions;

    // Spoon Coating
    public Renderer spoonRenderer;
    public Material initialSpoonMaterial;
    public Material coatedSpoonMaterial;
    public float coatingStartTime = 5f;
    public float coatingDuration = 6f;

    // Camera Focus
    public YatOrbitAngleConfig labelConfig;
    public Transform targetObject;
    #endregion

    #region State Management
    private enum ActivityStep
    {
        ClickBattery,
        PlayingAnimation,
        PausedForQuiz,
        ShowQuiz,
        ShowObservation2,
        Finished
    }

    private ActivityStep currentStep = ActivityStep.ClickBattery;
    public bool isActivityTabActive = false;
    #endregion

    private Coroutine moleculeCoroutine;
    private Coroutine coatingCoroutine;

    // Animation pause control
    [Header("Animation Pause Settings")]
    public float pauseAtTime = 10f;
    public float SecondpauseAtTime = 15f;
    private float animationStartTime;
    private bool animationPaused = false;

    // Adjustable molecule speed
    [Header("Molecule Floating Speed")]
    public float moleculeMoveDurationMin = 0.4f;
    public float moleculeMoveDurationMax = 1.0f;
    public float moleculeRadius = 0.5f;

    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;

        ShowInstruction(1);
        PlayVO(18);

        if (arrowPointer) arrowPointer.SetActive(true);
    }

    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
        instructionPanel.SetActive(false);
    }

    private void ResetAllStates()
    {
        currentStep = ActivityStep.ClickBattery;
        animationPaused = false;

        StopAllCoroutines();
        CancelInvoke();

        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        QuizPanel.SetActive(false);
        okButton.gameObject.SetActive(false);

        if (arrowPointer) arrowPointer.SetActive(false);

        if (activityAnimator)
        {

            activityAnimator.Rebind();
            activityAnimator.Play("Idle");
            activityAnimator.speed = 1f;
            animationPaused = false;
        }

        moleculeCoroutine = null;
        coatingCoroutine = null;

        ResetMolecules();
        

        if (spoonRenderer && initialSpoonMaterial)
        {
            spoonRenderer.material = initialSpoonMaterial;
        }

        ResetCameraFocus();

        ShowInstruction(1);
        PlayVO(18);
    }

    public void MoveCameraToFocus()
    {
        Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetObject);
    }

    public void ResetCameraFocus()
    {
        Ykt_CameraMovement.Instance.ResetToDefault();
    }
    #endregion

    #region Interaction Handlers
    public void OnBatteryClicked()
    {
        if (currentStep != ActivityStep.ClickBattery) return;

        if (arrowPointer) arrowPointer.SetActive(false);
        instructionPanel.SetActive(false);
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();

        if (activityAnimator) activityAnimator.Play("ActivityAnim");

        animationStartTime = Time.time;
        currentStep = ActivityStep.PlayingAnimation;

        moleculeCoroutine = StartCoroutine(ReleaseMoleculesAfterDelay(2f));
        coatingCoroutine = StartCoroutine(StartSpoonCoatingAfterDelay(coatingStartTime));

      //  MoveCameraToFocus();

        StartCoroutine(CheckForAnimationPause());
        StartCoroutine(MoveCameraToFocusCoroutine());
    }
    #endregion

    #region Animation Pause & Resume
    private IEnumerator CheckForAnimationPause()
    {
        while (true)
        {
            if (currentStep == ActivityStep.PlayingAnimation)
            {
                float elapsed = Time.time - animationStartTime;

                if (elapsed >= pauseAtTime && !animationPaused)
                {
                    if (activityAnimator) activityAnimator.speed = 0f;
                    animationPaused = true;

                    ShowMessage(1);
                    PlayVO(19);
                    currentStep = ActivityStep.PausedForQuiz;
                    yield break;
                }
            }
            yield return null;
        }
    }

    private void ResumeAnimation()
    {
        if (activityAnimator && animationPaused)
        {
            activityAnimator.speed = 1f;
            animationPaused = false;
            animationStartTime = Time.time - pauseAtTime;
        }
    }
    #endregion

    #region Spoon Coating
    private IEnumerator StartSpoonCoatingAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (spoonRenderer && initialSpoonMaterial && coatedSpoonMaterial)
        {
            yield return LerpSpoonMaterial(coatingDuration);
        }
    }

    private IEnumerator LerpSpoonMaterial(float duration)
    {
        float elapsed = 0f;
        Material currentMat = new Material(initialSpoonMaterial);
        spoonRenderer.material = currentMat;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            currentMat.color = Color.Lerp(initialSpoonMaterial.color, coatedSpoonMaterial.color, t);

            if (currentMat.HasProperty("_Metallic"))
            {
                currentMat.SetFloat("_Metallic", Mathf.Lerp(initialSpoonMaterial.GetFloat("_Metallic"), coatedSpoonMaterial.GetFloat("_Metallic"), t));
            }

            if (currentMat.HasProperty("_Smoothness") || currentMat.HasProperty("_Glossiness"))
            {
                string prop = currentMat.HasProperty("_Smoothness") ? "_Smoothness" : "_Glossiness";
                currentMat.SetFloat(prop, Mathf.Lerp(initialSpoonMaterial.GetFloat(prop), coatedSpoonMaterial.GetFloat(prop), t));
            }

            yield return null;
        }

        spoonRenderer.material = coatedSpoonMaterial;
    }
    #endregion


    IEnumerator MoveCameraToFocusCoroutine()
    {
        yield return new WaitForSeconds(3f);
        MoveCameraToFocus();
    }

    #region Molecule Animation
    public IEnumerator ReleaseMoleculesAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        float interval = 0.05f;
        int total = cuMolecules.Length + so4Molecules.Length;
        int index = 0;

        while (index < total)
        {
            if (index < cuMolecules.Length && cuMolecules[index] != null)
            {
                cuMolecules[index].SetActive(true);
                StartCoroutine(FastContinuousFloatMolecule3D(cuMolecules[index]));
            }
            else if (index - cuMolecules.Length < so4Molecules.Length && so4Molecules[index - cuMolecules.Length] != null)
            {
                int so4Index = index - cuMolecules.Length;
                so4Molecules[so4Index].SetActive(true);
                StartCoroutine(FastContinuousFloatMolecule3D(so4Molecules[so4Index]));
            }

            index++;
            yield return new WaitForSeconds(interval);
        }
    }

    private IEnumerator FastContinuousFloatMolecule3D(GameObject molecule)
    {
        Transform trans = molecule.transform;
        if (trans == null) yield break;

        Vector3 startPos = trans.localPosition;

        while (true)
        {
            Vector3 targetOffset = UnityEngine.Random.insideUnitSphere * moleculeRadius;
            Vector3 targetPos = startPos + targetOffset;

            float moveDuration = UnityEngine.Random.Range(moleculeMoveDurationMin, moleculeMoveDurationMax);
            float elapsed = 0f;

            while (elapsed < moveDuration)
            {
                trans.localPosition = Vector3.Lerp(trans.localPosition, targetPos, elapsed / moveDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
    }

    public void ResetMolecules()
    {
        for (int i = 0; i < cuMolecules.Length; i++)
        {
            if (cuMolecules[i] != null)
            {
                cuMolecules[i].SetActive(false);
                if (i < cuStartPositions.Length)
                {
                    cuMolecules[i].transform.localPosition = cuStartPositions[i];
                }
            }
        }

        for (int i = 0; i < so4Molecules.Length; i++)
        {
            if (so4Molecules[i] != null)
            {
                so4Molecules[i].SetActive(false);
                if (i < so4StartPositions.Length)
                {
                    so4Molecules[i].transform.localPosition = so4StartPositions[i];
                }
            }
        }
    }
    #endregion

    #region Flow Control
    private void ShowObservation1()
    {
        ShowMessage(1);
        PlayVO(19);
       // currentStep = ActivityStep.ShowObservation1;
    }

    private void OnQuizComplete()
    {
        QuizPanel.SetActive(false);

        ResumeAnimation();

        
    }

    public void ShowObservation2AfterSpoon(){
        
        if (activityAnimator) activityAnimator.speed = 0f;
            animationPaused = true;
        ShowMessage(2);
        PlayVO(20);
        currentStep = ActivityStep.ShowObservation2;

    }

    public void ResumeAfterSecondPause()
    {
        if (activityAnimator && animationPaused)
        {
            activityAnimator.speed = 1f;
            animationPaused = false;
            animationStartTime = Time.time - SecondpauseAtTime;
        }
    }
    #endregion

    #region Visual Updates
    public void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        QuizPanel.SetActive(false);

        string text = num switch
        {
            1 => "Click on the battery to switch on the power.",
            2 => "The experiment is complete. Click on the bottom left corner of your screen for more.",
            _ => ""
        };
        instructionText.text = text;
    }

    public void OnOkClicked()
    {
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        if (currentStep == ActivityStep.PausedForQuiz)
        {
            messagePanel.SetActive(false);
            DisplayQuestion(Question1OnActivity1Finish, OnQuizComplete);
            currentStep = ActivityStep.ShowQuiz;
            ResetCameraFocus();
        }
        else if (currentStep == ActivityStep.ShowObservation2)
        {
            messagePanel.SetActive(false);
            instructionPanel.SetActive(true);
            ShowInstruction(2);
            PlayVO(21);
            ResumeAfterSecondPause();
            currentStep = ActivityStep.Finished;
        }
    }

    public void ShowMessage(int num)
    {
        instructionPanel.SetActive(false);
        messagePanel.SetActive(true);
        okButton.gameObject.SetActive(true);

        string text = num switch
        {
            1 => "When an electric current is passed through the copper sulphate solution, copper sulphate dissociates into copper and sulphate. The free copper gets drawn to the electrode connected to the negative terminal of the battery and gets deposited on it.",
            2 => "From the other electrode, a copper plate, an equal amount of copper gets dissolved in the solution. Thus, the loss of copper from the solution is restored and the process continues. This means that copper gets transferred from one electrode to the other.",
            _ => ""
        };
        messageText.text = text;
    }
    #endregion

    #region Quiz System
    private void DisplayQuestion(List<Question> questionList, Action onFinish)
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager_AMD>().Initialize(questionList, onFinish);
    }
    #endregion

    #region Audio
    private void PlayVO(int num)
    {
        Debug.Log($"Playing VO{num}");
        AudioManager_AMD.instance.Play(num);
    }
    #endregion
}