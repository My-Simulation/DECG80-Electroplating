////using UnityEngine;
////using System.Collections;
////using UnityEngine.UI;
////public class FullScreenToggleWithExit : MonoBehaviour
////{
////    private float lastTapTime = 0f;
////    private float doubleTapDelay = 0.3f;
////    [Header("Top-center drag to show close")]
////    public GameObject crossGO;            // assign cross UI GameObject (initially disabled)
////    public Button crossButton;            // assign cross button inside crossGO
////    public float dragStartRadius = 120f;  // px from center/top to consider start
////    public float minDragDistance = 60f;   // px downward to trigger
////    public float crossDuration = 5f;      // seconds to auto-hide

////    [Tooltip("Horizontal tolerance (pixels) from screen center to detect top-center drag")]
////    public float topCenterHorizontalRange = 240f;
////    [Tooltip("Vertical tolerance (pixels) from top to detect top-center drag")]
////   public float topCenterVerticalRange = 140f;

////    private Vector2 dragStartPos;
////    private bool potentialTopDrag = false;
////    private Coroutine hideCoroutine;

////    void Start()
////    {
////        if (crossGO != null) crossGO.SetActive(false);
////    }

////    void Update()
////    {

////        // Mouse double-click (for desktop)
////        if (Input.GetMouseButtonDown(0))
////        {
////            if (Input.touchCount > 1)
////                return;

////            if (Time.time - lastTapTime < doubleTapDelay)
////            {
////                ToggleFullScreen();
////            }

////            lastTapTime = Time.time;
////        }
////         //HandleMouseDrag();
////        //HandleTouchDrag();
////        if (!Screen.fullScreen && crossGO != null && crossGO.activeSelf)
////        {
////            //HideCross();
////       }
////    }

////    void ToggleFullScreen()
////    {
////        if (!Screen.fullScreen)
////        {
////            Screen.fullScreen = true;
////        }
////    }

////     private void HandleMouseDrag()
////    {
////        if (Input.GetMouseButtonDown(0))
////        {
////            dragStartPos = Input.mousePosition;
////             potentialTopDrag = IsInTopCenter(dragStartPos);
////              // Only consider top-center drags while in fullscreen
////              potentialTopDrag = Screen.fullScreen && IsInTopCenter(dragStartPos);
////        }

////        if (Input.GetMouseButton(0) && potentialTopDrag)
////        {
////            Vector2 curr = (Vector2)Input.mousePosition;
////            if ((dragStartPos.y - curr.y) >= minDragDistance)
////            {
////                potentialTopDrag = false;
////                 ShowCross();
////                  // Only show when currently in fullscreen
////                  if (Screen.fullScreen) ShowCross();
////            }
////        }

////        if (Input.GetMouseButtonUp(0))
////        {
////            potentialTopDrag = false;
////        }
////    }

////    private void HandleTouchDrag()
////    {
////        if (Input.touchCount == 0) return;

////        Touch t = Input.GetTouch(0);
////        if (t.phase == TouchPhase.Began)
////        {
////            dragStartPos = t.position;
////             potentialTopDrag = IsInTopCenter(dragStartPos);
////              potentialTopDrag = Screen.fullScreen && IsInTopCenter(dragStartPos);
////        }
////        else if ((t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) && potentialTopDrag)
////        {
////            if ((dragStartPos.y - t.position.y) >= minDragDistance)
////            {
////                potentialTopDrag = false;
////                 ShowCross();
////                  if (Screen.fullScreen) ShowCross();
////            }
////        }
////        else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
////        {
////            potentialTopDrag = false;
////        }
////    }

////    private bool IsInTopCenter(Vector2 pos)
////    {
////          float screenW = Screen.width;
////          float screenH = Screen.height;
////          // Use configurable horizontal and vertical ranges for a wider top-center area
////          bool inX = Mathf.Abs(pos.x - (screenW * 0.5f)) <= topCenterHorizontalRange;
////          bool inY = pos.y >= (screenH - topCenterVerticalRange);
////          return inX && inY;
////    }

////    private void ShowCross()
////    {

////          // Only show cross while in fullscreen
////          if (crossGO == null || !Screen.fullScreen) return;
////          crossGO.SetActive(true);
////          if (crossButton != null)
////          {
////              crossButton.onClick.RemoveAllListeners();
////              crossButton.onClick.AddListener(OnCrossClicked);
////          }
////          if (hideCoroutine != null) StopCoroutine(hideCoroutine);
////          hideCoroutine = StartCoroutine(HideCrossAfterDelay(crossDuration));
////    }

////    private IEnumerator HideCrossAfterDelay(float seconds)
////    {
////        yield return new WaitForSeconds(seconds);
////        HideCross();
////    }

////    private void HideCross()
////    {
////        if (crossButton != null) crossButton.onClick.RemoveAllListeners();
////        if (crossGO != null) crossGO.SetActive(false);
////        if (hideCoroutine != null)
////        {
////            StopCoroutine(hideCoroutine);
////            hideCoroutine = null;
////        }
////    }

////    public void OnCrossClicked()
////    {
////        // Exit fullscreen and hide cross immediately
////        Screen.fullScreen = false;
////        HideCross();
////    }
////}
//using UnityEngine;
//using UnityEngine.UI;

//public class FullScreenToggleWithExit : MonoBehaviour
//{
//    [Header("Fullscreen Toggle Button")]
//    public Button toggleButton;
//    public Sprite enterFullscreenSprite;
//    public Sprite exitFullscreenSprite;
//    private Image buttonImage;

//    private float lastTapTime = 0f;
//    private float doubleTapDelay = 0.3f;

//    private bool isFullScreen = false;

//    void Start()
//    {
//        if (toggleButton != null)
//        {
//            buttonImage = toggleButton.GetComponent<Image>();
//            toggleButton.onClick.AddListener(ToggleFullscreen);
//            UpdateButtonSprite(); // Set initial sprite
//        }

//        // Initial state
//        isFullScreen = Screen.fullScreen;
//    }

//    void Update()
//    {
//        // Double Tap - ONLY enters fullscreen (cannot exit)
//        if (Input.GetMouseButtonDown(0))
//        {
//            if (Input.touchCount > 1) return;

//            if (Time.time - lastTapTime < doubleTapDelay)
//            {
//                if (!Screen.fullScreen)
//                {
//                    EnterFullscreen();
//                }
//            }
//            lastTapTime = Time.time;
//        }

//        // Detect external fullscreen change (like ESC key)
//        if (Screen.fullScreen != isFullScreen)
//        {
//            isFullScreen = Screen.fullScreen;
//            UpdateButtonSprite();
//        }
//    }

//    private void ToggleFullscreen()
//    {
//        if (Screen.fullScreen)
//        {
//            ExitFullscreen();
//        }
//        else
//        {
//            EnterFullscreen();
//        }
//    }

//    private void EnterFullscreen()
//    {
//        Screen.fullScreen = true;
//        isFullScreen = true;
//        UpdateButtonSprite();
//    }

//    private void ExitFullscreen()
//    {
//        Screen.fullScreen = false;
//        isFullScreen = false;
//        UpdateButtonSprite();
//    }

//    private void UpdateButtonSprite()
//    {
//        if (buttonImage == null) return;

//        buttonImage.sprite = Screen.fullScreen ? exitFullscreenSprite : enterFullscreenSprite;
//    }
//}
using UnityEngine;
using UnityEngine.UI;

public class FullscreenToggle : MonoBehaviour
{
    [Header("UI Button Settings")]
    public Button fullscreenButton;
    public Sprite fullscreenSprite;    // Sprite when NOT in fullscreen (shows "Enter FS")
    public Sprite exitFullscreenSprite; // Sprite when IN fullscreen (shows "Exit FS")

    private float lastTapTime = 0f;
    private float doubleTapDelay = 0.3f;

    private Image buttonImage;

    void Start()
    {
        if (fullscreenButton != null)
        {
            buttonImage = fullscreenButton.GetComponent<Image>();
            fullscreenButton.onClick.AddListener(ToggleFullscreen);

            // Set initial sprite
            UpdateButtonSprite();
        }
    }

    void Update()
    {
        // Double Tap - Only enters fullscreen (does NOT exit)
        if (Input.GetMouseButtonDown(0))
        {
            if (Input.touchCount > 1) return;

            if (Time.time - lastTapTime < doubleTapDelay)
            {
                if (!Screen.fullScreen)
                {
                    EnterFullscreen();
                }
            }
            lastTapTime = Time.time;
        }

        // Handle ESC key (common way to exit fullscreen on PC)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Screen.fullScreen)
            {
                ExitFullscreen();
            }
        }

        // Optional: Auto update sprite if fullscreen changed externally
        // (e.g. user pressed ESC manually)
        // You can remove this if you don't want constant checking
        //UpdateButtonSprite();
    }

    public void ToggleFullscreen()
    {
        if (Screen.fullScreen)
        {
            ExitFullscreen();
        }
        else
        {
            EnterFullscreen();
        }
    }

    private void EnterFullscreen()
    {
        Screen.fullScreen = true;
        UpdateButtonSprite();
    }

    private void ExitFullscreen()
    {
        Screen.fullScreen = false;
        UpdateButtonSprite();
    }

    private void UpdateButtonSprite()
    {
        if (buttonImage == null) return;

        if (Screen.fullScreen)
        {
            buttonImage.sprite = exitFullscreenSprite;
        }
        else
        {
            buttonImage.sprite = fullscreenSprite;
        }
    }

    // Optional: Public method if you want to call from other scripts
    public bool IsFullscreen()
    {
        return Screen.fullScreen;
    }
}