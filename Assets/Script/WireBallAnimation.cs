using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class WireBallAniimation : MonoBehaviour
{
    public Transform[] balls;          
    public Transform[] pathPoints;      
    public VoltmeterDrag voltmeter;   
    public CellManager CellValue;   
        public float minSpeed = 0.1f;        
    public float maxSpeed = 5f;          
    private float[] ballProgress;   
    public TMP_Text  CurrentAnswerText;    
    public Light targetLight; // The light whose intensity to adjust
    public float minIntensity = 10f; // Minimum light intensity
    public float maxIntensity = 25f; 
    public float minCurrent = 0f; // Minimum current value for light adjustment
    public float maxCurrent = 7.5f;

    void Start()
    {
       
        ballProgress = new float[balls.Length];
        for (int i = 0; i < balls.Length; i++)
        {
            ballProgress[i] = i / (float)balls.Length; 
        }
    }

    void Update()
    {
        UpdateBallPositions();
     AdjustLightIntensity();

    }
    public bool IsKeyOn;
    void UpdateBallPositions()
    {
       
    
        float voltage = voltmeter.currentValue;
        float cell = CellValue.Value;

        if(IsKeyOn){
        CurrentAnswerText.text = (cell / voltage).ToString("F2");
        }
        else{
            CurrentAnswerText.text = 0.ToString();
        }

        
        float speed = Mathf.Lerp(minSpeed, maxSpeed, cell / voltage);

        for (int i = 0; i < balls.Length; i++)
        {
            
            ballProgress[i] += speed * Time.deltaTime;
            if (ballProgress[i] > 1f)
            {
                ballProgress[i] -= 1f; 
            }

           
            balls[i].position = GetPositionOnPath(ballProgress[i]);
        }
    }

    Vector3 GetPositionOnPath(float t)
    {
        // Calculate the position along the path using linear interpolation
        int segmentCount = pathPoints.Length - 1;
        float segmentProgress = t * segmentCount;
        int currentSegment = Mathf.FloorToInt(segmentProgress);
        float localT = segmentProgress - currentSegment;

        // Clamp to ensure valid segment indices
        currentSegment = Mathf.Clamp(currentSegment, 0, segmentCount - 1);

        // Interpolate position between the current and next point
        Vector3 startPoint = pathPoints[currentSegment].position;
        Vector3 endPoint = pathPoints[currentSegment + 1].position;
        return Vector3.Lerp(startPoint, endPoint, localT);
    }
   public  void AdjustLightIntensity()
    {
        if (targetLight == null)
        {
            Debug.LogWarning("Target light is not assigned!");
            return;
        }

        // Parse current value from CurrentAnswerText
        if (float.TryParse(CurrentAnswerText.text, out float currentValue))
        {
            currentValue = Mathf.Clamp(currentValue, minCurrent, maxCurrent); // Clamp current value

            // Map current value to light intensity range
            float normalizedCurrent = Mathf.InverseLerp(minCurrent, maxCurrent, currentValue);
            float newIntensity = Mathf.Lerp(minIntensity, maxIntensity, normalizedCurrent);

            // Update light intensity
            targetLight.intensity = newIntensity;
        }
        else
        {
            Debug.LogWarning("Invalid current value in CurrentAnswerText.");
        }}
}
