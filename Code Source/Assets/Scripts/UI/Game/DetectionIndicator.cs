using System;
using UnityEngine;
using UnityEngine.UI;

public class DetectionIndicator : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image eyeIcon;

    [Header("Settings")]
    [SerializeField] private float fadeSpeed = 5f;

    [Header("Player Reference")]
    [SerializeField] private Transform playerTransform;

    private float _current;
    private float _target;
    private bool _detected;

    private const float MaxAlpha = 100f / 255f;

    public float Level => _current;
    public bool IsDetected => _detected;

    public event Action OnDetected;
    public event Action OnCleared;

    void Start()
    {
        if (eyeIcon == null)
            eyeIcon = GetComponentInChildren<Image>();

        if (eyeIcon) eyeIcon.color = new Color(1f, 1f, 1f, 0f);

        if (playerTransform == null)
        {
            var playerSystem = GetComponentInParent<PlayerSystem>();
            if (playerSystem != null)
                playerTransform = playerSystem.transform;
        }
    }

    void Update()
    {
        CheckDetectionFromGuards();

        _current = Mathf.MoveTowards(_current, _target, fadeSpeed * Time.deltaTime);

        if (_current >= 1f && !_detected)
        {
            _detected = true;
            OnDetected?.Invoke();
        }
        else if (_current < 0.01f && _detected)
        {
            _detected = false;
            OnCleared?.Invoke();
        }

        UpdateVisuals();
    }

    private void CheckDetectionFromGuards()
    {
        if (playerTransform == null || NightGuardManager.Instance == null)
        {
            _target = 0f;
            return;
        }

        float maxDetection = 0f;
        foreach (var guard in NightGuardManager.Instance.nightGuards)
        {
            if (guard != null && guard.isActive && guard.VisiblePlayer == playerTransform)
            {
                maxDetection = Mathf.Max(maxDetection, guard.DetectionProgress);
            }
        }

        _target = maxDetection;
    }

    public void SetLevel(float level) => _target = Mathf.Clamp01(level);
    public void SetDetected() { _target = 1f; _current = 1f; }
    public void Clear() => _target = 0f;

    private void UpdateVisuals()
    {
        if (eyeIcon)
        {
            float alpha = _current * MaxAlpha;
            float red = _current;
            eyeIcon.color = new Color(1f, 1f - red, 1f - red, alpha);
        }
    }
}
