using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LineRenderer))]
public class Laser : MonoBehaviour
{
    [SerializeField] private Transform mirrorContactPoint;    // The point where the laser hits the mirror
    [SerializeField] private float beamLength = 5f;           // Length of the reflected beam segment
    [SerializeField][Range(-89f, 89f)] private float mirrorTiltAngle = 0f;  // Angle to tilt the mirror (degrees)
    [SerializeField] private float distanceT = 5f;            // Distance from the contact point to the laser
    [SerializeField] private Quadrant laserQuadrant = Quadrant.QuadrantII; // Select the quadrant for laser movement

    public LineRenderer lineRenderer;
    private Vector3 surfaceNormal;
    public Vector3 LeftCenterPos;
    public Vector3 RightCenterPos;

    // Enum to define quadrants in the XZ plane
    public enum Quadrant
    {
        QuadrantI,   // +X, +Z
        QuadrantII,  // -X, +Z
        QuadrantIII, // -X, -Z
        QuadrantIV   // +X, -Z
    }

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 3;  // Laser start, contact point, reflection end
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.02f;
        DisableLaser();
    }

    void Update()
    {
        if (!lineRenderer.enabled)
        {
            return;
        }

        if (mirrorContactPoint == null)
        {
            Debug.LogWarning("Mirror contact point not assigned!");
            return;
        }

        // Make the laser face the contact point
        transform.LookAt(mirrorContactPoint);

        UpdateSurfaceNormal();
        UpdateLaserBeam();
    }

    private void UpdateSurfaceNormal()
    {
        // Determine the base normal based on laser position relative to contact point
        Vector3 baseNormal = (transform.position.x < mirrorContactPoint.position.x) ? Vector3.left : Vector3.right;

        // Tilt the normal around the Y-axis by mirrorTiltAngle
        surfaceNormal = Quaternion.AngleAxis(mirrorTiltAngle, Vector3.up) * baseNormal;
    }

    private void UpdateLaserBeam()
    {
        Vector3 startPosition = transform.position;
        Vector3 contactPosition = mirrorContactPoint.position;

        // Calculate incident direction
        Vector3 incidentDirection = (contactPosition - startPosition).normalized;

        // Calculate reflection direction using the tilted normal
        Vector3 reflectionDirection = Vector3.Reflect(incidentDirection, surfaceNormal.normalized);

        // Calculate the length of the incident ray
        float incidentLength = Vector3.Distance(startPosition, contactPosition);

        // Calculate the reflection end point using the incident length
        Vector3 reflectionEndPoint = contactPosition + reflectionDirection * incidentLength;

        // Set LineRenderer positions
        lineRenderer.SetPosition(0, startPosition);      // Start of incident ray
        lineRenderer.SetPosition(1, contactPosition);    // Contact point (end of incident, start of reflected)
        lineRenderer.SetPosition(2, reflectionEndPoint); // End of reflected ray

        LeftCenterPos = (startPosition + contactPosition) / 1.85f;
        RightCenterPos = (reflectionEndPoint + contactPosition) / 1.85f;

        // Debug rays for visualization
        Debug.DrawRay(startPosition, incidentDirection * incidentLength, Color.red);     // Incident ray
        Debug.DrawRay(contactPosition, surfaceNormal * 2f, Color.yellow);               // Surface normal
        Debug.DrawRay(contactPosition, reflectionDirection * incidentLength, Color.green); // Reflected ray
    }

    // Enable the laser ray
    public void EnableLaser()
    {
        lineRenderer.enabled = true;
    }

    // Disable the laser ray
    public void DisableLaser()
    {
        GetComponent<OnModelClick>().Interactable = false;
        lineRenderer.enabled = false;
    }

    // Public method to adjust mirror tilt at runtime
    public void SetMirrorTiltAngle(float newAngle)
    {
        mirrorTiltAngle = Mathf.Clamp(newAngle, -89f, 89f);
    }

    public Slider Angle;
    public void SetLaserPosition()
    {
        float theta = Angle.value;
        if (theta < 0 || theta > 89)
        {
            Debug.LogWarning("Theta must be between 0 and 89 degrees.");
            return;
        }

        // Convert theta to radians
        float thetaRadians = theta * Mathf.Deg2Rad;

        // Get the contact point position
        Vector3 C = mirrorContactPoint.position;

        // Calculate base position in the XZ plane based on quadrant
        float xOffset, zOffset;
        switch (laserQuadrant)
        {
            case Quadrant.QuadrantI: // +X, +Z
                xOffset = distanceT * Mathf.Cos(thetaRadians);
                zOffset = distanceT * Mathf.Sin(thetaRadians);
                break;
            case Quadrant.QuadrantII: // -X, +Z
                xOffset = -distanceT * Mathf.Cos(thetaRadians);
                zOffset = distanceT * Mathf.Sin(thetaRadians);
                break;
            case Quadrant.QuadrantIII: // -X, -Z
                xOffset = -distanceT * Mathf.Cos(thetaRadians);
                zOffset = -distanceT * Mathf.Sin(thetaRadians);
                break;
            case Quadrant.QuadrantIV: // +X, -Z
                xOffset = distanceT * Mathf.Cos(thetaRadians);
                zOffset = -distanceT * Mathf.Sin(thetaRadians);
                break;
            default:
                xOffset = 0f;
                zOffset = 0f;
                Debug.LogError("Invalid quadrant selected.");
                return;
        }

        // Set the new position
        Vector3 P = new Vector3(
            C.x + xOffset,
            C.y,
            C.z + zOffset
        );

        // Update the laser's position
        transform.position = P;
    }
}