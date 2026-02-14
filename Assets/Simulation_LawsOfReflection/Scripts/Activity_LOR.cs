using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizManager;

public class Activity_LOR : MonoBehaviour, IActivity
{
    public GameObject HeaderPopup;
    public TMP_Text HeaderText;
    public Laser LaserLight;
    public GameObject QuizPanel;
    public List<Question> Step_One_Questions;

    //Other References
    public GameObject Protector_Geomtery;
    public void StartActivity()
    {
        OnFirstQuestionCompleted();
    }
    public void OnFirstQuestionCompleted()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the laser light.";
        LaserLight.GetComponent<OnModelClick>().Interactable = true;
    }

    public GameObject LOR_Panel;
    public void OnClickLaserLight()
    {
        LOR_Panel.SetActive(true);
        HeaderPopup.SetActive(false);
        LaserLight.EnableLaser();
        LaserLight.GetComponent<OnModelClick>().Interactable = false;
        AudioManager.instance.Play(2);
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the Show Normal button.";
        ShowNormalButtonText.transform.parent.gameObject.SetActive(true);
    }

    public void ResetActivity()
    {
        LaserLight.DisableLaser();
        HeaderPopup.SetActive(false);
        LOR_Panel.SetActive(false);
        AngleSelectionPanel.SetActive(false);
        ShowNormalButtonText.transform.parent.gameObject.SetActive(true);
        ShowNormalButtonText.text = "Show Normal";
        HideNormal();
        Protector.SetActive(false);
        ShowProtectorText.text = "Show Protractor";
        ShowRayDiagramButton.SetActive(false);
        StoreDataButton.SetActive(false);
        StoreDataPanel.SetActive(false);
        QuizPanel.SetActive(false);
        ResetActivityButton.SetActive(false);
        RegularPanel.SetActive(false);
        for (int i = StoreDataParent.transform.childCount-1; i >= 0 ;i--)
        {
            Destroy(StoreDataParent.transform.GetChild(i).gameObject);
        }
    }
    public void InActivityReset()
    {
        LaserLight.DisableLaser();
        HeaderPopup.SetActive(false);
        AngleSelectionPanel.SetActive(true);
        ShowNormalButtonText.transform.parent.gameObject.SetActive(true);
        HideNormal();
        Protector.SetActive(false);
        ShowProtectorText.text = "Show Protractor";
        ShowRayDiagramButtonText.text = "Show Ray Diagram";
        ShowNormalButtonText.text = "Show Normal";
        NormalButtonToggle = false;
        ShowProtectorToggle = false;
        ShowRayToggle = false;
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the laser light.";
        LaserLight.GetComponent<OnModelClick>().Interactable = true;
        ResetActivityButton.SetActive(false);
        RegularPanel.SetActive(false);
        StoreDataPanel.SetActive(false);
        AngleSelectionPanel.SetActive(false);
        ShowNormalButtonText.transform.parent.gameObject.SetActive(false);
    }

    public TMP_Text ShowNormalButtonText;
    public GameObject AngleSelectionPanel;
    public bool NormalButtonToggle;
    public void OnClickShowNormalButton()
    {
        if(!NormalButtonToggle)
        {
            NormalButtonToggle = true;
            AngleSelectionPanel.SetActive(true);
            ShowNormalButtonText.text = "Hide Normal";
            AudioManager.instance.Play(3);
            ShowNormal();
        }
        else
        {
            NormalButtonToggle = false;
            AngleSelectionPanel.SetActive(false);
            ShowNormalButtonText.text = "Show Normal";
            HideNormal();
        }
    }
    public GameObject NormalHolder;
    public Image[] FillImages;
    public TMP_Text[] AngleTexts;
    public bool IsShowingNormal;
    public GameObject MarkedPoints;
    private void Update()
    {
        if(IsShowingNormal)
        {
            FillImages[0].fillAmount = (0.25f) * LaserLight.Angle.value / 89;
            FillImages[1].fillAmount = (0.25f) * LaserLight.Angle.value / 89;
            AngleTexts[0].text = LaserLight.Angle.value.ToString("F0") + "°";
            AngleTexts[1].text = LaserLight.Angle.value.ToString("F0") + "°";
        }
    }
    public void OnClickMarkPoints()
    {
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click the Show Protractor button.";
    }
    void ShowNormal()
    {
        NormalHolder.SetActive(true);
        IsShowingNormal = true;
        ShowProtectorText.text = "Show Protractor";
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the Mark point button.";
    }
    void HideNormal()
    {
        MarkedPoints.SetActive(false);
        NormalHolder.SetActive(false);
        IsShowingNormal = false;
        ShowProtectorText.transform.parent.gameObject.SetActive(false);
        StoreDataButton.gameObject.SetActive(false);
        //for (int i = StoreDataParent.transform.childCount - 1; i >= 0; i--)
        //{
        //    Destroy(StoreDataParent.transform.GetChild(i).gameObject);
        //}
        StoreDataButton.SetActive(false);
        StoreDataPanel.SetActive(false);
        HeaderPopup.SetActive(false);
    }

    public GameObject Protector;
    public TMP_Text ShowProtectorText;
    public bool ShowProtectorToggle;
    public void OnClickShowProtector()
    {
        if(!ShowProtectorToggle)
        {
            ShowProtectorToggle = true;
            ShowProtectorText.text = "Hide Protractor";
            Protector.SetActive(true);
            //Click on the Show Ray Diagram.
            HeaderPopup.SetActive(true);
            HeaderText.text = "Click on the Show Ray Diagram.";
        }
        else
        {
            ShowProtectorToggle = false;
            ShowProtectorText.text = "Show Protractor";
            Protector.SetActive(false);
        }
    }

    public GameObject ShowRayDiagramButton;
    public TMP_Text ShowRayDiagramButtonText;

    Color LeftImageColor = new Color();
    Color RightImageColor = new Color();
    Color LRMatColor = new Color();
    public Color ShowDiagramImageColor;
    public MeshRenderer LaserLightRenderer;
    public GameObject[] MirrorComponents;
    public GameObject[] OtherButtons;
    public List<Question> EndingQuestions;
    public bool ShowRayToggle;
    public void OnClickShowRayDiagram()
    {
        if (!ShowRayToggle)
        {
            ShowRayToggle = true;
            HeaderPopup.SetActive(false);
            LeftImageColor = FillImages[0].color;
            RightImageColor = FillImages[1].color;
            FillImages[0].color = ShowDiagramImageColor;
            FillImages[1].color = ShowDiagramImageColor;
            LRMatColor = LaserLight.lineRenderer.material.GetColor("_BaseColor");
            LaserLight.lineRenderer.material.SetColor("_BaseColor",Color.black);
            ShowRayDiagramButtonText.text = "Hide Ray Diagram";
            LaserLightRenderer.enabled = false;
            MirrorComponents[0].SetActive(false);
            MirrorComponents[1].SetActive(false);
            foreach(var b in OtherButtons)
            {
                b.SetActive(false);
            }
            QuizPanel.SetActive(true);
            QuizPanel.GetComponent<QuizManager>().Initialize(EndingQuestions, OnQuizEnd);

            //for (int i = StoreDataParent.transform.childCount - 1; i >= 0; i--)
            //{
            //    Destroy(StoreDataParent.transform.GetChild(i).gameObject);
            //}

            StoreDataButton.SetActive(false);
            StoreDataPanel.SetActive(false);
        }
        else
        {
            ShowRayToggle = false;
            FillImages[0].color = LeftImageColor;
            FillImages[1].color = RightImageColor;
            LaserLight.lineRenderer.material.SetColor("_BaseColor",LRMatColor);
            LaserLightRenderer.enabled = true;
            MirrorComponents[0].SetActive(true);
            MirrorComponents[1].SetActive(true);
            ShowRayDiagramButtonText.text = "Show Ray Diagram";
            foreach (var b in OtherButtons)
            {
                b.SetActive(true);
            }
        }
    }

    //Store the data will be enabled here
    public GameObject StoreDataButton;
    public GameObject StoreDataPanel;
    public GameObject StoreDataPrefab;
    public GameObject StoreDataParent;
    public void OnQuizEnd()
    {
        FillImages[0].color = LeftImageColor;
        FillImages[1].color = RightImageColor;
        LaserLight.lineRenderer.material.SetColor("_BaseColor", LRMatColor);
        LaserLightRenderer.enabled = true;
        MirrorComponents[0].SetActive(true);
        MirrorComponents[1].SetActive(true);
        ShowRayDiagramButtonText.text = "Show Ray Diagram";
        foreach (var b in OtherButtons)
        {
            b.SetActive(true);
        }
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the Store Data button.";
        StoreDataButton.SetActive(true);
        StoreDataPanel.SetActive(true);
    }

    public void OnClick_StoreDataButton()
    {
        StoreDataButton.SetActive(false);
        float angle = LaserLight.Angle.value;
        if(StoreDataParent.transform.childCount < 4)
        {
            GameObject _d = Instantiate(StoreDataPrefab, StoreDataParent.transform, false);
            _d.transform.GetChild(0).GetComponent<TMP_Text>().text = $"{angle:F0}°";
            _d.transform.GetChild(1).GetComponent<TMP_Text>().text = $"{angle:F0}°";
        }
        else
        {
            Debug.Log("Already added all the data");
        }
        HeaderPopup.SetActive(true);
        HeaderText.text = "Click on the Regular/Irregular reflection button.";
        foreach(var g in AllButtons)
        {
            g.SetActive(false);
        }
        RegularIrregularButton.SetActive(true);
    }
    public List<GameObject> AllButtons;
    public GameObject RegularIrregularButton;
    public GameObject ResetActivityButton;
    public GameObject RegularPanel;
    public void OnClickRegularIrregularButton()
    {
        HeaderPopup.SetActive(false);
        ShowNormalButtonText.gameObject.transform.parent.gameObject.SetActive(false);
        RegularIrregularButton.SetActive(false);
        ResetActivityButton.SetActive(true);
        RegularPanel.SetActive(true);
        StoreDataPanel.SetActive(false);
    }
}