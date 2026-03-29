using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Master Volume")]
    public Slider masterSlider;
    public TMP_Text masterLabel;

    [Header("Music Volume")]
    public Slider musicSlider;
    public TMP_Text musicLabel;

    [Header("SFX Volume")]
    public Slider sfxSlider;
    public TMP_Text sfxLabel;

    private bool _loading;

    private void OnEnable()
    {
        if (AudioManager.Instance == null) return;

        _loading = true;
        masterSlider.value = AudioManager.Instance.MasterVolume;
        musicSlider.value  = AudioManager.Instance.MusicVolume;
        sfxSlider.value    = AudioManager.Instance.SFXVolume;
        UpdateLabels();
        _loading = false;

        masterSlider.onValueChanged.AddListener(OnMasterChanged);
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
    }

    private void OnDisable()
    {
        masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
        musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        sfxSlider.onValueChanged.RemoveListener(OnSFXChanged);
    }

    private void OnMasterChanged(float v)
    {
        if (_loading) return;
        AudioManager.Instance.SetMasterVolume(v);
        if (masterLabel != null) masterLabel.text = $"Master : {Mathf.RoundToInt(v * 100)}%";
    }

    private void OnMusicChanged(float v)
    {
        if (_loading) return;
        AudioManager.Instance.SetMusicVolume(v);
        if (musicLabel != null) musicLabel.text = $"Music : {Mathf.RoundToInt(v * 100)}%";
    }

    private void OnSFXChanged(float v)
    {
        if (_loading) return;
        AudioManager.Instance.SetSFXVolume(v);
        if (sfxLabel != null) sfxLabel.text = $"Sounds : {Mathf.RoundToInt(v * 100)}%";
    }

    private void UpdateLabels()
    {
        if (masterLabel != null) masterLabel.text = $"Master : {Mathf.RoundToInt(masterSlider.value * 100)}%";
        if (musicLabel  != null) musicLabel.text  = $"Music : {Mathf.RoundToInt(musicSlider.value * 100)}%";
        if (sfxLabel    != null) sfxLabel.text    = $"Sounds : {Mathf.RoundToInt(sfxSlider.value * 100)}%";
    }
}
