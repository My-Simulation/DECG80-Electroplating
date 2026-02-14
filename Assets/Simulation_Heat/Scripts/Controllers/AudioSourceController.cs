using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class AudioSourceController : MonoBehaviour
{
    [HideInInspector] public AudioSource audioSource;
    [SerializeField] private TextMeshProUGUI currentTimeText;
    [SerializeField] public TextMeshProUGUI totalTimeText;
    [SerializeField] private Slider progressSlider;

    private bool isDraggingSlider = false;
    private bool wasPlayingBeforeDrag = false; // Track if audio was playing before dragging

    private void OnEnable()
    {
        if (AudioManager.instance != null)
        {
            audioSource = AudioManager.instance.activeAudioSource;
        }
        UpdateTotalTimeText();
    }

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            Debug.LogWarning("Start: No AudioSource from AudioManager, local: " + (audioSource != null ? audioSource.name : "null"));
        }

        if (progressSlider == null || currentTimeText == null || totalTimeText == null)
        {
            Debug.LogError("Start: Missing UI component!");
            return;
        }

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 100f;
        progressSlider.value = 0f;
        progressSlider.interactable = true;

        progressSlider.onValueChanged.RemoveAllListeners();
        progressSlider.onValueChanged.AddListener(OnSliderValueChanged);

        UpdateTotalTimeText();
    }

    void Update()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            if (AudioManager.instance != null && audioSource == null)
            {
                audioSource = AudioManager.instance.activeAudioSource;
                UpdateTotalTimeText();
            }
            return;
        }

        if (!isDraggingSlider)
        {
            UpdateProgressUI();
        }
    }

    private void UpdateProgressUI()
    {
        float currentTime = audioSource.time;
        float totalTime = audioSource.clip.length;

        currentTimeText.text = FormatTime(currentTime);
        float progress = (currentTime / totalTime) * 100f;
        progressSlider.value = Mathf.Clamp(progress, 0f, 100f);
    }

    private void UpdateTotalTimeText()
    {
        if (AudioManager.instance && AudioManager.instance.lastPlayedAudio == -99)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
            return;
        }
        if (AudioManager_AMD.instance && AudioManager_AMD.instance.lastPlayedAudio == -99)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
            return;
        }
        if (AudioManager_SUM.instance && AudioManager_SUM.instance.lastPlayedAudio == -99)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
            return;
        }
        if (AudioManager_MOT.instance && AudioManager_MOT.instance.lastPlayedAudio == -99)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
            return;
        }
        if (audioSource == null || audioSource.clip == null)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
        }
        else
        {
            totalTimeText.text = FormatTime(audioSource.clip.length);
        }
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    float newestTime = 0;
    public void OnSliderValueChanged(float value)
    {
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogWarning("Slider changed, but AudioSource or clip is null!");
            return;
        }

        float totalTime = audioSource.clip.length;
        float newTime = Mathf.Clamp((value / 100f) * totalTime, 0f, totalTime);
        newestTime = newTime;
        currentTimeText.text = FormatTime(newTime);

    }

    public void OnSliderDragStart()
    {
        if (audioSource == null || audioSource.clip == null ) return;
        if (AudioManager.instance && AudioManager.instance.lastPlayedAudio == -99)
        {
            return;
        }
        if (AudioManager_AMD.instance && AudioManager_AMD.instance.lastPlayedAudio == -99)
        {
            return;
        }
        if (AudioManager_SUM.instance && AudioManager_SUM.instance.lastPlayedAudio == -99)
        {
            return;
        }
        if (AudioManager_MOT.instance && AudioManager_MOT.instance.lastPlayedAudio == -99)
        {
            return;
        }
        isDraggingSlider = true;
        wasPlayingBeforeDrag = audioSource.isPlaying; // Store the playing state
        if (wasPlayingBeforeDrag)
        {
            audioSource.Stop(); // Stop the audio immediately
        }
    }

    public void OnSliderDragEnd()
    {
        if (audioSource == null || audioSource.clip == null ) return;

        if(SceneManager.GetActiveScene().name == "Simulation_SUM")
        {
            if (AudioManager_SUM.instance.lastPlayedAudio == -99)
            {
                audioSource.time = 0;
                UpdateProgressUI();
                return;
            }
        }
        else if (SceneManager.GetActiveScene().name == "Simulation_MOT")
        {
            if (AudioManager_MOT.instance.lastPlayedAudio == -99)
            {
                audioSource.time = 0;
                UpdateProgressUI();
                return;
            }
        }
        else if (SceneManager.GetActiveScene().name == "Simulation_AMD")
        {
            if (AudioManager_AMD.instance.lastPlayedAudio == -99)
            {
                audioSource.time = 0;
                UpdateProgressUI();
                return;
            }
        }
        else
        {
            if (AudioManager.instance.lastPlayedAudio == -99)
            {
                audioSource.time = 0;
                UpdateProgressUI();
                return;
            }
        }

        isDraggingSlider = false;
        audioSource.Play();
        audioSource.time = newestTime;
        UpdateProgressUI();
    }

    void OnDestroy()
    {
        if (progressSlider != null)
        {
            progressSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}