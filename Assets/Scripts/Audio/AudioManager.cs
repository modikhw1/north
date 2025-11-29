using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Centralized audio management for music, SFX, and ambient sounds
/// </summary>
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    public static AudioManager Instance => instance;

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.1f, 3f)] public float pitch = 1f;
        public bool loop = false;
        public bool playOnAwake = false;

        [HideInInspector] public AudioSource source;
    }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sound Collections")]
    [SerializeField] private Sound[] musicTracks;
    [SerializeField] private Sound[] soundEffects;
    [SerializeField] private Sound[] ambientSounds;

    [Header("Settings")]
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 1f;
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private float ambientVolume = 1f;
    [SerializeField] private float crossfadeDuration = 1f;

    private Sound currentMusic;
    private Dictionary<string, Sound> soundDictionary = new Dictionary<string, Sound>();

    // Volume parameter names for AudioMixer
    private const string MASTER_VOLUME = "MasterVolume";
    private const string MUSIC_VOLUME = "MusicVolume";
    private const string SFX_VOLUME = "SFXVolume";
    private const string AMBIENT_VOLUME = "AmbientVolume";

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeSounds();
        LoadVolumeSettings();
    }

    private void InitializeSounds()
    {
        // Initialize music
        foreach (Sound s in musicTracks)
        {
            InitializeSound(s, "Music");
        }

        // Initialize SFX
        foreach (Sound s in soundEffects)
        {
            InitializeSound(s, "SFX");
        }

        // Initialize ambient
        foreach (Sound s in ambientSounds)
        {
            InitializeSound(s, "Ambient");
        }
    }

    private void InitializeSound(Sound sound, string category)
    {
        GameObject soundObject = new GameObject($"{category}_{sound.name}");
        soundObject.transform.SetParent(transform);

        sound.source = soundObject.AddComponent<AudioSource>();
        sound.source.clip = sound.clip;
        sound.source.volume = sound.volume;
        sound.source.pitch = sound.pitch;
        sound.source.loop = sound.loop;
        sound.source.playOnAwake = sound.playOnAwake;

        if (sound.playOnAwake)
        {
            sound.source.Play();
        }

        soundDictionary[sound.name] = sound;
    }

    // Music Methods
    public void PlayMusic(string name)
    {
        if (!soundDictionary.TryGetValue(name, out Sound sound))
        {
            Debug.LogWarning($"Music not found: {name}");
            return;
        }

        if (currentMusic != null && currentMusic.source.isPlaying)
        {
            StartCoroutine(CrossfadeMusic(currentMusic, sound));
        }
        else
        {
            sound.source.volume = sound.volume * musicVolume;
            sound.source.Play();
            currentMusic = sound;
        }
    }

    private IEnumerator CrossfadeMusic(Sound from, Sound to)
    {
        float timer = 0f;
        float fromStartVolume = from.source.volume;
        float toTargetVolume = to.volume * musicVolume;

        to.source.volume = 0f;
        to.source.Play();

        while (timer < crossfadeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / crossfadeDuration;

            from.source.volume = Mathf.Lerp(fromStartVolume, 0f, t);
            to.source.volume = Mathf.Lerp(0f, toTargetVolume, t);

            yield return null;
        }

        from.source.Stop();
        from.source.volume = from.volume;
        currentMusic = to;
    }

    public void StopMusic()
    {
        if (currentMusic != null)
        {
            StartCoroutine(FadeOut(currentMusic, crossfadeDuration));
            currentMusic = null;
        }
    }

    private IEnumerator FadeOut(Sound sound, float duration)
    {
        float startVolume = sound.source.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            sound.source.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
            yield return null;
        }

        sound.source.Stop();
        sound.source.volume = sound.volume;
    }

    // SFX Methods
    public void PlaySFX(string name)
    {
        if (!soundDictionary.TryGetValue(name, out Sound sound))
        {
            Debug.LogWarning($"SFX not found: {name}");
            return;
        }

        sound.source.volume = sound.volume * sfxVolume;
        sound.source.PlayOneShot(sound.clip);
    }

    public void PlaySFXAtPosition(string name, Vector3 position)
    {
        if (!soundDictionary.TryGetValue(name, out Sound sound))
        {
            Debug.LogWarning($"SFX not found: {name}");
            return;
        }

        AudioSource.PlayClipAtPoint(sound.clip, position, sound.volume * sfxVolume);
    }

    public void PlayRandomSFX(string[] names)
    {
        if (names.Length == 0) return;

        int randomIndex = Random.Range(0, names.Length);
        PlaySFX(names[randomIndex]);
    }

    // Ambient Methods
    public void PlayAmbient(string name)
    {
        if (!soundDictionary.TryGetValue(name, out Sound sound))
        {
            Debug.LogWarning($"Ambient sound not found: {name}");
            return;
        }

        sound.source.volume = sound.volume * ambientVolume;
        sound.source.loop = true;
        sound.source.Play();
    }

    public void StopAmbient(string name)
    {
        if (soundDictionary.TryGetValue(name, out Sound sound))
        {
            StartCoroutine(FadeOut(sound, 1f));
        }
    }

    // Volume Control
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);

        if (audioMixer != null)
        {
            audioMixer.SetFloat(MASTER_VOLUME, Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        }

        SaveVolumeSettings();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (audioMixer != null)
        {
            audioMixer.SetFloat(MUSIC_VOLUME, Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        }

        if (currentMusic != null)
        {
            currentMusic.source.volume = currentMusic.volume * musicVolume;
        }

        SaveVolumeSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        if (audioMixer != null)
        {
            audioMixer.SetFloat(SFX_VOLUME, Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        }

        SaveVolumeSettings();
    }

    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);

        if (audioMixer != null)
        {
            audioMixer.SetFloat(AMBIENT_VOLUME, Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        }

        SaveVolumeSettings();
    }

    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat("AmbientVolume", ambientVolume);
        PlayerPrefs.Save();
    }

    private void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        ambientVolume = PlayerPrefs.GetFloat("AmbientVolume", 1f);
    }

    // Getters
    public float GetMasterVolume() => masterVolume;
    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;
    public float GetAmbientVolume() => ambientVolume;
}
