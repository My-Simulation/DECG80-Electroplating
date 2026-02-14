// using UnityEngine;
// using TMPro;
// using UnityEngine.UI;
// public class VoltmeterDrag : MonoBehaviour
// {
//     public Transform model;          
//     public float minValue = 0f;      
//     public float maxValue = 10f;    
//     public float dragRange = 5f;     
//     public TMP_Text valueTextVolatageInout; 
//      public TMP_Text valueTextVolatageInCalculation;
//     public TMP_Text currentTxt;


//     public  float currentValue = 0f;  
//     private Vector3 initialPosition;
//     private Camera mainCamera;

//     void Start()
//     {
//         // Store the initial position of the model
//         initialPosition = model.position;
//         mainCamera = Camera.main;
//     }

//     void Update()
//     {
//         HandleDrag();
//         UpdateValue();
       
//     }
//     private bool isDragging = false; // Flag to track if dragging is active
//     private Vector3 dragStartMousePosition; // The mouse position when dragging starts
//     private Vector3 dragStartModelPosition; // The model position when dragging starts
//    void HandleDrag()
//     {
//         // Start dragging if the mouse is clicked on the model
//         if (Input.GetMouseButtonDown(0))
//         {
//             Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
//             if (Physics.Raycast(ray, out RaycastHit hit))
//             {
//                 if (hit.transform == model)
//                 {
//                     isDragging = true; // Start dragging
//                     dragStartMousePosition = Input.mousePosition; // Record the initial mouse position
//                     dragStartModelPosition = model.position; // Record the initial model position
//                 }
//             }
//         }

//         // Continue dragging if dragging is active
//         if (isDragging && Input.GetMouseButton(0))
//         {
//             Vector3 currentMousePosition = Input.mousePosition;
//             float deltaX = (currentMousePosition.x - dragStartMousePosition.x) * 0.01f; // Calculate horizontal movement
//             float targetX = Mathf.Clamp(dragStartModelPosition.x + deltaX, initialPosition.x - dragRange, initialPosition.x + dragRange);

//             // Update the model's position based on horizontal movement
//             model.position = new Vector3(targetX, model.position.y, model.position.z);
//         }

//         // Stop dragging when the mouse button is released
//         if (Input.GetMouseButtonUp(0))
//         {
//             isDragging = false;
//         }
//     }

//     void UpdateValue()
//     {
        
//         float normalizedPosition = Mathf.InverseLerp(initialPosition.x - dragRange, initialPosition.x + dragRange, model.position.x);
//         currentValue = Mathf.Lerp(minValue, maxValue, normalizedPosition);

    
//          valueTextVolatageInout.text = currentValue.ToString("F1") + "Ω";
//             valueTextVolatageInCalculation.text = currentValue.ToString("F1");
             

        
//     }
    
// }
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class VoltmeterDrag : MonoBehaviour
{
    public Transform model;          
    public float minValue = 0f;      
    public float maxValue = 10f;    
    public float dragRange = 5f;     
    public TMP_Text valueTextVolatageInout; 
    public TMP_Text valueTextVolatageInCalculation;
    public TMP_Text currentTxt;

    public float currentValue = 0f;  
    private Vector3 initialPosition;
    private Camera mainCamera;
    public bool isDragging = false; // Flag to track if dragging is active
    private Vector3 dragStartMousePosition; // The mouse position when dragging starts
    private Vector3 dragStartModelPosition; // The model position when dragging starts

    public CameraController cameraController; // Reference to your CameraController script

    void Start()
    {
        // Store the initial position of the model
        initialPosition = model.position;
        mainCamera = Camera.main;
    }

    void Update()
    {
        HandleDrag();
         if( FindObjectOfType<WireBallAniimation>().IsKeyOn){
        UpdateValue();
         }
    }

    void HandleDrag()
    {
        // Start dragging if the mouse is clicked on the model
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == model)
                {
                    isDragging = true; // Start dragging
                    dragStartMousePosition = Input.mousePosition; // Record the initial mouse position
                    dragStartModelPosition = model.position; // Record the initial model position

                    // Disable CameraController while dragging
                    if (cameraController != null)
                    {
                        cameraController.enabled = false;
                    }
                }
            }
        }

        // Continue dragging if dragging is active
        if (isDragging && Input.GetMouseButton(0))
        {
            Vector3 currentMousePosition = Input.mousePosition;
            float deltaX = (currentMousePosition.x - dragStartMousePosition.x) * 0.01f; // Calculate horizontal movement
            float targetX = Mathf.Clamp(dragStartModelPosition.x + deltaX, initialPosition.x - dragRange, initialPosition.x + dragRange);

            // Update the model's position based on horizontal movement
            model.position = new Vector3(targetX, model.position.y, model.position.z);
        }

        // Stop dragging when the mouse button is released
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;

            // Re-enable CameraController after dragging
            if (cameraController != null)
            {
                cameraController.enabled = true;
            }
        }
    }

    void UpdateValue()
    {
        float normalizedPosition = Mathf.InverseLerp(initialPosition.x - dragRange, initialPosition.x + dragRange, model.position.x);
        currentValue = Mathf.Lerp(minValue, maxValue, normalizedPosition);

        valueTextVolatageInout.text = currentValue.ToString("F1") + "Ω";
        valueTextVolatageInCalculation.text = currentValue.ToString("F1");
    }
}
