using UnityEngine;

public class FootstepAudioHelper
{
    private readonly AudioSource _audioSource;
    private readonly AudioClip[] _clips;
    private float _timer;

    public FootstepAudioHelper(AudioSource audioSource, AudioClip[] clips)
    {
        _audioSource = audioSource;
        _clips = clips;
        _timer = 0f;
    }

    public bool HasClips => _clips != null && _clips.Length > 0;

    public void Update(float deltaTime, bool isMoving, float interval, float volume)
    {
        if (_audioSource == null || !HasClips) return;
        if (!isMoving) return;

        _timer -= deltaTime;
        if (_timer <= 0f)
        {
            _timer = interval;
            PlayRandomFootstep(volume);
        }
    }

    public void UpdateWithSpeedMultiplier(float deltaTime, bool isMoving, float baseInterval, float speedMultiplier, float volume)
    {
        if (_audioSource == null || !HasClips) return;
        if (!isMoving) return;

        _timer -= deltaTime;
        if (_timer <= 0f)
        {
            _timer = baseInterval / speedMultiplier;
            PlayRandomFootstep(volume);
        }
    }

    private void PlayRandomFootstep(float volume)
    {
        int index = Random.Range(0, _clips.Length);
        _audioSource.volume = volume;
        _audioSource.PlayOneShot(_clips[index]);
    }

    public void ResetTimer()
    {
        _timer = 0f;
    }
}
