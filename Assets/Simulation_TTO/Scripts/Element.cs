using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Element : MonoBehaviour
{
    public GameObject Light;
    public int AnswerIndex;
    public void TurnOffLight()
    {
        Light.SetActive(false);
    }
    public void TurnOnLight()
    {
        Light.SetActive(true);
    }
}