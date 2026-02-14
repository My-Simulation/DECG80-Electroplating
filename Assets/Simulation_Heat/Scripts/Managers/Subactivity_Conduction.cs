using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Subactivity_Conduction : MonoBehaviour
{
    #region Unity Essentials
    private void OnEnable()
    {
        ResetThis();
    }
    private void Start()
    {
        meshRenderer.material = materials[0];
        meshRenderer.material.SetFloat("_HeatProgress", 1);
    }
    #endregion

    #region Naming Section
    public TMP_Text MaterialNameText;
    public CustomDropdown MaterialDropdown;
    public bool isMaterialSet;
    public bool isGoodConductor;
    public void SetMaterialName()
    {
        isMaterialSet = true;
        MaterialNameText.text = MaterialDropdown.GetCurrentValue();
        OnMaterialUpdate();
    }
    #endregion

    #region Materials Section
    [Header("Copper,Iron || Glass,Brick")]
    public Material[] materials;//Copper,Iron || Glass,Brick
    public MeshRenderer meshRenderer;
    public void OnMaterialUpdate()
    {
        if(MaterialDropdown.GetCurrentIndex() >= 0)
        {
            meshRenderer.material = materials[MaterialDropdown.GetCurrentIndex()];
            meshRenderer.material.SetFloat("_HeatProgress", 1);
            FindObjectOfType<Activity_Conduction>().CheckMaterialsSetting();
        }
    }
    #endregion

    #region Conduction Section
    public Rod rod;
    public void StartConduction()
    {
        if(isGoodConductor)
        {
            if(MaterialDropdown.GetCurrentIndex() == 0)
            {
                rod.HeatTravelTime = 6;//Time for copper
            }
            else
            {
                rod.HeatTravelTime = 10;//Time for iron
            }
        }
        else
        {
            if (MaterialDropdown.GetCurrentIndex() == 0)
            {
                rod.HeatTravelTime = 14;//Time for Glass
            }
            else
            {
                rod.HeatTravelTime = 18;//Time for Brick
            }
        }
        rod.HeatTheRod();
        if(!isGoodConductor)
        {
            FindObjectOfType<Activity_Conduction>().SetHeatSuccessAfterTSeconds((int)rod.HeatTravelTime+2);
        }
    }
    #endregion

    #region Utils
    public void ResetThis()
    {
        rod.ClockNeedle.transform.localRotation = Quaternion.Euler(0, 0, 0);
        OnMaterialUpdate();
    }
    #endregion
}
