using UnityEngine;
using System.Collections.Generic;
using System.Text;

public static class GujaratiToLysConverter
{
    // Static dictionary to store the mapping between Gujarati characters and their paired characters
    private static readonly Dictionary<char, string> gujaratiToPairMap = new Dictionary<char, string>
    {
        {'અ', "V-અ"}, {'આ', "VF-આ"}, {'ઇ', ">-ઇ"}, {'ઈ', ".-ઈ"}, {'ઉ', "p-ઉ"},
        {'ઊ', "È-ઊ"}, {'ઋ', "ઋ-ઋ"}, {'ઍ', "ઍ-ઍ"}, {'એ', "V[-એ"}, {'ઐ', "ઐ-ઐ"},
        {'ઑ', "ઑ-ઑ"}, {'ઓ', "VM-ઓ"}, {'ઔ', "ઔ-ઔ"}, {'ક', "S-ક"}, {'ખ', "B-ખ"},
        {'ગ', "U-ગ"}, {'ઘ', "3-ઘ"}, {'ઙ', "¢-ઙ"}, {'ચ', "R-ચ"}, {'છ', "K-છ"},
        {'જ', "H-જ"}, {'ઝ', "h-ઝ"}, {'ઞ', "ઞ-ઞ"}, {'ટ', "8-ટ"}, {'ઠ', "9-ઠ"},
        {'ડ', "0-ડ"}, {'ઢ', "--ઢ"}, {'ણ', "6-ણ"}, {'ત', "T-ત"}, {'થ', "Y-થ"},
        {'દ', "N-દ"}, {'ધ', "W-ધ"}, {'ન', "G-ન"}, {'પ', "5-પ"}, {'ફ', "O-ફ"},
        {'બ', "A-બ"}, {'ભ', "E-ભ"}, {'મ', "D-મ"}, {'ય', "I-ય"}, {'ર', "Z-ર"},
        {'લ', ",-લ"}, {'વ', "J-વ"}, {'શ', "X-શ"}, {'ષ', "ષ-ષ"}, {'સ', ";-સ"},
        {'હ', "C-હ"}, {'ળ', "/-ળ"}, {'ં', "\\-ં"},
        {'ઃ', "o-ઃ"}, {'ૅ', "ૅ-ૅ"}, {'ા', "F-ા"}, {'િ', "l-િ"}, {'ી', "L-ી"},
        {'ુ', "]-ુ"}, {'ૂ', "}-ૂ"}, {'ૃ', "'-ૃ"}, {'ે', "[-ે"}, {'ૈ', "{-ૈ"},
        {'ો', "M-ો"}, {'ૌ', "¡-ૌ"}, {'્', "_-્"}, {'૦', "!-૦"}, {'૧', "૨-૧"},
        {'૨', "#-૨"}, {'૩', "$-૩"}, {'૪', "૫-૪"}, {'૫', "&-૫"}, {'૬', "*-૬"},
        {'૭', "(-૭"}, {'૮', ")-૮"}, {'૯', "-૯"}
    };

    // Static method to compare and return the mapped string, adding spaces only where they exist in input
    public static string CompareGujaratiWord(string gujaratiWord)
    {
        if (string.IsNullOrEmpty(gujaratiWord))
        {
            return "Error: No input provided.";
        }

        StringBuilder result = new StringBuilder();

        foreach (char c in gujaratiWord)
        {
            if (c == ' ') // If the character is a space, add a space to the output
            {
                result.Append(" ");
            }
            else if (gujaratiToPairMap.ContainsKey(c)) // If the character is in the map
            {
                result.Append(gujaratiToPairMap[c]);
            }
            else // Handle unmapped characters
            {
                result.Append($"[Unknown-{c}]");
            }
        }

        return result.ToString();
    }
}

// Example MonoBehaviour to test the GujaratiToLysConverter in Unity
public class GujaratiTest : MonoBehaviour
{
    
}