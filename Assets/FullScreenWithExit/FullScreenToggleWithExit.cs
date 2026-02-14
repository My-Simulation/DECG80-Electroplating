using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class FullScreenToggleWithExit : MonoBehaviour
{
    private float lastTapTime = 0f;
    private float doubleTapDelay = 0.3f;
    [Header("Top-center drag to show close")]
    public GameObject crossGO;            // assign cross UI GameObject (initially disabled)
    public Button crossButton;            // assign cross button inside crossGO
    public float dragStartRadius = 120f;  // px from center/top to consider start
    public float minDragDistance = 60f;   // px downward to trigger
    public float crossDuration = 5f;      // seconds to auto-hide

    [Tooltip("Horizontal tolerance (pixels) from screen center to detect top-center drag")]
    public float topCenterHorizontalRange = 240f;
    [Tooltip("Vertical tolerance (pixels) from top to detect top-center drag")]
   public float topCenterVerticalRange = 140f;

    private Vector2 dragStartPos;
    private bool potentialTopDrag = false;
    private Coroutine hideCoroutine;

    void Start()
    {
        if (crossGO != null) crossGO.SetActive(false);
    }

    void Update()
    {

        // Mouse double-click (for desktop)
        if (Input.GetMouseButtonDown(0))
        {
            if (Input.touchCount > 1)
                return;

            if (Time.time - lastTapTime < doubleTapDelay)
            {
                ToggleFullScreen();
            }

            lastTapTime = Time.time;
        }
         //HandleMouseDrag();
        //HandleTouchDrag();
        if (!Screen.fullScreen && crossGO != null && crossGO.activeSelf)
        {
            //HideCross();
       }
    }

    void ToggleFullScreen()
    {
        if (!Screen.fullScreen)
        {
            Screen.fullScreen = true;
        }
    }

     private void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragStartPos = Input.mousePosition;
             potentialTopDrag = IsInTopCenter(dragStartPos);
              // Only consider top-center drags while in fullscreen
              potentialTopDrag = Screen.fullScreen && IsInTopCenter(dragStartPos);
        }

        if (Input.GetMouseButton(0) && potentialTopDrag)
        {
            Vector2 curr = (Vector2)Input.mousePosition;
            if ((dragStartPos.y - curr.y) >= minDragDistance)
            {
                potentialTopDrag = false;
                 ShowCross();
                  // Only show when currently in fullscreen
                  if (Screen.fullScreen) ShowCross();
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            potentialTopDrag = false;
        }
    }

    private void HandleTouchDrag()
    {
        if (Input.touchCount == 0) return;

        Touch t = Input.GetTouch(0);
        if (t.phase == TouchPhase.Began)
        {
            dragStartPos = t.position;
             potentialTopDrag = IsInTopCenter(dragStartPos);
              potentialTopDrag = Screen.fullScreen && IsInTopCenter(dragStartPos);
        }
        else if ((t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) && potentialTopDrag)
        {
            if ((dragStartPos.y - t.position.y) >= minDragDistance)
            {
                potentialTopDrag = false;
                 ShowCross();
                  if (Screen.fullScreen) ShowCross();
            }
        }
        else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
        {
            potentialTopDrag = false;
        }
    }

    private bool IsInTopCenter(Vector2 pos)
    {
          float screenW = Screen.width;
          float screenH = Screen.height;
          // Use configurable horizontal and vertical ranges for a wider top-center area
          bool inX = Mathf.Abs(pos.x - (screenW * 0.5f)) <= topCenterHorizontalRange;
          bool inY = pos.y >= (screenH - topCenterVerticalRange);
          return inX && inY;
    }

    private void ShowCross()
    {
         
          // Only show cross while in fullscreen
          if (crossGO == null || !Screen.fullScreen) return;
          crossGO.SetActive(true);
          if (crossButton != null)
          {
              crossButton.onClick.RemoveAllListeners();
              crossButton.onClick.AddListener(OnCrossClicked);
          }
          if (hideCoroutine != null) StopCoroutine(hideCoroutine);
          hideCoroutine = StartCoroutine(HideCrossAfterDelay(crossDuration));
    }

    private IEnumerator HideCrossAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        HideCross();
    }

    private void HideCross()
    {
        if (crossButton != null) crossButton.onClick.RemoveAllListeners();
        if (crossGO != null) crossGO.SetActive(false);
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }
    }

    public void OnCrossClicked()
    {
        // Exit fullscreen and hide cross immediately
        Screen.fullScreen = false;
        HideCross();
    }
}
