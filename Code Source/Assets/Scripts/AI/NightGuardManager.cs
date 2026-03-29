using System;
using UnityEngine;

public class NightGuardManager : MonoBehaviour
{
    public static NightGuardManager Instance { get; private set; }

    public NightGuardDetection[] nightGuards = System.Array.Empty<NightGuardDetection>();
    public AlertLevel CurrentAlertLevel = AlertLevel.Calm;

    public AlertLevel MaxAlertLevelReached { get; private set; } = AlertLevel.Calm;
    public int TimesSpotted { get; private set; } = 0;
    public float StealthMultiplier { get; private set; } = 1f;

    private bool _isEMPActive;
    public bool IsEMPActive => _isEMPActive;

    public event Action<float> OnStealthChanged;
    public event Action<bool> OnEMPStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        ResetStealthTracking();
    }

    void Start()
    {
        for (int i = 0; i < nightGuards.Length; i++)
        {
            if (nightGuards[i] != null)
                nightGuards[i].isActive = false;
        }

        if (DifficultyManager.Instance != null)
            CurrentAlertLevel = DifficultyManager.Instance.GetStartingAlertLevel();
    }

    public void ActivateEMP(bool active)
    {
        _isEMPActive = active;
        OnEMPStateChanged?.Invoke(active);
    }

    void Update()
    {
        int fromAlertLevel = (int)CurrentAlertLevel + 1;
        int minGuards = DifficultyManager.Instance != null ? DifficultyManager.Instance.GetMinActiveGuards() : 1;
        ActivateGuards(Mathf.Max(fromAlertLevel, minGuards));
    }

    private void ActivateGuards(int count)
    {
        for (int i = 0; i < nightGuards.Length; i++)
        {
            if (nightGuards[i] != null)
                nightGuards[i].isActive = i < count;
        }
    }

    public void IncreaseAlertLevel()
    {
        if (CurrentAlertLevel < AlertLevel.Danger)
        {
            CurrentAlertLevel = (AlertLevel)((int)CurrentAlertLevel + 1);
            AlertLevelConfig.GetSettings(CurrentAlertLevel);
            UpdateStealthTracking();
        }
    }

    public void PlayerSpotted()
    {
        TimesSpotted++;
        UpdateStealthTracking();
    }

    public void AlertAllGuards(Vector3 playerPosition)
    {
        if (nightGuards == null) return;

        foreach (var guard in nightGuards)
        {
            if (guard == null || !guard.isActive) continue;
            if (guard.CurrentState == GuardState.Alert) continue;

            guard.InvestigateNoise(playerPosition);
        }
    }

    private void UpdateStealthTracking()
    {
        if (CurrentAlertLevel > MaxAlertLevelReached)
            MaxAlertLevelReached = CurrentAlertLevel;

        float alertPenalty = (int)MaxAlertLevelReached * 0.15f;
        float spottedPenalty = TimesSpotted * 0.1f;

        StealthMultiplier = Mathf.Clamp01(1f - alertPenalty - spottedPenalty);
        OnStealthChanged?.Invoke(StealthMultiplier);
    }

    public void ResetStealthTracking()
    {
        MaxAlertLevelReached = AlertLevel.Calm;
        TimesSpotted = 0;
        StealthMultiplier = 1f;
    }
}
