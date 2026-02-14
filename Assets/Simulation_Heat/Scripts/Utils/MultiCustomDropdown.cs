using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class MultiCustomDropdown : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI labelText; // Displays the currently selected option
    [SerializeField] private GameObject dropdownPanel;  // Panel containing the dropdown options
    [SerializeField] private GameObject optionButtonPrefab; // Prefab for each option (Button with TextMeshProUGUI child)
    [SerializeField] private Transform optionsContainer;   // Parent transform where option buttons are instantiated
    [SerializeField] private List<string> options = new List<string>(); // List of option values

    private int currentIndex = -1; // -1 means nothing selected, 0 or higher for options
    private string currentValue = "";
    private List<Button> optionButtons = new List<Button>(); // Dynamic list of instantiated buttons

    private bool isOpen = false;

    void Start()
    {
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

        // Populate dropdown with options
        PopulateOptions();
    }

    // Set or update the options dynamically
    public void SetOptions(List<string> newOptions)
    {
        options.Clear();
        options.AddRange(newOptions);
        ClearOptions(); // Remove old buttons
        PopulateOptions(); // Create new buttons
        SetSelection(-1); // Reset selection
    }

    // Populate the dropdown with buttons based on the options list
    private void PopulateOptions()
    {
        if (optionButtonPrefab == null || optionsContainer == null)
        {
            Debug.LogError("Option prefab or container not assigned!");
            return;
        }

        // Create a button for each option
        for (int i = 0; i < options.Count; i++)
        {
            int index = i; // Capture index for closure in lambda
            GameObject buttonObj = Instantiate(optionButtonPrefab, optionsContainer);
            Button button = buttonObj.GetComponent<Button>();
            TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

            if (button != null && buttonText != null)
            {
                buttonText.text = options[i];
                button.onClick.AddListener(() => SelectOption(index));
                optionButtons.Add(button);
            }
            else
            {
                Debug.LogError("Option prefab must have a Button and TextMeshProUGUI component!");
                Destroy(buttonObj);
            }
        }
    }

    // Clear all instantiated option buttons
    private void ClearOptions()
    {
        foreach (Button button in optionButtons)
        {
            if (button != null)
            {
                Destroy(button.gameObject);
            }
        }
        optionButtons.Clear();
    }
    public bool CanUse = true;
    // Toggle dropdown visibility
    public void ToggleDropdown()
    {
        if (dropdownPanel != null && CanUse)
        {
            isOpen = !isOpen;
            dropdownPanel.SetActive(isOpen);
        }
    }
    public UnityEvent OnValueChanged;
    // Set selection by index
    public void SetSelection(int index)
    {
        if (index >= -1 && index < options.Count)
        {
            currentIndex = index;
            currentValue = (index >= 0) ? options[index] : "";

            // Update label text
            if (labelText != null)
            {
                labelText.text = (index >= 0) ? options[index] : "Select";
            }
            if(FindObjectOfType<Activity_TTO>())
            {
                FindObjectOfType<Activity_TTO>().OnSelectElement(currentIndex);
            }
            else
            {
                OnValueChanged?.Invoke();
            }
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

    // Optional: Clean up when destroyed
    void OnDestroy()
    {
        ClearOptions();
    }
}