using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class Activity_OhmsLaw : MonoBehaviour, IActivity
{
    #region Visual Elements
    public Light bulbLight;                           // Bulb light intensity
    public GameObject[] cellGameObjects;              // 9 cells (index 0-8)
    public Transform rheostatStartPoint;              // Left = R=1.0
    public Transform rheostatEndPoint;                // Right = R=10.0
    public GameObject rheostatSlider;                 // 3D draggable slider
    public Button plusCellButton;                     // + voltage
    public Button minusCellButton;                    // - voltage
    public GameObject keyModel;                       // 3D Key model (clickable)
    public GameObject CalculationPanel;                       // 3D Key model (clickable)
    public GameObject VoltagePanel;                       // 3D Key model (clickable)
    public Animator keyAnimator;                      // Key on/off animation
    public TMP_Text voltageText;
    public TMP_Text voltageText1;
    public TMP_Text currentText;
   // public TMP_Text calculationFormulaText;
    public TMP_Text resistanceText;
    public TMP_Text resistanceText1;
    #endregion

    #region State
    public bool isActivityTabActive = false;
    private float voltageValue = 1.5f;         // 1 to 5
    private float resistanceValue = 5f;   // 1.0 to 10.0 (0.1 steps) — persists forever!
    private float currentValue = 0f;      // I = V / R
    public bool circuitOn = true;       // Circuit state persists across tabs
    public bool isDragging = false;
    #endregion

    private const float MIN_RESISTANCE = 1.0f;
    private const float MAX_RESISTANCE = 10.0f;
    private const float RESISTANCE_STEP = 0.1f;


    [Header("Ammeter Needle rotation")]
    // Ammeter needle (rotates based on current)
    public GameObject ammeterNeedle;
    public Vector3 ammeterMinRotation = new Vector3(35.468f, -57.23f, 20.481f); // rotation at current = 0
    public Vector3 ammeterMaxRotation = new Vector3(2.179f, -2.574f, 40.225f);   // rotation at max current
    public Vector3 ammeterOffRotation = new Vector3(34.614f, -62.383f, 20.987f);
    public float ammeterMaxCurrent = 7.5f;

    [Header("Wire Ball (movement only)")]
   public Transform[] balls;            // assign moving ball transforms
   public Transform[] pathPoints;       // ordered waypoints (>=2)
   public float minBallSpeed = 0.1f;    // speed when current is minimum (or 0)
   public float maxBallSpeed = 5f;      // speed at reference max current
   public float wireMaxCurrent = 7.5f;  // reference for normalizing current -> speed
   private float[] ballProgress; 


   
     [System.Serializable]
    public struct ObservationRow
    {
        public TMP_Text SNoText;
        public TMP_Text VoltageText;
        public TMP_Text CurrentText;
        public TMP_Text ResistanceText;
    }
 [Header("Obseravation Table")]
    public List<ObservationRow> observationRows = new List<ObservationRow>(); // assign in inspector (rows)
    public Button storeButton;   // assign in inspector
    public GameObject KeyPopUp;  // assign in inspector (popup shown when key is off)

    private HashSet<string> storedObservationKeys = new HashSet<string>();
    private int currentObservationIndex = 0;


    public GameObject HeaderPractice;
    public GameObject HeaderObservation;

    [Header("LineGraph")]
    public float angle;
     public float angleOffset = 2.5f;
    public Image VoltBar;
    public Image CurrentBar;
    public RectTransform rotatingImage;
    public TMP_Text intersectionText;
    public Vector2 padding = new Vector2(10, 10);
    public Image circleImage;


    [Header("BarGraph")]
      public Image voltageImage;    // voltage bar image (fill 0..1 maps to 0..10 V)
      public Image currentImage;    // current bar image (fill 0..1 maps to 0..10 A)
      public Image currentImage1;   // second current bar used in original script
      public Image resistenceImage; 



      [Header("Graph Controls")]

      public Button lineGraphButton;
      public Button barGraph1Button;
      public Button barGraph2Button;
      public GameObject lineGraphGO;
      public GameObject barGraph1GO;
      public GameObject barGraph2GO;
      public GameObject MainGraphParent;

       public Sprite graphButtonDefaultSprite;
   public Sprite graphButtonSelectedSprite;

    [Header("Rheostat Arrow Hint")]
     public GameObject sliderArrow;             // arrow indicator (world or UI). assign in inspector
     public Vector3 arrowWorldOffset = new Vector3(0f, 0.2f, 0f); // offset above slider in world units
     public float arrowUIOffsetY = 40f;         // vertical offset when arrow is UI anchored
     private bool arrowHiddenByDrag = false;   
    #region IActivity
    public void StartActivity()
    {
        // Only reset voltage on first enter — resistance & circuit state persist
        if (voltageValue == 0) voltageValue = 1.5f;
        UpdateAllVisuals();
        isActivityTabActive = true;

        CalculationPanel.SetActive(true);
        VoltagePanel.SetActive(true);
        ResetObservationTable();
      ShowLineGraph();
        UpdateGraphButtonSprites();
        MainGraphParent.SetActive(true);
        HeaderPractice.SetActive(true);

        arrowHiddenByDrag = false;
        if (sliderArrow != null) sliderArrow.SetActive(true);
        PositionSliderArrowImmediate();
       // circuitOn = true;       // Circuit state persists across tabs
   //
}

    public void ResetActivity()
    {
        // Only reset voltage — resistance & circuit state stay as-is
       voltageValue = 1.5f;
        UpdateAllVisuals();
        isActivityTabActive = false;
        CalculationPanel.SetActive(false);
        VoltagePanel.SetActive(false);
        ResetObservationTable();
        MainGraphParent.SetActive(false);
        HeaderPractice.SetActive(false);
          if (sliderArrow != null) sliderArrow.SetActive(false);
        //  circuitOn = true;       // Circuit state persists across tabs
        //isDragging = true;
    }
    #endregion

    #region Click & Drag Handlers
    // Click on 3D key model
    // private void OnMouseDown()
    // {
    //     if (keyModel != null && gameObject == keyModel)
    //     {
    //         ToggleCircuit();

    //         Debug.Log("IsKeyClicked");
    //     }
    // }

    public void OnPlusCellClicked()
    {
        if (voltageValue < 7.5)
        {
            voltageValue = voltageValue + 1.5f ;
            UpdateAllVisuals();
        }
    }

    public void OnMinusCellClicked()
    {
        if (voltageValue > 1.5)
        {
            voltageValue = voltageValue-1.5f;
            UpdateAllVisuals();
        }
    }

    // Drag rheostat — works anytime
    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
         HideArrowOnDrag();
    }    // ...existing code...
        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;
            Debug.Log("isDrag");
    
            Vector3 mousePos = Input.mousePosition;
            Debug.Log("isDrag");
            mousePos.z = -Camera.main.transform.position.z;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            Debug.Log("isDrag");
       // float t = Mathf.InverseLerp(rheostatStartPoint.localPosition.x, rheostatEndPoint.localPosition.x, worldPos.x);
      // Use world positions for start/end and clamp
           float t = Mathf.InverseLerp(rheostatStartPoint.position.x, rheostatEndPoint.position.x, worldPos.x);
             t = Mathf.Clamp01(t);
             Debug.Log("isDrag");
     
             // Snap to 0.1 increments
             float snappedResistance = MIN_RESISTANCE + (Mathf.Round(t * (MAX_RESISTANCE - MIN_RESISTANCE) / RESISTANCE_STEP) * RESISTANCE_STEP);
             snappedResistance = Mathf.Clamp(snappedResistance, MIN_RESISTANCE, MAX_RESISTANCE);
     
             resistanceValue = snappedResistance;
     
             Vector3 newPos = Vector3.Lerp(rheostatStartPoint.position, rheostatEndPoint.position, t);
             rheostatSlider.transform.position = newPos;
              Debug.Log("isDrag");
             
             UpdateAllVisuals();
         }
     
    // ...existing code...
        private void Start()
        {
            if (keyModel != null)
            {
                Collider col = keyModel.GetComponent<Collider>();
                if (col == null)
                    col = keyModel.AddComponent<BoxCollider>();
            }
            // Ensure rheostat slider can receive physics raycasts / mouse clicks
            if (rheostatSlider != null)
            {
                Collider col = rheostatSlider.GetComponent<Collider>();
                if (col == null)
                    rheostatSlider.AddComponent<BoxCollider>();
           }
            if (balls != null && balls.Length > 0)
           {
               ballProgress = new float[balls.Length];
               for (int i = 0; i < balls.Length; i++)
               {
                   // stagger start positions along path
                   ballProgress[i] = i / (float)Mathf.Max(1, balls.Length);
               }
           }

             storedObservationKeys = new HashSet<string>();
           currentObservationIndex = 0;
           if (storeButton != null)
           {
               storeButton.onClick.RemoveAllListeners();
               storeButton.onClick.AddListener(StoreObservation);
           }

             if (lineGraphButton != null)
            {
                lineGraphButton.onClick.RemoveAllListeners();
                lineGraphButton.onClick.AddListener(ShowLineGraph);
            }
            if (barGraph1Button != null)
            {
                barGraph1Button.onClick.RemoveAllListeners();
                barGraph1Button.onClick.AddListener(ShowBarGraph1);
            }
            if (barGraph2Button != null)
            {
                barGraph2Button.onClick.RemoveAllListeners();
                barGraph2Button.onClick.AddListener(ShowBarGraph2);
            }

            // Default: show line graph if any graph GO assigned
          

          //  UpdateGraphButtonSprites();
        
        }
    // ...existing code...
        // Allow dragging the 3D slider with the mouse (works together with PhysicsRaycaster on the Camera)
        private Plane dragPlane;
        private void OnMouseDown()
        {
            if(FindObjectOfType<Menu_AMD>().isInteractable)
            return;
            // Start dragging only if clicked on the slider collider
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider != null && hit.collider.gameObject == rheostatSlider)
            {
                isDragging = true;
                // plane that faces the camera and goes through the slider (keeps pointer projection consistent)
                dragPlane = new Plane(-Camera.main.transform.forward, rheostatSlider.transform.position);
                  HideArrowOnDrag();
                   HeaderPractice.SetActive(false);

            }
            else
            {
                // existing click handling for keyModel
                if (keyModel != null && hit.collider != null && hit.collider.gameObject == keyModel)
                {
                    ToggleCircuit();
                }
            }
        }
    
        private void OnMouseDrag()
        {
            if (!isDragging) return;
            if(FindObjectOfType<Menu_AMD>().isInteractable)
            {
                return;
            }
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (dragPlane.Raycast(ray, out float enter))
            {
                Vector3 worldPos = ray.GetPoint(enter);
                float t = Mathf.InverseLerp(rheostatStartPoint.position.x, rheostatEndPoint.position.x, worldPos.x);
                t = Mathf.Clamp01(t);
    
                // snap
                float snappedResistance = MIN_RESISTANCE + (Mathf.Round(t * (MAX_RESISTANCE - MIN_RESISTANCE) / RESISTANCE_STEP) * RESISTANCE_STEP);
                snappedResistance = Mathf.Clamp(snappedResistance, MIN_RESISTANCE, MAX_RESISTANCE);
                resistanceValue = snappedResistance;
    
                Vector3 newPos = Vector3.Lerp(rheostatStartPoint.position, rheostatEndPoint.position, t);
                rheostatSlider.transform.position = newPos;
                UpdateAllVisuals();
            }
        }
    
        private void OnMouseUp()
        {
            isDragging = false;
       }
    // ...existing code...

    // public void OnDrag(PointerEventData eventData)
    // {
    //     if (!isDragging) return;
    //     Debug.Log("isDrag");

    //     Vector3 mousePos = Input.mousePosition;
    //     Debug.Log("isDrag");
    //     mousePos.z = -Camera.main.transform.position.z;
    //     Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
    //     Debug.Log("isDrag");
    //     float t = Mathf.InverseLerp(rheostatStartPoint.localPosition.x, rheostatEndPoint.localPosition.x, worldPos.x);
    //     t = Mathf.Clamp01(t);
    //     Debug.Log("isDrag");

    //     // Snap to 0.1 increments
    //     float snappedResistance = MIN_RESISTANCE + (Mathf.Round(t * (MAX_RESISTANCE - MIN_RESISTANCE) / RESISTANCE_STEP) * RESISTANCE_STEP);
    //     snappedResistance = Mathf.Clamp(snappedResistance, MIN_RESISTANCE, MAX_RESISTANCE);

    //     resistanceValue = snappedResistance;

    //     Vector3 newPos = Vector3.Lerp(rheostatStartPoint.position, rheostatEndPoint.position, t);
    //     rheostatSlider.transform.position = newPos;
    //      Debug.Log("isDrag");
        
    //     UpdateAllVisuals();
    // }

    // public void OnEndDrag(PointerEventData eventData)
    // {
    //     isDragging = false;
    // }
    #endregion

    #region Circuit Control
    public void ToggleCircuit()
    {

        if(!FindObjectOfType<Menu_AMD>().isInteractable)
        {
        circuitOn = !circuitOn;

        if (keyAnimator != null)
        {
            keyAnimator.Play(circuitOn ? "OpenKey" : "CloseKey");
        }

        UpdateAllVisuals();
        }
    }

    void Update()
    {
        // Continuously update visuals
          UpdateBallPositions();
           UpdateBarGraphs();
            if (sliderArrow != null && sliderArrow.activeSelf && !arrowHiddenByDrag)
               PositionSliderArrowImmediate();
           UpdateLineGraph();
    }
    #endregion

    #region Visual Updates
    private void UpdateAllVisuals()
    {
        UpdateVoltageText();
        UpdateResistanceText();
        UpdateCurrentText();
        UpdateBulbIntensity();
        UpdateCellVisuals(voltageValue);
        UpdateAmmeterNeedle();
           UpdateLineGraph();
            UpdateBarGraphs();
             if (sliderArrow != null && sliderArrow.activeSelf && !arrowHiddenByDrag)
                PositionSliderArrowImmediate();
       //  UpdateBallPositions();
    }

    private void UpdateVoltageText()
    {
        if (voltageText){ 
            voltageText.text = voltageValue.ToString("F1");
            voltageText1.text = voltageValue.ToString("F1");
        }
    }

    private void UpdateResistanceText()
    {
        if (resistanceText)
        {
            if (circuitOn)
               { resistanceText.text = resistanceValue.ToString("F1");
                resistanceText1.text = resistanceValue.ToString("F1") + " Ω";}
            else{
                resistanceText.text = "∞";
                resistanceText1.text = "∞ Ω";}
        }
    }

    private void UpdateCurrentText()
    {
        if (currentText)
        {
            if (circuitOn && resistanceValue > 0.01f)
                currentValue = voltageValue / resistanceValue;
            else
                currentValue = 0f;

            currentText.text = currentValue.ToString("F2") + " A";
        }
    }

    private void UpdateBulbIntensity()
    {
        if (bulbLight == null) return;
        if (!circuitOn)
        {
            if (bulbLight.gameObject.activeSelf)
                bulbLight.gameObject.SetActive(false);
            return;
        }

         if (!bulbLight.gameObject.activeSelf)
            bulbLight.gameObject.SetActive(true);
        float maxPossibleCurrent = 7.5f / MIN_RESISTANCE; // 7.5 / 1.0 => 7.5 A
        float normalized = (maxPossibleCurrent > 0f) ? Mathf.Clamp01(currentValue / maxPossibleCurrent) : 0f;

        // If current is zero still show minimum visible intensity of 1 when key is on
        float intensity = Mathf.Lerp(1f, 10f, normalized);
        bulbLight.intensity = intensity;
    }
     private void UpdateAmmeterNeedle()
    {
        if (ammeterNeedle == null) return;

        // Needle off if circuit/key is off
       
       if (!circuitOn)
        {
            if (!ammeterNeedle.activeSelf)
                ammeterNeedle.SetActive(true);
            ammeterNeedle.transform.localRotation = Quaternion.Euler(ammeterOffRotation);
            return;
        }
        // circuit ON: ensure visible and rotate based on current
        if (!ammeterNeedle.activeSelf)
        ammeterNeedle.SetActive(true);
 
         float clampedCurrent = Mathf.Clamp(currentValue, 0f, ammeterMaxCurrent);
         float t = (ammeterMaxCurrent > 0f) ? clampedCurrent / ammeterMaxCurrent : 0f;
 
         Vector3 targetRotation = new Vector3(
             Mathf.Lerp(ammeterMinRotation.x, ammeterMaxRotation.x, t),
             Mathf.Lerp(ammeterMinRotation.y, ammeterMaxRotation.y, t),
             Mathf.Lerp(ammeterMinRotation.z, ammeterMaxRotation.z, t)
         );
 
         ammeterNeedle.transform.localRotation = Quaternion.Euler(targetRotation);
    }

    private void UpdateBallPositions()
   {
       if (balls == null || balls.Length == 0 || pathPoints == null || pathPoints.Length < 2)
           return;

       // Normalize current to [0,1] against reference wireMaxCurrent
       float normCurrent = (wireMaxCurrent > 0f) ? Mathf.Clamp01(currentValue / wireMaxCurrent) : 0f;
       // If circuit is off, speed = 0
       float speed = circuitOn ? Mathf.Lerp(minBallSpeed, maxBallSpeed, normCurrent) : 0f;

       for (int i = 0; i < balls.Length; i++)
       {
           if (balls[i] == null) continue;
           if (ballProgress == null || i >= ballProgress.Length) continue;

           ballProgress[i] += speed * Time.deltaTime;
           if (ballProgress[i] > 1f) ballProgress[i] -= 1f; // wrap

           Vector3 pos = GetPositionOnPath(ballProgress[i]);
           balls[i].position = pos;

           // Rotate ball to face the direction of travel
           float lookAhead = 0.02f;
           Vector3 posAhead = GetPositionOnPath(Mathf.Repeat(ballProgress[i] + lookAhead, 1f));
           Vector3 dir = posAhead - pos;
           if (dir.sqrMagnitude > 1e-6f)
               balls[i].rotation = Quaternion.LookRotation(dir.normalized);
       }
   }
   private Vector3 GetPositionOnPath(float t)
   {
       t = Mathf.Repeat(t, 1f);
       int segmentCount = Mathf.Max(1, pathPoints.Length - 1);
       float segmentProgress = t * segmentCount;
       int currentSegment = Mathf.FloorToInt(segmentProgress);
       float localT = segmentProgress - currentSegment;
       currentSegment = Mathf.Clamp(currentSegment, 0, segmentCount - 1);
       Vector3 startPoint = pathPoints[currentSegment].position;
       Vector3 endPoint = pathPoints[currentSegment + 1].position;
       return Vector3.Lerp(startPoint, endPoint, localT);
   }

    public float v = 177.5f;
    public float c = -190f;

    private void UpdateLineGraph()
      {
          // Use currentValue and voltageValue already computed in this script
         float voltage = voltageValue;
        float current = (circuitOn && resistanceValue > 0.01f) ? voltage / resistanceValue : 0f;

        // keep main currentValue in sync (so UI text / other systems read correct value)
        currentValue = current;
        if (currentText != null)
            currentText.text = currentValue.ToString("F2") + " A";

        // Calculate angle between I and V (current, voltage)
        angle = CalculateAngle(current, voltage);

        // Update rotating image
        if (rotatingImage != null)
            rotatingImage.localRotation = Quaternion.Euler(0f, 0f, angle);
          // Update VoltBar and CurrentBar positions/fill (mirror of AngleBetweenVI logic)
          // VoltBar X uses current; CurrentBar Y uses voltage (kept same mapping as original)
          if (VoltBar != null)
          {
              RectTransform voltRect = VoltBar.GetComponent<RectTransform>();
              float startX = v;
              float FractionX = 34.5f;
              float posY = startX + current * FractionX;
              voltRect.anchoredPosition = new Vector2(posY, voltRect.anchoredPosition.y);
              float voltFill = Mathf.Clamp01(voltage / 10f);
              VoltBar.fillAmount = voltFill;
          }

          if (CurrentBar != null)
          {
              RectTransform currRect = CurrentBar.GetComponent<RectTransform>();
              float startY = c;
              float FractionY = 37.5f;
              float posX = startY + voltage * FractionY;
              currRect.anchoredPosition = new Vector2(currRect.anchoredPosition.x, posX);
              float stepUnit = 1.5f;
              float fillPerStep = 0.139f;
              float steps = Mathf.Clamp(current / stepUnit, 0f, 5f); // up to 5 steps (7.5 A)
              float currFill = Mathf.Clamp01(steps * fillPerStep);
              CurrentBar.fillAmount = currFill;
          }

          // Update intersection text and circle image position/value
          if (intersectionText != null && VoltBar != null && CurrentBar != null)
          {
              Vector2 intersectionPosition = new Vector2(
                  VoltBar.GetComponent<RectTransform>().anchoredPosition.x,
                  CurrentBar.GetComponent<RectTransform>().anchoredPosition.y
              );
              intersectionText.GetComponent<RectTransform>().anchoredPosition = intersectionPosition + padding;
              intersectionText.text = $"({current:F2}A,{voltage:F1}V)";
          }

          if (circleImage != null && VoltBar != null && CurrentBar != null)
          {
              Vector2 intersectionPosition = new Vector2(
                  VoltBar.GetComponent<RectTransform>().anchoredPosition.x,
                  CurrentBar.GetComponent<RectTransform>().anchoredPosition.y
              );
              circleImage.rectTransform.anchoredPosition = intersectionPosition;
          }
      }

      private float CalculateAngle(float x, float y)
      {
          // angle between vectors (x,0) and (y,0) treated similar to original implementation
          float angleInRadians = Mathf.Atan2(y, x);
          float angleInDegrees = angleInRadians * Mathf.Rad2Deg;
           angleInDegrees += angleOffset;
         if (angleInDegrees < 0f) angleInDegrees += 360f;
        if (angleInDegrees >= 360f) angleInDegrees -= 360f;
          return angleInDegrees;
      }

      private void UpdateBarGraphs()
      {
          // Use internal values; when circuit is off treat current as 0
          float voltage = voltageValue;
          float current = (circuitOn && resistanceValue > 0.01f) ? voltage / resistanceValue : 0f;
          float resistance = resistanceValue;

          // clamp to expected ranges
          voltage = Mathf.Clamp(voltage, 0f, 10f);
          resistance = Mathf.Clamp(resistance, 0f, 10f);
          current = Mathf.Clamp(current, 0f, 10f);

          UpdateVoltageVSCurrGraph(voltage, current);
          UpdateResVSCurrGraph(resistance, current);
      }

      public void UpdateVoltageVSCurrGraph(float voltageValueLocal, float currentValueLocal)
      {
          if (voltageImage != null)
              voltageImage.fillAmount = Mathf.Clamp01(voltageValueLocal / 10f);
          if (currentImage != null)
              currentImage.fillAmount = Mathf.Clamp01(currentValueLocal / 10f);
      }

      public void UpdateResVSCurrGraph(float resistanceValueLocal, float currentValueLocal)
      {
          if (resistenceImage != null)
              resistenceImage.fillAmount = Mathf.Clamp01(resistanceValueLocal / 10f);
          if (currentImage1 != null)
          
              currentImage1.fillAmount = Mathf.Clamp01(currentValueLocal / 10f);
   }

         public void ShowLineGraph()
      {
          if (lineGraphGO != null) lineGraphGO.SetActive(true);
          if (barGraph1GO != null) barGraph1GO.SetActive(false);
          if (barGraph2GO != null) barGraph2GO.SetActive(false);
          UpdateLineGraph();
           UpdateGraphButtonSprites();
      }

      public void ShowBarGraph1()
      {
          if (lineGraphGO != null) lineGraphGO.SetActive(false);
          if (barGraph1GO != null) barGraph1GO.SetActive(true);
          if (barGraph2GO != null) barGraph2GO.SetActive(false);
          UpdateBarGraphs();
           UpdateGraphButtonSprites();
      }
      public void ShowBarGraph2()
      {
          if (lineGraphGO != null) lineGraphGO.SetActive(false);
          if (barGraph1GO != null) barGraph1GO.SetActive(false);
          if (barGraph2GO != null) barGraph2GO.SetActive(true);
          UpdateBarGraphs();
           UpdateGraphButtonSprites();
      }
       private void UpdateGraphButtonSprites()
      {
          if (graphButtonDefaultSprite == null || graphButtonSelectedSprite == null)
              return; // sprites not assigned

          // Helper to set sprite safely
          void SetButtonSprite(Button btn, Sprite s)
          {
              if (btn == null) return;
              Image img = btn.GetComponent<Image>();
              if (img != null) img.sprite = s;
          }

          bool lineOn = (lineGraphGO != null && lineGraphGO.activeSelf);
          bool b1On   = (barGraph1GO != null && barGraph1GO.activeSelf);
          bool b2On   = (barGraph2GO != null && barGraph2GO.activeSelf);

          SetButtonSprite(lineGraphButton, lineOn ? graphButtonSelectedSprite : graphButtonDefaultSprite);
          SetButtonSprite(barGraph1Button, b1On   ? graphButtonSelectedSprite : graphButtonDefaultSprite);
          SetButtonSprite(barGraph2Button, b2On   ? graphButtonSelectedSprite : graphButtonDefaultSprite);
      }
    private void UpdateCellVisuals(float v)
    {
        for (int i = 0; i < cellGameObjects.Length; i++)
        {
            if (cellGameObjects[i] != null)
                cellGameObjects[i].SetActive(false);
        }

        // Map 1.5,3.0,4.5,6.0,7.5 -> steps 1..5
        int step = Mathf.RoundToInt(v / 1.5f);

        switch (step)
        {
            case 1: if (cellGameObjects.Length > 0 && cellGameObjects[0] != null) cellGameObjects[0].SetActive(true); break;
            case 2:
                if (cellGameObjects.Length > 2)
                {
                    if (cellGameObjects[1] != null) cellGameObjects[1].SetActive(true);
                    if (cellGameObjects[2] != null) cellGameObjects[2].SetActive(true);
                }
                break;
            case 3:
                if (cellGameObjects.Length > 4)
                {
                    if (cellGameObjects[0] != null) cellGameObjects[0].SetActive(true);
                    if (cellGameObjects[3] != null) cellGameObjects[3].SetActive(true);
                    if (cellGameObjects[4] != null) cellGameObjects[4].SetActive(true);
                }
                break;
            case 4:
                if (cellGameObjects.Length > 6)
                {
                    if (cellGameObjects[1] != null) cellGameObjects[1].SetActive(true);
                    if (cellGameObjects[2] != null) cellGameObjects[2].SetActive(true);
                    if (cellGameObjects[5] != null) cellGameObjects[5].SetActive(true);
                    if (cellGameObjects[6] != null) cellGameObjects[6].SetActive(true);
                }
                break;
            case 5:
                if (cellGameObjects.Length > 8)
                {
                    if (cellGameObjects[0] != null) cellGameObjects[0].SetActive(true);
                    if (cellGameObjects[3] != null) cellGameObjects[3].SetActive(true);
                    if (cellGameObjects[4] != null) cellGameObjects[4].SetActive(true);
                    if (cellGameObjects[7] != null) cellGameObjects[7].SetActive(true);
                    if (cellGameObjects[8] != null) cellGameObjects[8].SetActive(true);
                }
                break;
        }
    }
    #endregion
 private void StoreObservation()
    {

        HeaderObservation.SetActive(false  );
        // Require key/circuit ON to store
        if (!circuitOn)
        {
            if (KeyPopUp != null) StartCoroutine(ShowKeyPopUp());
            return;
        }

        // Prepare values from current activity state
        string voltage = voltageValue.ToString("F1");
        string current = currentValue.ToString("F2");
        string resistance = resistanceValue.ToString("F1");

        string uniqueKey = $"{voltage}-{current}-{resistance}";

        if (storedObservationKeys.Contains(uniqueKey))
        {
            Debug.LogWarning("This data already exists in the table.");
            return;
        }

        if (currentObservationIndex >= observationRows.Count)
        {
            Debug.LogWarning("Table is full. Cannot store more rows.");
            return;
        }

        var row = observationRows[currentObservationIndex];
        if (row.SNoText != null) row.SNoText.text = (currentObservationIndex + 1).ToString();
        if (row.VoltageText != null) row.VoltageText.text = voltage;
        if (row.CurrentText != null) row.CurrentText.text = current;
        if (row.ResistanceText != null) row.ResistanceText.text = resistance;

        storedObservationKeys.Add(uniqueKey);
        currentObservationIndex++;
        Debug.Log("Observation stored.");
    }

    private IEnumerator ShowKeyPopUp()
    {
        if (KeyPopUp == null) yield break;
        KeyPopUp.SetActive(true);
        yield return new WaitForSeconds(2f);
        KeyPopUp.SetActive(false);
    }

    public void ResetObservationTable()
    {
        storedObservationKeys.Clear();
        currentObservationIndex = 0;
        foreach (var row in observationRows)
        {
            if (row.SNoText != null) row.SNoText.text = "---";
            if (row.VoltageText != null) row.VoltageText.text = "---";
            if (row.CurrentText != null) row.CurrentText.text = "---";
            if (row.ResistanceText != null) row.ResistanceText.text = "---";
        }
        Debug.Log("Observation table reset.");
    }

     private void HideArrowOnDrag()
     {
         if (sliderArrow == null) return;
         if (!arrowHiddenByDrag && sliderArrow.activeSelf)
         {
             sliderArrow.SetActive(false);
             arrowHiddenByDrag = true;
         }
     }

 private void PositionSliderArrowImmediate()
     {
         if (sliderArrow == null || rheostatSlider == null) return;

         RectTransform arrowRect = sliderArrow.GetComponent<RectTransform>();
         RectTransform sliderRect = rheostatSlider.GetComponent<RectTransform>();

         if (arrowRect != null && sliderRect != null)
         {
             // Both are UI elements: convert slider world position to arrow's parent local position.
             Canvas canvas = arrowRect.GetComponentInParent<Canvas>();
             Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
             Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(cam, sliderRect.position);
             RectTransform parentRect = arrowRect.parent as RectTransform;
             if (parentRect != null)
             {
                 Vector2 localPoint;
                 RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPos, cam, out localPoint);
                 arrowRect.anchoredPosition = localPoint + new Vector2(0f, arrowUIOffsetY);
             }
         }
         else
         {
             // Treat as world-space objects
             sliderArrow.transform.position = rheostatSlider.transform.position + arrowWorldOffset;
         }
     }
    #region Lifecycle
    private void Awake()
    {
        // Start with R=5.0 (center) only on first load
        if (resistanceValue < MIN_RESISTANCE || resistanceValue > MAX_RESISTANCE)
        {
            resistanceValue = 5f;
        }
         UpdateAllVisuals();
         isDragging = false;
        // Position slider at current resistance
        float t = (resistanceValue - MIN_RESISTANCE) / (MAX_RESISTANCE - MIN_RESISTANCE);
        if (rheostatSlider && rheostatStartPoint && rheostatEndPoint)
        {
            rheostatSlider.transform.position = Vector3.Lerp(rheostatStartPoint.position, rheostatEndPoint.position, t);
        }
      //  upda
    }

    // Make 3D key clickable
    // private void Start()
    // {
    //     if (keyModel != null)
    //     {
    //         Collider col = keyModel.GetComponent<Collider>();
    //         if (col == null)
    //             col = keyModel.AddComponent<BoxCollider>();
    //     }
    // }
    #endregion
}