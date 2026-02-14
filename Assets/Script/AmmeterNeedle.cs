// using UnityEngine;

// public class AmmeterNeedle : MonoBehaviour
// {
//     private float minCurrent = 0f; // Minimum current value
//     private float maxCurrent = 7.5f; // Maximum current value
//     private float minAngle = -18f; // Minimum rotation angle (degrees)
//     private float maxAngle = 54f; // Maximum rotation angle (degrees)
//     public GameObject Needle;
//     void Update()
//     {
//         // Get the current value from the WireBallAnimation script
//         string currentString = FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text;

//         // Parse the current value as a float
//         if (float.TryParse(currentString, out float currentValue))
//         {
//             // Clamp the current value within the range
//             currentValue = Mathf.Clamp(currentValue, minCurrent, maxCurrent);

//             // Map the current value to the rotation angle
//             float angle = Mathf.Lerp(minAngle, maxAngle, currentValue / maxCurrent);

//             // Apply the rotation to the needle
//             Needle.gameObject.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
//         }
//         else
//         {
//             Debug.LogWarning("Invalid current value: " + currentString);
//         }
//     }
// }
using UnityEngine;

public class AmmeterNeedle : MonoBehaviour
{
    private float minCurrent = 0f; // Minimum current value
    private float maxCurrent = 7.5f; // Maximum current value
    private Vector3 minRotation = new Vector3(35.468f, -57.23f, 20.481f); // Rotation at current = 0
    private Vector3 maxRotation = new Vector3(2.179f, -2.574f, 40.225f);    // Rotation at current = 7.5
    public GameObject Needle;

    void Update()
    {
        // Get the current value from the WireBallAnimation script
        string currentString = FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text;

        // Parse the current value as a float
        if (float.TryParse(currentString, out float currentValue))
        {
            // Clamp the current value within the range
            currentValue = Mathf.Clamp(currentValue, minCurrent, maxCurrent);

            // Map the current value to the rotation angles
            float t = currentValue / maxCurrent; // Normalize the current value to a range of 0 to 1
            Vector3 targetRotation = new Vector3(
                Mathf.Lerp(minRotation.x, maxRotation.x, t),
                Mathf.Lerp(minRotation.y, maxRotation.y, t),
                Mathf.Lerp(minRotation.z, maxRotation.z, t)
            );

            // Apply the rotation to the needle
            Needle.transform.localRotation = Quaternion.Euler(targetRotation);
        }
        else
        {
            Debug.LogWarning("Invalid current value: " + currentString);
        }
    }
}