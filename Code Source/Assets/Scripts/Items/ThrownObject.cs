using UnityEngine;

public class ThrownObject : MonoBehaviour
{
    private ThrowableProperties _properties;
    private bool _hasLanded;
    private readonly float _minImpactVelocity = 2f;

    private AudioClip _impactSound;
    private AudioClip _glassBreakSound;
    private string _poolName;

    private float _objectImpactVolume = 1f;
    private float _glassBreakVolume = 1.5f;

    public void Initialize(ThrowableProperties properties, AudioClip impactSound, AudioClip glassBreakSound, string poolName = null)
    {
        _properties = properties;
        _impactSound = impactSound;
        _glassBreakSound = glassBreakSound;
        _poolName = poolName;
        _hasLanded = false;

        LoadVolumeConfig();
    }

    private void LoadVolumeConfig()
    {
        if (GameManager.Instance == null) return;
        var config = GameManager.Instance.gameConfig;
        if (config == null || config.audioVolumes == null) return;

        _objectImpactVolume = config.audioVolumes.objectImpact;
        _glassBreakVolume = config.audioVolumes.glassBreak;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_hasLanded) return;
        if (_properties == null) return;

        float impactVelocity = collision.relativeVelocity.magnitude;
        if (impactVelocity < _minImpactVelocity) return;

        _hasLanded = true;

        Vector3 impactPoint = collision.contacts[0].point;

        EmitImpactNoise(impactPoint);

        PlayImpactSound(impactVelocity, impactPoint);

        if (_properties.BreaksOnImpact)
        {
            BreakObject();
        }
    }

    private void EmitImpactNoise(Vector3 position)
    {
        NoiseSystem.EmitNoise(position, _properties.ImpactNoiseLevel, 25f, LayerMask.GetMask("Wall"));
    }

    private void PlayImpactSound(float impactVelocity, Vector3 position)
    {
        AudioClip clipToPlay = _properties.BreaksOnImpact ? _glassBreakSound : _impactSound;

        if (clipToPlay != null)
        {
            float volume;
            if (_properties.BreaksOnImpact)
                volume = _glassBreakVolume;
            else
                volume = Mathf.Clamp(impactVelocity / 10f, 0.5f, _objectImpactVolume);

            if (AudioSourcePool.Instance != null)
                AudioSourcePool.Instance.PlayAtPoint(clipToPlay, position, volume);
            else
                AudioSource.PlayClipAtPoint(clipToPlay, position, volume);
        }
    }

    private void BreakObject()
    {
        if (!string.IsNullOrEmpty(_poolName) && PoolManager.Instance != null)
        {
            PoolManager.Instance.Return(_poolName, gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
