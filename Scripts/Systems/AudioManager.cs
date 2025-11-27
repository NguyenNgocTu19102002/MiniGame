using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// AudioManager - Quản lý âm thanh trong game
/// Hỗ trợ nhạc nền, hiệu ứng âm thanh, và ambient sound
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;      // Nhạc nền
    public AudioSource sfxSource;        // Hiệu ứng âm thanh
    public AudioSource ambientSource;    // Âm thanh môi trường

    [Header("Audio Clips")]
    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;
    public AudioClip cutsceneMusic;
    
    [Header("Sound Effects")]
    public AudioClip buttonClick;
    public AudioClip dialogueOpen;
    public AudioClip dialogueNext;
    public AudioClip footstep;
    public AudioClip miracle; // Âm thanh phép lạ

    [Header("Settings")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 0.7f;
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 1f)] public float ambientVolume = 0.5f;
    public float musicFadeDuration = 1f;

    private Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadVolumeSettings();
    }

    /// <summary>
    /// Khởi tạo các AudioSource nếu chưa có
    /// </summary>
    private void InitializeAudioSources()
    {
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.parent = transform;
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.parent = transform;
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (ambientSource == null)
        {
            GameObject ambientObj = new GameObject("AmbientSource");
            ambientObj.transform.parent = transform;
            ambientSource = ambientObj.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;
        }
    }

    /// <summary>
    /// Phát nhạc nền
    /// </summary>
    public void PlayMusic(AudioClip clip, bool fade = true)
    {
        if (clip == null) return;

        if (fade && musicSource.isPlaying)
        {
            StartCoroutine(FadeMusic(clip));
        }
        else
        {
            musicSource.clip = clip;
            musicSource.volume = musicVolume * masterVolume;
            musicSource.Play();
        }
    }

    /// <summary>
    /// Fade chuyển nhạc
    /// </summary>
    private System.Collections.IEnumerator FadeMusic(AudioClip newClip)
    {
        float startVolume = musicSource.volume;

        // Fade out
        while (musicSource.volume > 0)
        {
            musicSource.volume -= startVolume * Time.deltaTime / musicFadeDuration;
            yield return null;
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.Play();

        // Fade in
        while (musicSource.volume < musicVolume * masterVolume)
        {
            musicSource.volume += startVolume * Time.deltaTime / musicFadeDuration;
            yield return null;
        }

        musicSource.volume = musicVolume * masterVolume;
    }

    /// <summary>
    /// Dừng nhạc
    /// </summary>
    public void StopMusic(bool fade = true)
    {
        if (fade)
        {
            StartCoroutine(FadeMusicOut());
        }
        else
        {
            musicSource.Stop();
        }
    }

    private System.Collections.IEnumerator FadeMusicOut()
    {
        float startVolume = musicSource.volume;

        while (musicSource.volume > 0)
        {
            musicSource.volume -= startVolume * Time.deltaTime / musicFadeDuration;
            yield return null;
        }

        musicSource.Stop();
        musicSource.volume = startVolume;
    }

    /// <summary>
    /// Phát hiệu ứng âm thanh
    /// </summary>
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume * masterVolume);
    }

    /// <summary>
    /// Phát SFX theo tên (cần cache trước)
    /// </summary>
    public void PlaySFX(string clipName)
    {
        if (clipCache.ContainsKey(clipName))
        {
            PlaySFX(clipCache[clipName]);
        }
    }

    /// <summary>
    /// Phát âm thanh button click
    /// </summary>
    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }

    /// <summary>
    /// Phát âm thanh môi trường
    /// </summary>
    public void PlayAmbient(AudioClip clip)
    {
        if (clip == null) return;
        ambientSource.clip = clip;
        ambientSource.volume = ambientVolume * masterVolume;
        ambientSource.Play();
    }

    /// <summary>
    /// Dừng âm thanh môi trường
    /// </summary>
    public void StopAmbient()
    {
        ambientSource.Stop();
    }

    /// <summary>
    /// Cập nhật volume
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
        SaveVolumeSettings();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume * masterVolume;
        SaveVolumeSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SaveVolumeSettings();
    }

    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        ambientSource.volume = ambientVolume * masterVolume;
        SaveVolumeSettings();
    }

    private void UpdateAllVolumes()
    {
        musicSource.volume = musicVolume * masterVolume;
        ambientSource.volume = ambientVolume * masterVolume;
    }

    /// <summary>
    /// Lưu cài đặt âm lượng
    /// </summary>
    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat("AmbientVolume", ambientVolume);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Load cài đặt âm lượng
    /// </summary>
    private void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        ambientVolume = PlayerPrefs.GetFloat("AmbientVolume", 0.5f);
        UpdateAllVolumes();
    }

    /// <summary>
    /// Cache audio clip để sử dụng sau
    /// </summary>
    public void CacheClip(string name, AudioClip clip)
    {
        if (!clipCache.ContainsKey(name))
        {
            clipCache.Add(name, clip);
        }
    }
}

