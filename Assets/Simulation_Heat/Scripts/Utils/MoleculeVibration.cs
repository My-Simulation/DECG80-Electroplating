using UnityEngine;
using System.Collections;

public class MoleculeVibration : MonoBehaviour
{
    public float vibrationIntensity = 0.1f; // Adjust how much the spheres vibrate
    public float vibrationSpeed = 5f; // Adjust how fast the vibration happens
    public bool vibrateOnAxis = false; // Toggle between full vibration and axis-based vibration
    public Vector3 vibrationAxis = Vector3.up; // Axis along which vibration occurs if vibrateOnAxis is true
    public float completionPercentage = 0f; // Progress from 0 to 1 (0% to 100%)
    public Material redMaterial; // Material for completed spheres
    public Material whiteMaterial; // Material for pending spheres
    public bool startFromLeft = true; // Toggle which side is the starting point

    private Vector3[] initialPositions;
    private Transform[] spheres;
    [SerializeField] Rod hotRod;

    void OnEnable()
    {
        int childCount = transform.childCount;
        spheres = new Transform[childCount];
        initialPositions = new Vector3[childCount];

        for (int i = 0; i < childCount; i++)
        {
            spheres[i] = transform.GetChild(i);
            initialPositions[i] = spheres[i].localPosition;
        }
        Vibrate();
    }

    public void Vibrate()
    {
        StopAllCoroutines();
        StartCoroutine(VibrationRoutine());
    }

    private IEnumerator VibrationRoutine()
    {
        while (true)
        {
            completionPercentage = hotRod.heatCompletion;
            float totalSpheres = spheres.Length;
            float completedSpheres = completionPercentage * totalSpheres;

            for (int i = 0; i < spheres.Length; i++)
            {
                Vector3 randomOffset;
                if (vibrateOnAxis)
                {
                    randomOffset = vibrationAxis.normalized * Random.Range(-vibrationIntensity, vibrationIntensity);
                }
                else
                {
                    randomOffset = new Vector3(
                        Random.Range(-vibrationIntensity, vibrationIntensity),
                        Random.Range(-vibrationIntensity, vibrationIntensity),
                        Random.Range(-vibrationIntensity, vibrationIntensity)
                    );
                }
                spheres[i].localPosition = Vector3.Lerp(spheres[i].localPosition, initialPositions[i] + randomOffset, Time.deltaTime * vibrationSpeed);

                // Determine material based on completion percentage
                bool isCompleted = startFromLeft ? i < completedSpheres : (spheres.Length - i) < completedSpheres;
                spheres[i].GetComponent<Renderer>().material = isCompleted ? redMaterial : whiteMaterial;
            }
            yield return null;
        }
    }
}
