using UnityEngine;

public class Sun : MonoBehaviour
{
    public Transform target;
    public int numberOfRays = 10;
    public float spread = 1f;
    public float rayLength = 100f;
    public float animationSpeed = 1f;
    public float staggerOffset = 0.1f;

    private LineRenderer[] lineRenderers;
    private Vector2[] offsets;
    private float[] phaseOffsets;
    public Color RayColor_Start;
    public Color RayColor_End;
    public GameObject Rays;

    bool isInitialised;
    public void StartSun()
    {
        Rays.SetActive(true);
    }
}