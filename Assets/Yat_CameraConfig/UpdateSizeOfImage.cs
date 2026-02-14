using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;

public class UpdateSizeOfImage : MonoBehaviour
{
    // Start is called before the first frame update
    

    [SerializeField] private TMP_Text textMeshPro;
    [SerializeField] private RectTransform questionLabel;
    private string oldString="";
    public float increaseSize=10f;
    private string newString;
    void Start()
    {
        newString = textMeshPro.text;
    }
    private void Update()
    {
        newString = textMeshPro.text;
        if (oldString != newString)
        {
            UpdateHeight(textMeshPro, questionLabel);
            oldString = newString;
        }
    }

    public void UpdateHeight(TMP_Text tmpText, RectTransform rectTransform)
    {
        tmpText.ForceMeshUpdate(); // Ensure layout is updated
        float preferredHeight = tmpText.preferredHeight+ increaseSize;
        Debug.Log($"Yat: textSize: {tmpText.preferredHeight},  finalsize: {preferredHeight}");
        Vector2 size = rectTransform.sizeDelta;
        if (tmpText.preferredHeight > 52 && tmpText.preferredHeight<90)
        {
            size.y = 120f;
        }
        else if(tmpText.preferredHeight<52)
        {
            size.y = 78f;
        }
        else if(tmpText.preferredHeight > 90 && tmpText.preferredHeight < 110)
        {
            size.y = 150f;
        }
        else if(tmpText.preferredHeight > 120)
        {
            size.y = 160f+increaseSize;
        }
        rectTransform.sizeDelta = size;
    }
}
