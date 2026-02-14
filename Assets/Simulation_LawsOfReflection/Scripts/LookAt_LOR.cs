using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LookAt_LOR : MonoBehaviour
{
    public bool isLeft;
    public bool isRight;
    public Laser LaserLight;
    public float Height;
    void Start()
    {
        LookAtCamera();
    }

    void Update()
    {
        LookAtCamera();
    }

    private void LookAtCamera()
    {
        if (Camera.main != null)
        {
            if(isLeft)
            {
                transform.position = LaserLight.LeftCenterPos + Vector3.up * Height;
            }
            else if(isRight)
            {
                transform.position = LaserLight.RightCenterPos + Vector3.up * Height;
            }
            Vector3 direction = transform.localPosition - Camera.main.transform.position;
            transform.rotation = Quaternion.LookRotation(direction);
        }
        else
        {
            Debug.LogWarning("No main camera found in the scene. Please tag a camera as 'MainCamera'.");
        }
    }
}