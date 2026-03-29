using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicSourceController : MonoBehaviour
{
    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (AudioManager.Instance != null)
            _source.volume = AudioManager.Instance.MusicVolume;

        AudioManager.OnMusicVolumeChanged += OnMusicVolumeChanged;
    }

    private void OnDestroy()
    {
        AudioManager.OnMusicVolumeChanged -= OnMusicVolumeChanged;
    }

    private void OnMusicVolumeChanged(float volume)
    {
        _source.volume = volume;
    }
}
