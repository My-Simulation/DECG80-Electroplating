using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomTransform : MonoBehaviour
{
    public bool isQuizPanel;
    private void Update()
    {
        if(isQuizPanel)
        {
            RectTransform rt = GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -(rt.sizeDelta.y / 2));
        }
    }
}
