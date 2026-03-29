using UnityEngine;

public class PlayerAmbientAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambientSourceA;
    [SerializeField] private AudioSource ambientSourceB;

    [Header("Clips")]
    [SerializeField] private AudioClip outsideSound;
    [SerializeField] private AudioClip insideSound;

    [Header("Settings")]
    [SerializeField] private float crossfadeDuration = 1.5f;

    private AudioCrossfader _crossfader;
    private Coroutine _crossfadeCoroutine;

    void Awake()
    {
        if (outsideSound != null) outsideSound.LoadAudioData();
        if (insideSound != null) insideSound.LoadAudioData();
    }

    void Start()
    {
        if (ambientSourceA == null || ambientSourceB == null) return;

        ambientSourceA.spatialBlend = 0f;
        ambientSourceB.spatialBlend = 0f;

        _crossfader = new AudioCrossfader(ambientSourceA, ambientSourceB, crossfadeDuration);
        _crossfader.Initialize(outsideSound);
    }

    public void SetInsideAmbient()
    {
        CrossfadeTo(insideSound);
    }

    public void SetOutsideAmbient()
    {
        CrossfadeTo(outsideSound);
    }

    private void CrossfadeTo(AudioClip newClip)
    {
        if (_crossfader == null) return;

        if (_crossfadeCoroutine != null)
            StopCoroutine(_crossfadeCoroutine);

        _crossfadeCoroutine = StartCoroutine(_crossfader.CrossfadeTo(newClip));
    }
}
