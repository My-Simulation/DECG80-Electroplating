using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Activity_TypesOfCharges : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public GameObject messagePanel;
    public TMP_Text messageText;
    public Button okButton;
    public Button playButton;
    public Button resetButton;

    // Custom Dropdown Buttons
    public Button objectDropdownButton;
    public GameObject objectDropdownPanel;
    public Button[] objectOptionButtons;
    public Transform objectDropdownArrow; // Arrow inside object dropdown button

    public Button materialDropdownButton;
    public GameObject materialDropdownPanel;
    public Button[] materialOptionButtons;
    public Transform materialDropdownArrow; // Arrow inside material dropdown button
    #endregion

    #region Interaction Elements - Individual Models
    public GameObject plasticRefillModel;
    public GameObject eraserModel;
    public GameObject balloonModel;
    public GameObject steelSpoonModel;

    public GameObject polytheneSheetModel;
    public GameObject woollenClothModel;

    public GameObject paperBits;
    public GameObject paperBits1;
    public Animator rubbingAnimator;


    #endregion

    #region State Management
    private enum ActivityStep
    {
        SelectObject,
        SelectMaterial,
        ReadyToPlay,
        Playing,
        ShowMessage,
        Finished
    }

    private ActivityStep currentStep = ActivityStep.SelectObject;
    public bool isActivityTabActive = false;

    private string selectedObject = "";
    private string selectedMaterial = "";
    #endregion

    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;
        ShowInstruction(1);
        PlayVO(17);

        objectDropdownButton.gameObject.SetActive(true);
        objectDropdownButton.interactable = true;
        materialDropdownButton.gameObject.SetActive(false);
        playButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(false);

        // Arrow at normal scale
        SetArrowScale(objectDropdownArrow, 1f);
        SetArrowScale(materialDropdownArrow, 1f);
    }


    void Start()
    {
      //  StartActivity() ;
    }
    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
        instructionPanel.SetActive(false);
        messagePanel.SetActive(false);
        objectDropdownButton.gameObject.SetActive(false);
    }

    private void ResetAllStates()
    {
        currentStep = ActivityStep.SelectObject;
        CancelInvoke();

        selectedObject = "";
        selectedMaterial = "";

        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        okButton.gameObject.SetActive(false);

        objectDropdownButton.GetComponentInChildren<TMP_Text>().text = "Object";
        materialDropdownButton.GetComponentInChildren<TMP_Text>().text = "Material";

        objectDropdownPanel.SetActive(false);
        materialDropdownPanel.SetActive(false);

        objectDropdownButton.gameObject.SetActive(true);
        objectDropdownButton.interactable = true;
        materialDropdownButton.gameObject.SetActive(false);
        materialDropdownButton.interactable = false;

        playButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(false);

        SetObjectModelActive(null);
        SetMaterialModelActive(null);

        if (paperBits) paperBits.SetActive(false);
        if (paperBits1) paperBits1.SetActive(false);

        if (rubbingAnimator) rubbingAnimator.Rebind();
        if (rubbingAnimator) rubbingAnimator.Play("Idle");

        // Reset arrows to normal scale
        SetArrowScale(objectDropdownArrow, 1f);
        SetArrowScale(materialDropdownArrow, 1f);

        ShowInstruction(1);
        PlayVO(17);
    }
    #endregion

    #region Custom Dropdown Handlers
    public void OnObjectDropdownButtonClicked()
    {
        if (!objectDropdownButton.interactable) return;

        bool isOpen = objectDropdownPanel.activeSelf;
        objectDropdownPanel.SetActive(!isOpen);
        materialDropdownPanel.SetActive(false);

        // Flip arrow when opening, normal when closing
        SetArrowScale(objectDropdownArrow, isOpen ? 1f : -1f);
    }

    public void OnMaterialDropdownButtonClicked()
    {
        if (!materialDropdownButton.interactable) return;

        bool isOpen = materialDropdownPanel.activeSelf;
        materialDropdownPanel.SetActive(!isOpen);
        objectDropdownPanel.SetActive(false);

        SetArrowScale(materialDropdownArrow, isOpen ? 1f : -1f);
    }

    private void SetArrowScale(Transform arrow, float yScale)
    {
        if (arrow != null)
        {
            Vector3 scale = arrow.localScale;
            scale.y = yScale;
            arrow.localScale = scale;
        }
    }

    public void OnObjectOptionSelected(int index)
    {
        string[] objects = { "Plastic refill", "Eraser", "Balloon", "Steel spoon" };
        selectedObject = objects[index];

        objectDropdownButton.GetComponentInChildren<TMP_Text>().text = selectedObject;
        objectDropdownPanel.SetActive(false);

        // Return arrow to normal
        SetArrowScale(objectDropdownArrow, 1f);

        GameObject modelToShow = index switch
        {
            0 => plasticRefillModel,
            1 => eraserModel,
            2 => balloonModel,
            3 => steelSpoonModel,
            _ => null
        };
        SetObjectModelActive(modelToShow);

        if (selectedObject == "Steel spoon")
        {
            if (paperBits) paperBits.SetActive(false);
            if (paperBits1) paperBits1.SetActive(true);
        }
        else
        {
            if (paperBits) paperBits.SetActive(true);
            if (paperBits1) paperBits1.SetActive(false);
        }

        objectDropdownButton.interactable = false;
        materialDropdownButton.gameObject.SetActive(true);
        materialDropdownButton.interactable = true;

        ShowInstruction(2);
        PlayVO(18);
        currentStep = ActivityStep.SelectMaterial;
    }

    public void OnMaterialOptionSelected(int index)
    {
        string[] materials = { "Polythene sheet", "Woollen cloth" };
        selectedMaterial = materials[index];

        materialDropdownButton.GetComponentInChildren<TMP_Text>().text = selectedMaterial;
        materialDropdownPanel.SetActive(false);

        // Return arrow to normal
        SetArrowScale(materialDropdownArrow, 1f);

        GameObject modelToShow = index switch
        {
            0 => polytheneSheetModel,
            1 => woollenClothModel,
            _ => null
        };
        SetMaterialModelActive(modelToShow);

        objectDropdownButton.interactable = false;
        materialDropdownButton.interactable = false;
        playButton.gameObject.SetActive(true);

        ShowInstruction(3);
        PlayVO(19);
        currentStep = ActivityStep.ReadyToPlay;
    }

    private void SetObjectModelActive(GameObject model)
    {
        plasticRefillModel.SetActive(model == plasticRefillModel);
        eraserModel.SetActive(model == eraserModel);
        balloonModel.SetActive(model == balloonModel);
        steelSpoonModel.SetActive(model == steelSpoonModel);
    }

    private void SetMaterialModelActive(GameObject model)
    {
        polytheneSheetModel.SetActive(model == polytheneSheetModel);
        woollenClothModel.SetActive(model == woollenClothModel);
    }
    #endregion

    #region Button Handlers
    public void OnPlayButtonClicked()
    {
        if (currentStep != ActivityStep.ReadyToPlay) return;

        objectDropdownButton.interactable = false;
        materialDropdownButton.interactable = false;
        instructionPanel.SetActive(false);
        playButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(true);

        if (rubbingAnimator) rubbingAnimator.Play("Rub");

        currentStep = ActivityStep.Playing;
        Invoke("ShowAttractionResult", 3f);
    }

    public void OnOkButtonClicked()
    {
        messagePanel.SetActive(false);
        instructionPanel.SetActive(true);
        ShowInstruction(4);
        PlayVO(22);

    }

    public void OnResetButtonClicked()
    {
        ResetAllStates();
    }
    #endregion

    #region Attraction Logic
    private void ShowAttractionResult()
    {
        bool attracts = IsChargingCombination();

        currentStep = ActivityStep.ShowMessage;

        if (attracts)
        {
            ShowMessage(1);
            PlayVO(20);
        }
        else
        {
            ShowMessage(2);
            PlayVO(21);
        }
    }

    private bool IsChargingCombination()
    {
        return selectedObject != "Steel spoon";
    }
    #endregion

    #region Visual Updates
    private void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);

        string text = num switch
        {
            1 => "Select the type of object from the drop down menu.",
            2 => "Select the type of material from the drop down menu.",
            3 => "Click on the play button to rub the object with the material.",
            4 => "Click on the reset button",
            _ => ""
        };
        instructionText.text = text;
    }

    private void ShowMessage(int num)
    {
        instructionPanel.SetActive(false);
        messagePanel.SetActive(true);
        okButton.gameObject.SetActive(true);

        string text = num switch
        {
            1 => "When the object is rubbed with the material and brought near the pieces of paper, they get attracted to it, this means that the object gets charged while rubbing.",
            2 => "When the object is rubbed with the material and brought near the pieces of paper, they do not get attracted to it, this means that the object does not get charged while rubbing.",
            _ => ""
        };
        messageText.text = text;
    }
    #endregion

    #region Audio
    private void PlayVO(int num)
    {

        AudioManager_AMD.instance.Play(num);
        Debug.Log($"Playing VO{num}");
    }
    #endregion
}