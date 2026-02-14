using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class CustomDropdown : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI labelText; // Displays the currently selected option
    [SerializeField] private GameObject dropdownPanel; // Panel containing the dropdown options

    // References to the two fixed options
    [SerializeField] private Button option1Button;
    [SerializeField] private TextMeshProUGUI option1Text;
    [SerializeField] private Button option2Button;
    [SerializeField] private TextMeshProUGUI option2Text;

    [SerializeField] string option1Value = "";
    [SerializeField] string option2Value = "";
    private int currentIndex = -1; // -1 means nothing selected, 0 for option1, 1 for option2
    private string currentValue = "";

    // Event that triggers when selection changes
    [System.Serializable]
    public class DropdownEvent : UnityEvent<int, string> { }
    public DropdownEvent onValueChanged;

    private bool isOpen = false;

    void Start()
    {
        SetOptions(option1Value, option2Value);
        //currentIndex = 0;
        // Initialize with empty label if no selection
        if (labelText != null && currentIndex == -1)
        {
            labelText.text = "Select";
        }

        // Hide dropdown panel at start
        if (dropdownPanel != null)
        {
            dropdownPanel.SetActive(false);
        }

        // Setup button listeners
        if (option1Button != null)
        {
            option1Button.onClick.AddListener(() => SelectOption(0));
        }
        if (option2Button != null)
        {
            option2Button.onClick.AddListener(() => SelectOption(1));
        }
    }

    // Set the two options' text
    public void SetOptions(string option1, string option2)
    {
        option1Value = option1;
        option2Value = option2;

        if (option1Text != null)
        {
            option1Text.text = option1;
        }
        if (option2Text != null)
        {
            option2Text.text = option2;
        }

        // Reset selection if current index is invalid
        if (currentIndex > 1)
        {
            SetSelection(-1);
        }
    }

    // Toggle dropdown visibility
    public void ToggleDropdown()
    {
        if (dropdownPanel != null)
        {
            isOpen = !isOpen;
            dropdownPanel.SetActive(isOpen);
        }
    }

    // Set selection by index (0 for option1, 1 for option2)
    public void SetSelection(int index)
    {
        if (index >= -1 && index <= 1)
        {
            currentIndex = index;
            currentValue = (index == 0) ? option1Value : (index == 1) ? option2Value : "";

            // Update label text
            if (labelText != null)
            {
                labelText.text = (index >= 0) ? (index == 0 ? option1Value : option2Value) : "Select";
            }

            onValueChanged?.Invoke(currentIndex, currentValue);

            // Close dropdown
            if (dropdownPanel != null)
            {
                isOpen = false;
                dropdownPanel.SetActive(false);
            }
        }
    }

    // Internal method called when an option is clicked
    private void SelectOption(int index)
    {
        SetSelection(index);
    }

    // Get current index
    public int GetCurrentIndex()
    {
        return currentIndex;
    }

    // Get current value
    public string GetCurrentValue()
    {
        return currentValue;
    }
}