using System.Collections;
using UnityEngine;

public class AudioCrossfader
{
    private readonly AudioSource _sourceA;
    private readonly AudioSource _sourceB;
    private readonly float _duration;
    private AudioSource _currentSource;

    public AudioSource CurrentSource => _currentSource;

    public AudioCrossfader(AudioSource sourceA, AudioSource sourceB, float crossfadeDuration)
    {
        _sourceA = sourceA;
        _sourceB = sourceB;
        _duration = crossfadeDuration;
        _currentSource = _sourceA;
    }

    public void Initialize(AudioClip initialClip)
    {
        if (_sourceA == null || _sourceB == null) return;

        _sourceA.loop = true;
        _sourceB.loop = true;

        _sourceA.clip = initialClip;
        _sourceA.volume = 1f;
        _sourceA.Play();

        _sourceB.volume = 0f;
        _currentSource = _sourceA;
    }

    public IEnumerator CrossfadeTo(AudioClip newClip)
    {
        if (_sourceA == null || _sourceB == null) yield break;

        AudioSource fadeOutSource = _currentSource;
        AudioSource fadeInSource = (_currentSource == _sourceA) ? _sourceB : _sourceA;

        fadeInSource.clip = newClip;
        fadeInSource.volume = 0f;
        fadeInSource.Play();

        float elapsed = 0f;
        float startVolume = fadeOutSource.volume;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _duration;

            fadeOutSource.volume = Mathf.Lerp(startVolume, 0f, t);
            fadeInSource.volume = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        fadeOutSource.Stop();
        fadeOutSource.volume = 0f;
        fadeInSource.volume = 1f;

        _currentSource = fadeInSource;
    }
}
