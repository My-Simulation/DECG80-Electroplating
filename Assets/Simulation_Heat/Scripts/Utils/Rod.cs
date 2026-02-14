using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Rod : MonoBehaviour
{
    public UnityEvent onClickEvent;
    public Vector3 InitialPosition;
    public Vector3 FinalPosition;
    public Material InitialMaterial;
    public Material FinalMaterial;
    public Color FinalMatColor;
    public Color FinalHeatColor;
    public float MoveTime;
    public bool isClicked;
    public bool isSubRod;
    public Coroutine _MoveRoutine;
    public Coroutine _HeatRoutine;
    private void OnEnable()
    {
        GetComponent<MeshRenderer>().material = InitialMaterial;
    }
    private void Awake()
    {
        InitialPosition = transform.localPosition;
    }
    public void MoveToLocation()
    {
        _MoveRoutine = StartCoroutine(MoveNow());
    }

    IEnumerator MoveNow()
    {
        Vector3 startPos = transform.localPosition;
        float t = 0;

        while (t < MoveTime)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, FinalPosition, t / MoveTime);
            yield return null;
        }

        transform.localPosition = FinalPosition; // Ensure exact position
        GetComponent<MeshRenderer>().material = new Material(FinalMaterial);
        FinalMaterial.SetColor("_HeatColor", FinalHeatColor);
        FinalMaterial.SetVector("_HeatDirection", new Vector4(0, 1, 0, 0));
    }

    private void OnMouseDown()
    {
        if(!isClicked && FindObjectOfType<MenuController>().isInPracticeMode && !isSubRod)
        {
            isClicked = true;
            onClickEvent.Invoke();
        }
    }

    #region HeatSection
    public Material heatMaterial;
    public float HeatTravelTime;
    public Nail[] SequentialNails;
    public GameObject ClockNeedle;
    public void HeatTheRod(Action callback = null)
    {
        _HeatRoutine = StartCoroutine(HeatRoutine(callback));
    }
    public float heatCompletion = 0;
    public bool isIronRod;
    IEnumerator HeatRoutine(Action callback = null)
    {
        yield return new WaitForSeconds(2);
        Material newmat = GetComponent<MeshRenderer>().material;
        if(isIronRod)
        {
            newmat.SetColor("_BaseColor", FinalMatColor);
        }
        newmat.SetFloat("_HeatProgress", 1);
        newmat.SetVector("_HeatDirection", new Vector4(0,1,0,0));
        float elapsedTime = 0f;
        while (elapsedTime < 1f)
        {
            Color newColor = Color.Lerp(Color.black, Color.red, elapsedTime / 1f); // Smooth transition
            newmat.SetColor("_HeatColor", newColor);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        newmat.SetColor("_HeatColor", Color.red); // Ensure final value is set
        elapsedTime = 0f;
        while (elapsedTime < HeatTravelTime)
        {
            Quaternion newRotation = Quaternion.Euler(0f, 0f, elapsedTime*6);
            if(ClockNeedle)
            {
                ClockNeedle.transform.localRotation = newRotation;
            }
            float progress = 1f - (elapsedTime / HeatTravelTime); // Reverse normalize
            heatCompletion = progress;
            newmat.SetFloat("_HeatProgress", progress);
            if (progress < 0.45f)
            {
                SequentialNails[4].ReverseMove();
            }
            else if (progress < .53f)
            {
                SequentialNails[3].ReverseMove();
            }
            else if (progress < .60f)
            {
                SequentialNails[2].ReverseMove();
            }
            else if (progress < .70f)
            {
                SequentialNails[1].ReverseMove();
            }
            else if (progress < .80f)
            {
                SequentialNails[0].ReverseMove();
            }
            elapsedTime += Time.deltaTime;

            //Rotate the needle

            yield return null;
        }
        newmat.SetFloat("_HeatProgress", 0f);
        yield return new WaitForSeconds(0.5f);
        if(callback != null)
        {
            callback.Invoke();
        }
    }
    #endregion

    #region Utils
    public void TransferMaterialProperties(Material sourceMat, Material targetMat)
    {
        if (sourceMat == null || targetMat == null)
        {
            Debug.LogError("Source or Target material is null!");
            return;
        }

        // Transfer texture
        Texture mainTexture = sourceMat.GetTexture("_BaseMap");
        if (mainTexture != null)
        {
            targetMat.SetTexture("_BaseTexture", mainTexture);
        }

        // Transfer color
        if (sourceMat.HasProperty("_BaseColor"))
        {
            Color baseColor = sourceMat.GetColor("_BaseColor");
            targetMat.SetColor("_BaseColor", baseColor);
        }
    }
    #endregion
}