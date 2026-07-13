using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager_AMD : MonoBehaviour
{
    public static AudioManager_AMD instance;
    [HideInInspector] public AudioSource activeAudioSource;
    public AudioSourceController controller;

    public bool isPlayingSound;

    public float bgMusicMinVolume, bgMusicMaxVolume;

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [HideInInspector]
        public AudioSource source;
    }
    [Header("English")]
    public Sound[] sounds;
    public AudioClip[] audioClips;

    [Header("Gujarati")]
    public AudioClip[] audioClips_Gujarati;

    [Header("Hindi")]
    public AudioClip[] audioClips_Hindi;

    [Header("Marathi")]
    public AudioClip[] audioClips_Marathi;

    [Header("Telugu")]
    public AudioClip[] audioClips_Telugu;

    public int lastPlayedAudio = -99;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        CreateAudioSources();
    }

    private void CreateAudioSources()
    {
        if (sounds == null) return;
        foreach (Sound s in sounds)
        {
            if (s.source == null)
            {
                s.source = gameObject.AddComponent<AudioSource>();
                s.source.playOnAwake = false;
                s.source.clip = s.clip;
            }
        }
    }
    public void SetAudiosToEnglish()
    {
        CreateAudioSources();
        if (audioClips == null || audioClips.Length == 0) return;

        for (int i = 0; i < audioClips.Length && i < sounds.Length; i++)
        {
            sounds[i].clip = audioClips[i];
            sounds[i].name = audioClips[i].name;
        }
        foreach (Sound s in sounds)
        {
            if (s != null && s.source != null)
            {
                s.source.playOnAwake = false;
                s.source.clip = s.clip;
            }
        }
        if (lastPlayedAudio != -99)
        {
            Play(lastPlayedAudio);
        }
    }
    public void StopAudioToBePlayedFromLanguageChange()
    {
        if (lastPlayedAudio != -99)
        {
            Sound s = sounds[lastPlayedAudio];
            s.source.Stop();
        }
        lastPlayedAudio = -99;
        audioIndex = -99;
    }
    public void StopAudioToBePlayedFromLanguageChange1()
    {
        if (lastPlayedAudio != -99)
        {
            //   Sound s = sounds[lastPlayedAudio];
            //s.source.Stop();
        }
        //  lastPlayedAudio = -99;
        //    audioIndex = -99;
    }
    public bool IsStopAudio;
    public void SetAudiosToGujarati()
    {
        CreateAudioSources();
        if (audioClips_Gujarati == null || audioClips_Gujarati.Length == 0)
        {
            Debug.LogWarning("Gujarati audio clips not assigned, falling back to English");
            SetAudiosToEnglish();
            return;
        }
        for (int i = 0; i < audioClips_Gujarati.Length && i < sounds.Length; i++)
        {
            sounds[i].clip = audioClips_Gujarati[i];
            sounds[i].name = audioClips_Gujarati[i].name;
        }
        foreach (Sound s in sounds)
        {
            if (s != null && s.source != null)
            {
                s.source.playOnAwake = false;
                s.source.clip = s.clip;
            }
        }
        if (lastPlayedAudio != -99)
        {
            Play(lastPlayedAudio);
        }
    }

    public void SetAudiosToHindi()
    {
        CreateAudioSources();
        if (audioClips_Hindi == null || audioClips_Hindi.Length == 0)
        {
            Debug.LogWarning("Hindi audio clips not assigned, falling back to English");
            SetAudiosToEnglish();
            return;
        }
        for (int i = 0; i < audioClips_Hindi.Length && i < sounds.Length; i++)
        {
            sounds[i].clip = audioClips_Hindi[i];
            sounds[i].name = audioClips_Hindi[i].name;
        }
        foreach (Sound s in sounds)
        {
            if (s != null && s.source != null)
            {
                s.source.playOnAwake = false;
                s.source.clip = s.clip;
            }
        }
        if (lastPlayedAudio != -99)
        {
            Play(lastPlayedAudio);
        }
    }

    public void SetAudiosToMarathi()
    {
        CreateAudioSources();
        if (audioClips_Marathi == null || audioClips_Marathi.Length == 0)
        {
            Debug.LogWarning("Marathi audio clips not assigned, falling back to English");
            SetAudiosToEnglish();
            return;
        }
        for (int i = 0; i < audioClips_Marathi.Length && i < sounds.Length; i++)
        {
            sounds[i].clip = audioClips_Marathi[i];
            sounds[i].name = audioClips_Marathi[i].name;
        }
        foreach (Sound s in sounds)
        {
            if (s != null && s.source != null)
            {
                s.source.playOnAwake = false;
                s.source.clip = s.clip;
            }
        }
        if (lastPlayedAudio != -99)
        {
            Play(lastPlayedAudio);
        }
    }

    public void SetAudiosToTelugu()
    {
        CreateAudioSources();
        if (audioClips_Telugu == null || audioClips_Telugu.Length == 0)
        {
            Debug.LogWarning("Telugu audio clips not assigned, falling back to English");
            SetAudiosToEnglish();
            return;
        }
        for (int i = 0; i < audioClips_Telugu.Length && i < sounds.Length; i++)
        {
            sounds[i].clip = audioClips_Telugu[i];
            sounds[i].name = audioClips_Telugu[i].name;
        }
        foreach (Sound s in sounds)
        {
            if (s != null && s.source != null)
            {
                s.source.playOnAwake = false;
                s.source.clip = s.clip;
            }
        }
        if (lastPlayedAudio != -99)
        {
            Play(lastPlayedAudio);
        }
    }

    private void Start()
    {
        CreateAudioSources();
        // Removed SetAudiosToEnglish() from here as it overrides the language from URL parameters.
        // LocalizationManager will handle setting the correct language in its own Start().
    }

    public void Mute()
    {
        foreach (var s in sounds)
        {
            s.source.volume = 0;
        }
    }
    public void Unmute()
    {
        foreach (var s in sounds)
        {
            s.source.volume = 1;
        }
    }
    public int audioIndex = 0;
    public void Play(int index)
    {
        lastPlayedAudio = index;
        audioIndex = index;
        if (index < sounds.Length)
        {
            Sound s = sounds[index];
            if (s == null)
            {
                Debug.LogWarning("Sound: " + name + " not found!");
                return;
            }
            if (s.source != null)
            {
                foreach (var _s in sounds)
                {
                    _s.source.Stop();
                }
                s.source.Play();
                activeAudioSource = s.source;
                controller.audioSource = s.source;
            }
        }
    }

    public void Stop(string name)
    {
        Sound s = System.Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }

        s.source.Stop();
    }

    public void SetVolume(string name, float volume)
    {
        Sound s = System.Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }
        s.source.volume = volume;
    }
    public void SetVolumeWhole(float volume)
    {
        foreach (var s in sounds)
        {
            s.source.volume = volume;
        }
    }

    public void ChangeBGMusicVolume(float volume)
    {
        Sound s = System.Array.Find(sounds, sound => sound.name == "BGMusic");
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }
        s.source.volume = volume;
    }

    private IEnumerator FadeOutCoroutine(Sound sound, float duration)
    {
        float startVolume = sound.source.volume;

        while (sound.source.volume > 0)
        {
            sound.source.volume -= startVolume * Time.deltaTime / duration;
            yield return null;
        }

        sound.source.Stop();
        sound.source.volume = startVolume;
    }

    public void ToggleSound(Toggle change)
    {
        change.transform.GetChild(0).gameObject.SetActive(!change.transform.GetChild(0).gameObject.activeSelf);
        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audioSource in allAudioSources)
        {
            audioSource.mute = !change.isOn;
        }
    }
    public void ToggleSoundForAndroid(bool isOn)
    {
        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audioSource in allAudioSources)
        {
            audioSource.mute = !isOn;
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
