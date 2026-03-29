using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public static event Action<float> OnMusicVolumeChanged;
    public static event Action<float> OnSFXVolumeChanged;

    private const string KEY_MASTER = "Audio_Master";
    private const string KEY_MUSIC = "Audio_Music";
    private const string KEY_SFX = "Audio_SFX";

    private float _masterVolume = 1f;
    private float _musicVolume = 1f;
    private float _sfxVolume = 1f;

    public float MasterVolume => _masterVolume;
    public float MusicVolume => _musicVolume;
    public float SFXVolume => _sfxVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _masterVolume = PlayerPrefs.GetFloat(KEY_MASTER, 1f);
        _musicVolume = PlayerPrefs.GetFloat(KEY_MUSIC,  1f);
        _sfxVolume = PlayerPrefs.GetFloat(KEY_SFX,    1f);

        AudioListener.volume = _masterVolume;
    }

    public void SetMasterVolume(float value)
    {
        _masterVolume = Mathf.Clamp01(value);
        AudioListener.volume = _masterVolume;
        PlayerPrefs.SetFloat(KEY_MASTER, _masterVolume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float value)
    {
        _musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KEY_MUSIC, _musicVolume);
        PlayerPrefs.Save();
        OnMusicVolumeChanged?.Invoke(_musicVolume);
    }

    public void SetSFXVolume(float value)
    {
        _sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(KEY_SFX, _sfxVolume);
        PlayerPrefs.Save();
        OnSFXVolumeChanged?.Invoke(_sfxVolume);
    }
}
