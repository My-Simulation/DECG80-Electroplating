using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LabelBoxHandler : MonoBehaviour
{
    public TMP_Text InfoText;
    public TMP_Text InfoText1;
    RectTransform rt;
    private void Start()
    {
        rt = GetComponent<RectTransform>();
    }
    public void Initialise(string _info,string _info1)
    {
        InfoText.text = _info;
        InfoText1.text = _info1;
    }
    //private void OnEnable()
    //{
    //    if(HeatLocalisation.instance)
    //    {
    //        HeatLocalisation.instance.OnLanguageChanged += SetContentHeight;
    //    }
    //}
    //private void OnDisable()
    //{
    //    if(HeatLocalisation.instance)
    //    {
    //        HeatLocalisation.instance.OnLanguageChanged -= SetContentHeight;
    //    }
    //}

    //private void SetContentHeight()
    //{
    //    StartCoroutine(SetContent());
    //}

    //void Update()
    //{
    //    float height = rt.sizeDelta.y;
    //    rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -height / 2);
    //}
    //IEnumerator SetContent()
    //{
    //    yield return new WaitForEndOfFrame();
    //    GetComponent<VerticalLayoutGroup>().enabled = false;
        
    //    yield return new WaitForEndOfFrame();
    //    yield return new WaitForEndOfFrame();
    //    GetComponent<VerticalLayoutGroup>().enabled = true;
    //}
}