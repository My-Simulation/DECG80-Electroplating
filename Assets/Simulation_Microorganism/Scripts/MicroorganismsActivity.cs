using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicroorganismsActivity : MonoBehaviour
{
    public GameObject[] ObjectsToDisable;
    public GameObject FirstArrow;
    private void OnEnable()
    {
        foreach(var g in ObjectsToDisable)
        {
            g.SetActive(false);
        }
        FirstArrow.SetActive(false);
    }
}
