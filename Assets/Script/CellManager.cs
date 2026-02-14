using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CellManager : MonoBehaviour
{
  public int TotalCellCurrent = 1 ;
    public float Value = 1.5f;
    public TMP_Text voltagetxt;
    public TMP_Text CalculationVoltage;
    public Button IncreaseButton;
    public Button DecreaseButton;
    public GameObject Cell1 , Cell2 , Cell3 , Cell4 , Cell5, Cell6, Cell7, Cell8 , Cell9;
    public GameObject CellPart1 , CellPart2 , CellPart3 , CellPart4 , CellPart5, CellPart6, CellPart7, CellPart8 , CellPart9;

    void Update(){
        if(Value == 1.5){
            Cell1.SetActive(true);
            Cell2.SetActive(false);
            Cell3.SetActive(false);
            Cell4.SetActive(false);
            Cell5.SetActive(false);
            Cell6.SetActive(false);
            Cell7.SetActive(false);
            Cell8.SetActive(false);
            Cell9.SetActive(false);

             CellPart1.SetActive(true);
             CellPart2.SetActive(false);
             CellPart3.SetActive(false);
             CellPart4.SetActive(false);
             CellPart5.SetActive(false);
             CellPart6.SetActive(false);
             CellPart7.SetActive(false);
             CellPart8.SetActive(false);
             CellPart9.SetActive(false);
             IncreaseButton.interactable = true;
            DecreaseButton.interactable = false;

        }
        else if(Value == 3){
            Cell1.SetActive(false);
            Cell2.SetActive(true);
            Cell3.SetActive(true);
            Cell4.SetActive(false);
            Cell5.SetActive(false);
            Cell6.SetActive(false);
            Cell7.SetActive(false);
            Cell8.SetActive(false);
            Cell9.SetActive(false);

             CellPart1.SetActive(false);
             CellPart2.SetActive(true);
             CellPart3.SetActive(true);
             CellPart4.SetActive(false);
             CellPart5.SetActive(false);
             CellPart6.SetActive(false);
             CellPart7.SetActive(false);
             CellPart8.SetActive(false);
             CellPart9.SetActive(false);
             IncreaseButton.interactable = true;
            DecreaseButton.interactable = true;
        }

      else   if(Value == 4.5){
            Cell1.SetActive(true);
            Cell2.SetActive(false);
            Cell3.SetActive(false);
            Cell4.SetActive(true);
            Cell5.SetActive(true);
            Cell6.SetActive(false);
            Cell7.SetActive(false);
            Cell8.SetActive(false);
            Cell9.SetActive(false);

             CellPart1.SetActive(true);
             CellPart2.SetActive(false);
             CellPart3.SetActive(false);
             CellPart4.SetActive(true);
             CellPart5.SetActive(true);
             CellPart6.SetActive(false);
             CellPart7.SetActive(false);
             CellPart8.SetActive(false);
             CellPart9.SetActive(false);
             IncreaseButton.interactable = true;
            DecreaseButton.interactable = true;
        }
        else if(Value == 6){
            Cell1.SetActive(false);
            Cell2.SetActive(true);
            Cell3.SetActive(true);
            Cell4.SetActive(false);
            Cell5.SetActive(false);
            Cell6.SetActive(true);
            Cell7.SetActive(true);
            Cell8.SetActive(false);
            Cell9.SetActive(false);

             CellPart1.SetActive(false);
             CellPart2.SetActive(true);
             CellPart3.SetActive(true);
             CellPart4.SetActive(false);
             CellPart5.SetActive(false);
             CellPart6.SetActive(true);
             CellPart7.SetActive(true);
             CellPart8.SetActive(false);
             CellPart9.SetActive(false);
             IncreaseButton.interactable = true;
            DecreaseButton.interactable = true;
            
        }
        else if(Value == 7.5){
               Cell1.SetActive(true);
            Cell2.SetActive(false);
            Cell3.SetActive(false);
            Cell4.SetActive(true);
            Cell5.SetActive(true);
            Cell6.SetActive(false);
            Cell7.SetActive(false);
            Cell8.SetActive(true);
            Cell9.SetActive(true);

             CellPart1.SetActive(true);
             CellPart2.SetActive(false);
             CellPart3.SetActive(false);
             CellPart4.SetActive(true);
             CellPart5.SetActive(true);
             CellPart6.SetActive(false);
             CellPart7.SetActive(false);
             CellPart8.SetActive(true);
             CellPart9.SetActive(true);
            IncreaseButton.interactable = false;
            DecreaseButton.interactable = true;
        }
        else{
            Debug.Log("1");
        }
    }

    public void DecreaseVoltage(){
        if(Value != 1.5){
        Value = Value - 1.5f;}
        voltagetxt.text = Value.ToString("F1");
        CalculationVoltage.text = Value.ToString("F1");
    }
     public void IncreaseVoltage(){
        if(Value != 7.5){
        Value = Value + 1.5f;}
        voltagetxt.text = Value.ToString("F1");
        CalculationVoltage.text = Value.ToString("F1");
    }


}
