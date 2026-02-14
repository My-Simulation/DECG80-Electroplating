using UnityEngine;

public class Mirror : MonoBehaviour
{
    public Camera mainCamera;         // Reference to the main camera
    public Camera reflectionCamera;   // Reference to the reflection camera
    public Transform mirrorSurface;   // The mirror object (e.g., Quad)

    void Update()
    {
        if (mainCamera == null || reflectionCamera == null || mirrorSurface == null)
            return;

        // Calculate the mirror's normal in world space
        Vector3 mirrorNormal = CalculateMirrorNormal();

        // Calculate the reflection camera's position
        Vector3 mainCamPos = mainCamera.transform.position;
        Vector3 mirrorPos = mirrorSurface.position;

        // Reflect the main camera's position across the mirror plane
        Vector3 reflectedPos = mainCamPos + 0.5f * Vector3.Dot(mainCamPos - mirrorPos, mirrorNormal) * mirrorNormal;
        reflectionCamera.transform.position = reflectedPos;

        // Calculate the direction the reflection camera should face
        Vector3 lookDirection = Vector3.Reflect(mainCamera.transform.forward, mirrorNormal);
        reflectionCamera.transform.rotation = Quaternion.LookRotation(lookDirection);

        // Debugging visuals
        Debug.DrawRay(mirrorPos, mirrorNormal * 2f, Color.red);           // Normal direction
        Debug.DrawRay(mainCamPos, mainCamera.transform.forward * 2f, Color.green); // Main camera direction
        Debug.DrawRay(reflectedPos, lookDirection * 2f, Color.blue);      // Reflection camera direction
    }

    private Vector3 CalculateMirrorNormal()
    {
        // For a Quad, default local normal is -Z (-forward) in local space
        Vector3 localNormal = -Vector3.forward;
        Vector3 worldNormal = mirrorSurface.TransformDirection(localNormal);
        return worldNormal.normalized;
    }

    // Optional: Toggle normal direction for testing
    [ContextMenu("Invert Normal")]
    private void InvertNormal()
    {
        Vector3 currentNormal = CalculateMirrorNormal();
        mirrorSurface.rotation = Quaternion.FromToRotation(currentNormal, -currentNormal) * mirrorSurface.rotation;
    }
}