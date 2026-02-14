using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizResultsHandler : MonoBehaviour
{
    public Image AccuracyCircularFilledImage;
    public List<Image> Stars; // 5 stars
    public Color HighlightStarColor;
    public Color DimStarColor;
    public TMP_Text CorrectAnswerText;
    public TMP_Text IncorrectAnswerText;
    public TMP_Text AccuracyPercentText;

    public void InitUI(int totalQuestion, int correctlyAnswered)
    {
        // Calculate accuracy percentage
        float accuracy = (float)correctlyAnswered / totalQuestion;
        float accuracyPercentage = accuracy * 100f;

        // Update circular accuracy meter (assuming fill amount from 0 to 1)
        if (AccuracyCircularFilledImage != null)
        {
            AccuracyCircularFilledImage.fillAmount = accuracy;
        }

        // Update star rating (assuming 5 stars max)
        //if (Stars != null && Stars.Count == 5)
        //{
        //    // Calculate number of stars to highlight (0-5)
        //    int starsToHighlight = Mathf.RoundToInt(accuracy * 5f);

        //    for (int i = 0; i < Stars.Count; i++)
        //    {
        //        if (Stars[i] != null)
        //        {
        //            // Set color based on whether this star should be highlighted
        //            Stars[i].color = (i < starsToHighlight) ? HighlightStarColor : DimStarColor;
        //        }
        //    }
        //}
        if (Stars != null && Stars.Count == 5)
        {
            //float accuracy1 = (float)correctlyAnswered / totalQuestion;
            float starsValue = accuracy * Stars.Count; // Range: 0 to 5

            for (int i = 0; i < Stars.Count; i++)
            {
                if (Stars[i] != null)
                {
                    float fillAmount = Mathf.Clamp01(starsValue - i);
                    Stars[i].fillAmount = fillAmount;

                    // Optional: Color highlight for filled vs empty
                    //Stars[i].color = fillAmount > 0 ? HighlightStarColor : DimStarColor;
                    if (fillAmount > 0f)
                        Stars[i].color = HighlightStarColor;
                    else
                        Stars[i].color = DimStarColor;
                }
            }
        }

        // Update text displays
        if (CorrectAnswerText != null)
        {
            CorrectAnswerText.text = $"0{correctlyAnswered}";
        }

        if (IncorrectAnswerText != null)
        {
            IncorrectAnswerText.text = $"0{totalQuestion - correctlyAnswered}";
        }

        if (AccuracyPercentText != null)
        {
            AccuracyPercentText.text = $"{accuracyPercentage:F0}%"; // One decimal place
        }
    }
}