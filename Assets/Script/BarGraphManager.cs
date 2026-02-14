using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BarGraphManager : MonoBehaviour
{

   public Image voltageImage;
   public Image currentImage;
   public Image currentImage1;
   public Image resistenceImage;
   private void Update()
   {
      if (FindObjectOfType<WireBallAniimation>().IsKeyOn)
      {

         string voltageString = FindObjectOfType<CellManager>().voltagetxt.text;
         string currentString = FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text;
         string resistanceString = FindObjectOfType<VoltmeterDrag>().valueTextVolatageInCalculation.text;

         if (float.TryParse(voltageString, out float voltage) && float.TryParse(currentString, out float current))
         {

            UpdateVoltageVSCurrGraph(voltage, current);
         }
         if (float.TryParse(resistanceString, out float resistance) && float.TryParse(currentString, out float current1))
         {

            UpdateResVSCurrGraph(resistance, current1);
         }
      }
      else{
         //UpdateVoltageVSCurrGraph(voltage, current);
         string voltageString = FindObjectOfType<CellManager>().voltagetxt.text;
         string currentString = FindObjectOfType<WireBallAniimation>().CurrentAnswerText.text ;
         string resistanceString = FindObjectOfType<VoltmeterDrag>().valueTextVolatageInCalculation.text;

         if (float.TryParse(voltageString, out float voltage) && float.TryParse(currentString, out float current))
         {

            UpdateVoltageVSCurrGraph(voltage, 0);
         }
         UpdateResVSCurrGraph( 0, 0 );
         Debug.Log("Off");
        
      }
   }
   public void UpdateVoltageVSCurrGraph(float voltageValue, float currentValue)
   {
      voltageImage.fillAmount = voltageValue / 10;
      currentImage.fillAmount = currentValue / 10;

   }

   public void UpdateResVSCurrGraph(float Resistence, float currentValue)
   {
      resistenceImage.fillAmount = Resistence / 10;
      currentImage1.fillAmount = currentValue / 10;

   }
}
