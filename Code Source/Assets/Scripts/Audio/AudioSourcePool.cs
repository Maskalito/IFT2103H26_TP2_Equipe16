using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourcePool : MonoBehaviour
{
    public static AudioSourcePool Instance { get; private set; }

    [SerializeField] private int poolSize = 10;

    private Queue<AudioSource> _pool = new Queue<AudioSource>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreatePooledAudioSource();
        }
    }

    private AudioSource CreatePooledAudioSource()
    {
        GameObject go = new GameObject($"PooledAudio_{_pool.Count}");
        go.transform.SetParent(transform);

        AudioSource source = go.AddComponent<AudioSource>();
        source.spatialBlend = 1f;
        source.playOnAwake = false;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 1f;
        source.maxDistance = 30f;

        go.SetActive(false);
        _pool.Enqueue(source);

        return source;
    }

    public void PlayAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource source;

        if (_pool.Count > 0)
        {
            source = _pool.Dequeue();
        }
        else
        {
            source = CreatePooledAudioSource();
            source = _pool.Dequeue();
        }

        source.transform.position = position;
        source.clip = clip;
        source.volume = volume;
        source.gameObject.SetActive(true);
        source.Play();

        StartCoroutine(ReturnAfterPlay(source, clip.length + 0.1f));
    }

    private IEnumerator ReturnAfterPlay(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (source != null)
        {
            source.Stop();
            source.clip = null;
            source.gameObject.SetActive(false);
            _pool.Enqueue(source);
        }
    }

    public void StopAll()
    {
        StopAllCoroutines();

        AudioSource[] allSources = GetComponentsInChildren<AudioSource>(true);
        foreach (var source in allSources)
        {
            source.Stop();
            source.clip = null;
            source.gameObject.SetActive(false);

            if (!_pool.Contains(source))
                _pool.Enqueue(source);
        }
    }
}
