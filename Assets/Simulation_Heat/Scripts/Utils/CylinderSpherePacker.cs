using System.Collections.Generic;
using UnityEngine;

public class CylinderSpherePacker : MonoBehaviour
{
    public float cylinderLength = 10f;
    public float cylinderRadius = 2f;
    public float sphereRadius = 0.2f;
    public float tightness = 1.0f; // 1.0 for tight packing, lower values for looser packing
    public PackingType packingType = PackingType.HCP;
    public Axis alignmentAxis = Axis.X;

    public enum PackingType { HCP, SimpleGrid }
    public enum Axis { X, Y, Z }

    private List<GameObject> spheres = new List<GameObject>();

    void Start()
    {
        CreateMoleculeStructure();
    }

    void CreateMoleculeStructure()
    {
        ClearExistingSpheres();
        float spacing = sphereRadius * 2 * tightness;
        int layers = Mathf.FloorToInt(cylinderLength / spacing);
        int rings = Mathf.FloorToInt(cylinderRadius / spacing);

        for (int h = 0; h < layers; h++)
        {
            float length = -cylinderLength / 2 + h * spacing;
            for (int r = 0; r <= rings; r++)
            {
                float ringRadius = r * spacing;
                int pointsInRing = Mathf.Max(1, Mathf.FloorToInt(2 * Mathf.PI * ringRadius / spacing));

                for (int i = 0; i < pointsInRing; i++)
                {
                    float angle = i * (360f / pointsInRing);
                    float a = ringRadius * Mathf.Cos(angle * Mathf.Deg2Rad);
                    float b = ringRadius * Mathf.Sin(angle * Mathf.Deg2Rad);

                    Vector3 position = GetPosition(length, a, b) + transform.position;
                    CreateSphere(position);
                }
            }
        }
    }

    Vector3 GetPosition(float length, float a, float b)
    {
        switch (alignmentAxis)
        {
            case Axis.Y:
                return new Vector3(a, length, b);
            case Axis.Z:
                return new Vector3(a, b, length);
            default:
                return new Vector3(length, a, b);
        }
    }

    void CreateSphere(Vector3 position)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;
        sphere.transform.localScale = Vector3.one * sphereRadius * 2;
        sphere.transform.parent = transform;
        //Destroy(sphere.GetComponent<Collider>()); // Remove collider to reduce performance burden
        spheres.Add(sphere);
    }

    void ClearExistingSpheres()
    {
        foreach (var sphere in spheres)
        {
            Destroy(sphere);
        }
        spheres.Clear();
    }
}