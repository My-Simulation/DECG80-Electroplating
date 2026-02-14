using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipsManager : MonoBehaviour
{
    public static TipsManager instance;

    public List<Focus_MOT> focusList;
    public Renderer[] sphere;
    public Material startMat;

    private void Awake()
    {
        instance = this;
        focusList.Clear();

    }
    private IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();
        ResetAllLabels();
    }

    public Image[] AllTipsLabelImages;
    public Sprite DefaultSprite;
    public Sprite HighlightSprite;

    public void ResetAllLabels()
    {
        foreach(var i in AllTipsLabelImages)
        {
            if(i.transform.parent.gameObject.activeInHierarchy)
            {
                i.sprite = DefaultSprite;
                if(i.transform.parent.GetComponent<LineRenderer>())
                {
                    i.transform.parent.GetComponent<LineRenderer>().startColor = new Color(0.55f, 0.55f, 0.55f, 0.01f);
                    i.transform.parent.GetComponent<LineRenderer>().endColor = new Color(0.55f, 0.55f, 0.55f, 1f);
                   // i.transform.parent.transform.GetChild(1).GetChild(0).GetComponent<Image>().color = new Color(1, 1, 1, 1);
                }

                foreach(var v in sphere)
                {
                    v.material = startMat;
                }
            }
        }
    }


    public void ResetBool(GameObject obj)
    {
        for (int i = 0; i < focusList.Count; i++)
        {
            if (focusList[i].gameObject.name.Equals(obj.name))
            {
                continue;
            }
            else
            {
                focusList[i].OnReset();
            }
        }
    }

    public void ResetBool()
    {
        for (int i = 0; i < focusList.Count; i++)
        {
            focusList[i].OnReset();
        }
    }

    public void SetThisActive(Image image)
    {
        image.sprite = HighlightSprite;
    }
}