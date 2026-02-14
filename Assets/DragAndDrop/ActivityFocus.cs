//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ActivityFocus : MonoBehaviour
//{
//    //public Transform targetTransform;
//    [SerializeField] private Transform[] targetTransforms;
//    public bool IsFocused;
//    private int currentTargetIndex = 0;
//    public CameraFocusManager cameraController;
//    public GameObject[] focusButtons;

//    private void OnEnable()

//    {
//        ResetActivityFocus();
//        FocusOnTargetByIndex(0);
//        SetActiveButton(0);
//    }
//    private void Awake()
//    {
//        if (cameraController != null)
//        {
//           // cameraController = FindAnyObjectByType<CameraFocusManager>();
//        }
//        else
//        {
//            Debug.Log("cameraController is null ");
//        }
//        Debug.Log(transform.gameObject.name);
//        SetActiveButton(0);

//        //ResetActivityFocus();
//        //FocusOnTargetByIndex(0);
//    }
//    private void Start()
//    {
//        if (targetTransforms == null || targetTransforms.Length == 0)
//        {
//            Debug.LogWarning("TargetTransforms array is empty. Please assign targets in the Inspector.");
//            FocusOnTargetByIndex(0);
//        }

//    }
//    public void goToFirst()
//    {
//        FocusOnTargetByIndex(0);
//        SetActiveButton(0);
//    }


//    public void FocusOnTargetByIndex(int index)
//    {
//        if (targetTransforms == null || targetTransforms.Length == 0)
//        {
//            Debug.LogWarning("TargetTransforms array is empty!");
//            return;
//        }

//        if (index >= 0 && index < targetTransforms.Length)
//        {
//            Transform target = targetTransforms[index];
//            if (target != null)
//            {
//                cameraController.FocusOnChild(target);
//                IsFocused = true; // Set IsFocused to true when focusing
//                currentTargetIndex = index;
//            }
//            else
//            {
//                Debug.LogWarning($"Target at index {index} is null!");

//            }
//        }
//        else
//        {
//            Debug.LogError($"Index {index} is out of bounds for targetTransforms array (size: {targetTransforms.Length})!");
//        }
//    }
//    public int GetCurrentTargetIndex()
//    {
//        return currentTargetIndex;
//        Debug.Log($"{gameObject.name}: GetCurrentTargetIndex returning {currentTargetIndex}");
//    }
//    // Function to increment index when image is dragged to the correct place
//    public void OnImageDroppedCorrectly()
//    {
//        if (targetTransforms == null || targetTransforms.Length == 0) return;

//        // Increment the index and loop back to 0 if at the end
//        if (currentTargetIndex < focusButtons.Length)
//        {
//            focusButtons[currentTargetIndex].SetActive(true); // Ensure the current one stays active
//        }
//        currentTargetIndex = (currentTargetIndex + 1);
//        if (currentTargetIndex < focusButtons.Length)
//        {
//            focusButtons[currentTargetIndex].SetActive(true); // Activate the next button
//        }
//        if (currentTargetIndex < 4)
//        {

//            Debug.Log(currentTargetIndex);  
//            FindObjectOfType<Menu_Heating>().isDragButtonOn = false;
//          //  Debug.Log(FindObjectOfType<MenuController>().isDragButtonOn);

//            // Focus on the new current target
//            callNext = StartCoroutine(CallFocusCameraNext());
//        }
//        else
//        {
//            cameraController.ResetCamera();
//            Debug.Log(currentTargetIndex);


//        }
//    }
//    public Coroutine callNext;
//    public IEnumerator CallFocusCameraNext()
//    {
//        yield return new WaitForSeconds(0.5f);
//        FocusOnTargetByIndex(currentTargetIndex);
//    }
//    public void ResetActivityFocus()
//    {
//        if (callNext != null)
//        {
//            StopCoroutine(callNext);
//        }
//        currentTargetIndex = 0;
//        SetActiveButton(0);
//    }
//    private void SetActiveButton(int index)
//    {
//        for (int i = 0; i < focusButtons.Length; i++)
//        {
//            focusButtons[i].SetActive(i == index); // Only activate the button at the current index
//        }
//    }

//}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivityFocus : MonoBehaviour
{
    [SerializeField] private Transform[] targetTransforms;
    public bool IsFocused;
    public int currentTargetIndex = 0;
    public CameraFocusManager cameraController;
    public GameObject[] focusButtons;

    private void OnEnable()
    {
        Debug.Log($"{gameObject.name}: Enabling ActivityFocus, resetting to target 0");
        ResetActivityFocus();
        FocusOnTargetByIndex(0);
        SetActiveButton(0);
    }

    private void Awake()
    {
        cameraController = FindObjectOfType<CameraFocusManager>();
        if (cameraController == null)
        {
            Debug.LogError($"{gameObject.name}: CameraController not found!");
        }
        Debug.Log($"{gameObject.name}: Awake, setting initial button to index 0");
        SetActiveButton(0);
    }

    private void Start()
    {
        if (targetTransforms == null || targetTransforms.Length == 0)
        {
            Debug.LogWarning($"{gameObject.name}: TargetTransforms array is empty. Please assign targets in the Inspector.");
            return;
        }
        Debug.Log($"{gameObject.name}: Start, focusing on target 0");
        FocusOnTargetByIndex(0);
    }

    public void goToFirst()
    {
        Debug.Log($"{gameObject.name}: Going to first target (index 0)");
        FocusOnTargetByIndex(0);
        SetActiveButton(0);
    }

    public void FocusOnTargetByIndex(int index)
    {
        if (targetTransforms == null || targetTransforms.Length == 0)
        {
            Debug.LogWarning($"{gameObject.name}: TargetTransforms array is empty!");
            return;
        }

        if (index >= 0 && index < targetTransforms.Length)
        {
            Transform target = targetTransforms[index];
            if (target != null)
            {
                cameraController.FocusOnChild(target);
                IsFocused = true;
                currentTargetIndex = index;
                Debug.Log($"{gameObject.name}: Focused on target index {currentTargetIndex} ({target.name})");
            }
            else
            {
                Debug.LogWarning($"{gameObject.name}: Target at index {index} is null!");
            }
        }
        else
        {
            Debug.LogError($"{gameObject.name}: Index {index} is out of bounds for targetTransforms array (size: {targetTransforms.Length})!");
        }
    }

    public int GetCurrentTargetIndex()
    {
        Debug.Log($"{gameObject.name}: GetCurrentTargetIndex returning {currentTargetIndex}");
        return currentTargetIndex;
    }

    public void OnImageDroppedCorrectly()
    {
        if (targetTransforms == null || targetTransforms.Length == 0) return;

        Debug.Log($"{gameObject.name}: Image dropped correctly, current index: {currentTargetIndex}");
        if (currentTargetIndex < focusButtons.Length)
        {
            focusButtons[currentTargetIndex].SetActive(true);
            sphere[currentTargetIndex].SetActive(true);
        }
        currentTargetIndex = (currentTargetIndex + 1);
        if (currentTargetIndex < focusButtons.Length)
        {
            focusButtons[currentTargetIndex].SetActive(true);
            sphere[currentTargetIndex].SetActive(true);
        }
        if (currentTargetIndex < 7)
        {
            Debug.Log($"{gameObject.name}: Advancing to target index: {currentTargetIndex}");
            FindObjectOfType<Menu_AMD>().isDragButtonOn = false;
            callNext = StartCoroutine(CallFocusCameraNext());
        }
        else
        {
            cameraController.ResetCamera();
            Debug.Log($"{gameObject.name}: All targets completed, resetting camera.");
        }
    }

    public Coroutine callNext;
    public IEnumerator CallFocusCameraNext()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log($"{gameObject.name}: Calling FocusOnTargetByIndex for index {currentTargetIndex}");
        FocusOnTargetByIndex(currentTargetIndex);
    }

    public void ResetActivityFocus()
    {
        if (callNext != null)
        {
            StopCoroutine(callNext);
        }
        currentTargetIndex = 0;
        Debug.Log($"{gameObject.name}: Resetting to target index 0");
        SetActiveButton(0);
        FocusOnTargetByIndex(0);
    }
    public GameObject[] sphere;
    private void SetActiveButton(int index)
    {
        for (int i = 0; i < focusButtons.Length; i++)
        {
            focusButtons[i].SetActive(i == index);
            sphere[i].SetActive(i == index);
           
        }
        
        Debug.Log($"{gameObject.name}: Set active button to index {index}");
    }
}