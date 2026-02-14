
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AngleBetweenVI : MonoBehaviour
{
    [Header("Calculated Angle")]
    [Tooltip("Angle between V and I in degrees")]
    public float angle;
    public  Image VoltBar;
    public  Image CurrentBar;
    public RectTransform rotatingImage;
    public TMP_Text intersectionText;
    public Vector2 padding = new Vector2(10, 10);
    public Image circleImage;
    void Update()
    {
        
        string voltageString = FindObjectOfType<CellManager>().voltagetxt.text;
        string currentString = FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text;
        string resistanceString = FindObjectOfType<VoltmeterDrag>().valueTextVolatageInCalculation.text;

        if (float.TryParse(voltageString, out float voltage) && float.TryParse(currentString, out float current))
        {
        
         angle =  CalculateAngle(current, voltage);
        
        
        // Optional: Log the angle
    

        //To update the values
        float startX = -187.5f;
        float FractionX = 34.5f;
        float vol = float.Parse(currentString);
        float posy = startX + vol*FractionX;
        VoltBar.GetComponent<RectTransform>().anchoredPosition = new Vector2(posy , VoltBar.GetComponent<RectTransform>().anchoredPosition.y);
       
        float startY = -200f;
        float FractionY = 37.5f;
        float Curr = float.Parse(voltageString);
        float posX = startY + Curr*FractionY;
        CurrentBar.GetComponent<RectTransform>().anchoredPosition = new Vector2(CurrentBar.GetComponent<RectTransform>().anchoredPosition.x,posX);
        CurrentBar.fillAmount = (vol/10)-0.05f;
         VoltBar.fillAmount = (Curr/10);

         if (rotatingImage != null)
        {
            rotatingImage.localRotation = Quaternion.Euler(0, 0, angle); // Rotate around Z-axis
        }
          if (intersectionText != null)
            {
                RectTransform voltBarTransform = VoltBar.GetComponent<RectTransform>();
                RectTransform currentBarTransform = CurrentBar.GetComponent<RectTransform>();

                // Intersection point
                Vector2 intersectionPosition = new Vector2(voltBarTransform.anchoredPosition.x, currentBarTransform.anchoredPosition.y);

                // Apply padding to the text position
                Vector2 paddedPosition = intersectionPosition + padding;

                // Update text position
                intersectionText.GetComponent<RectTransform>().anchoredPosition = paddedPosition;

                // Update text value
                intersectionText.text = $"({current:F2}A,{voltage:F1}V)";
            }
              if (circleImage != null)
            {
                RectTransform voltBarTransform = VoltBar.GetComponent<RectTransform>();
                RectTransform currentBarTransform = CurrentBar.GetComponent<RectTransform>();

                // Intersection point
                Vector2 intersectionPosition = new Vector2(voltBarTransform.anchoredPosition.x, currentBarTransform.anchoredPosition.y);

                // Apply padding to the circle image position
                Vector2 paddedPosition = intersectionPosition ;

                // Set the position of the circle image
                circleImage.rectTransform.anchoredPosition = paddedPosition;
            }
        }
    }      

    /// <summary>
    /// Converts a string into a 2D vector.
    /// Assumes the value is scalar and uses (value, 0) as the vector.
    /// </summary>
    /// <param name="valueString">String to convert</param>
    /// <returns>Vector2 representation</returns>
    private Vector2 ConvertToVector(string valueString)
    {
        if (float.TryParse(valueString, out float value))
        {
            // Return a vector where X is the value and Y is 0 (or modify as needed)
            return new Vector2(value, 0);
        }
        else
        {
            Debug.LogWarning($"Invalid input for vector conversion: {valueString}");
            return Vector2.zero;
        }
    }

    /// <summary>
    /// Calculate the angle between two vectors in degrees.
    /// </summary>
    /// <param name="v">Voltage vector</param>
    /// <param name="i">Current vector</param>
    /// <returns>Angle in degrees</returns>
   float CalculateAngle(float x, float y)
    {
        // Use Mathf.Atan2 to calculate the angle in radians
        float angleInRadians = Mathf.Atan2(y, x);

        // Convert radians to degrees
        float angleInDegrees = angleInRadians * Mathf.Rad2Deg;

        // Ensure the angle is in the range [0, 360]
        if (angleInDegrees < 0)
        {
            angleInDegrees += 360;
        }

        return angleInDegrees;
    }
}
