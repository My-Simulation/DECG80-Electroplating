using UnityEngine;

[CreateAssetMenu(fileName = "AngleConfig", menuName = "Yatendra/Angle Config", order = 0)]
public class YatOrbitAngleConfig : ScriptableObject
{
    [Space, SerializeField] private float zoomValue = 4;
    [SerializeField] private float horizontalValue = 0.0f;
    [SerializeField] private float verticalValue = 0.0f;
    [SerializeField] private Vector3 desiredPanValue = Vector3.zero;

    [Space, SerializeField] private float zoomDampening = 4;
    [SerializeField] private float rotationDampening = 1;
    [SerializeField] private float panDampening = 8;

    [Space, SerializeField] private float zoomRate = 5;
    [SerializeField] private float minZoom = 2;
    [SerializeField] private float maxZoom = 10;

    [Space, SerializeField] private bool isUseHorizontalLimit = false;
    [SerializeField] private float minHorizontalValue = -120;
    [SerializeField] private float maxHorizontalValue = 120;

    [Space, SerializeField] private bool useVLimit = true;
    [SerializeField] private float minVerticalValue = -50;
    [SerializeField] private float maxVerticalValue = 50;


    public float ZoomValue { get => zoomValue; set => zoomValue = value; }
    public float HorizontalValue { get => horizontalValue; set => horizontalValue = value; }
    public float VerticalValue { get => verticalValue; set => verticalValue = value; }

    public bool IsUseHorizontalLimit { get => isUseHorizontalLimit; set => isUseHorizontalLimit = value; }
    public float MinHorizontalValue { get => minHorizontalValue; set => minHorizontalValue = value; }
    public float MaxHorizontalValue { get => maxHorizontalValue; set => maxHorizontalValue = value; }
    public bool UseVLimit { get => useVLimit; set => useVLimit = value; }
    public float MinVerticalValue { get => minVerticalValue; set => minVerticalValue = value; }
    public float MaxVerticalValue { get => maxVerticalValue; set => maxVerticalValue = value; }
    public float MinZoom { get => minZoom; set => minZoom = value; }
    public float MaxZoom { get => maxZoom; set => maxZoom = value; }
    public Vector3 DesiredPanValue { get => desiredPanValue; set => desiredPanValue = value; }

    public float ZoomDampening { get => zoomDampening; set => zoomDampening = value; }
    public float RotationDampening { get => rotationDampening; set => rotationDampening = value; }
    public float PanDampening { get => panDampening; set => panDampening = value; }
    public float ZoomRate { get => zoomRate; set => zoomRate = value; }
}

