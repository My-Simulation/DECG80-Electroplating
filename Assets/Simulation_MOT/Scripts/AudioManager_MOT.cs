using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager_MOT : MonoBehaviour
{
    public static AudioManager_MOT instance;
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
    public AudioClip[] audioClips_Gujarati;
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
    }
    public void SetAudiosToEnglish()
    {
        for (int i = 0; i < audioClips.Length; i++)
        {
            sounds[i].clip = audioClips[i];
            sounds[i].name = audioClips[i].name;
        }
        foreach (Sound s in sounds)
        {
            s.source.playOnAwake = false;
            s.source.clip = s.clip;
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
    }

    public void SetAudiosToGujarati()
    {
        for (int i = 0; i < audioClips_Gujarati.Length; i++)
        {
            sounds[i].clip = audioClips_Gujarati[i];
            sounds[i].name = audioClips_Gujarati[i].name;
        }
        foreach (Sound s in sounds)
        {
            s.source.playOnAwake = false;
            s.source.clip = s.clip;
        }
        if (lastPlayedAudio != -99)
        {
            Play(lastPlayedAudio);
        }
    }

    private void Start()
    {
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.playOnAwake = false;
            s.source.clip = s.clip;
        }
        SetAudiosToEnglish();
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

    public void Play(int index)
    {
        lastPlayedAudio = index;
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
        // Mute or unmute the AudioSource based on the Toggle's value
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

    //public void IsPlaying(string clipName)
    //{
    //    Sound s = System.Array.Find(sounds, sound => sound.name == clipName);
    //    if (s.source.isPlaying)
    //    {

    //    }
    //}

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
