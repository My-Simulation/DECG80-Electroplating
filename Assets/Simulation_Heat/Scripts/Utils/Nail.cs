using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nail : MonoBehaviour
{
    public Vector3 InitialPosition;
    public Vector3 InitialRotation;
    public Vector3 FinalPosition;
    public Vector3 FinalRotation;
    public float MoveTime;
    public bool isSubactivityNail;

    private void OnEnable()
    {
        InitialiseNail();
    }

    public void InitialiseNail()
    {
        reverseCalled = false;
        if (isSubactivityNail)
        {
            transform.localPosition = FinalPosition;
            transform.localRotation = Quaternion.Euler(FinalRotation);
        }
        else
        {
            transform.localPosition = InitialPosition;
            transform.localRotation = Quaternion.Euler(InitialRotation);
        }
    }

    #region Move Section
    public void Move()
    {
        StartCoroutine(MoveRoutine());
    }

    private IEnumerator MoveRoutine()
    {
        Vector3 startPos = transform.localPosition;
        Quaternion startRot = transform.localRotation;
        float t = 0;

        while (t < MoveTime)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, FinalPosition, t / MoveTime);
            transform.localRotation = Quaternion.Lerp(startRot, Quaternion.Euler(FinalRotation), t / MoveTime);
            yield return null;
        }

        transform.localPosition = FinalPosition;
        transform.localRotation = Quaternion.Euler(FinalRotation);
    }
    #endregion

    #region Reverse Move Section
    bool reverseCalled;
    public void ReverseMove()
    {
        if(!reverseCalled)
        {
            reverseCalled = true;
            StartCoroutine(ReverseMoveRoutine());
        }
    }

    private IEnumerator ReverseMoveRoutine()
    {
        Vector3 startPos = transform.localPosition;
        Quaternion startRot = transform.localRotation;
        float t = 0;
        float reverseMoveTime = MoveTime / 2;
        while (t < reverseMoveTime)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, InitialPosition, t / reverseMoveTime);
            transform.localRotation = Quaternion.Lerp(startRot, Quaternion.Euler(InitialRotation), t / reverseMoveTime);
            yield return null;
        }

        transform.localPosition = InitialPosition;
        transform.localRotation = Quaternion.Euler(InitialRotation);
    }
    #endregion
}
