using System;
using UnityEngine;

public enum Difficulty { Easy, Medium, Hard }

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    public static event Action OnDifficultyChanged;

    private const string KEY_DIFFICULTY = "GameDifficulty";

    public Difficulty CurrentDifficulty { get; private set; } = Difficulty.Medium;

    private static readonly float[] GuardDetectionMultipliers = { 0.65f, 1.0f, 1.4f };
    private static readonly float[] GuardFOVMultipliers = { 0.85f, 1.0f, 1.15f };
    private static readonly float[] DetectionDecayMultipliers = { 1.5f,  1.0f, 0.7f  };
    private static readonly AlertLevel[] StartingAlertLevels = { AlertLevel.Calm, AlertLevel.Calm, AlertLevel.Suspicious };
    private static readonly int[] MinActiveGuardsTable = { 1, 2, 3 };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        int saved = PlayerPrefs.GetInt(KEY_DIFFICULTY, (int)Difficulty.Medium);
        CurrentDifficulty = (Difficulty)Mathf.Clamp(saved, 0, 2);
    }

    public void SetDifficulty(Difficulty difficulty)
    {
        CurrentDifficulty = difficulty;
        PlayerPrefs.SetInt(KEY_DIFFICULTY, (int)difficulty);
        PlayerPrefs.Save();
        OnDifficultyChanged?.Invoke();
    }

    public float GetGuardDetectionMultiplier() => GuardDetectionMultipliers[(int)CurrentDifficulty];
    public float GetGuardFOVMultiplier() => GuardFOVMultipliers [(int)CurrentDifficulty];
    public float GetDetectionDecayMultiplier() => DetectionDecayMultipliers[(int)CurrentDifficulty];
    public AlertLevel GetStartingAlertLevel() => StartingAlertLevels [(int)CurrentDifficulty];
    public int GetMinActiveGuards() => MinActiveGuardsTable [(int)CurrentDifficulty];
}
