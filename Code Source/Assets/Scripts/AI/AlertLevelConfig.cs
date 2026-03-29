using System;

[Serializable]
public struct AlertLevelSettings
{
    public float SpeedMultiplier;
    public float FieldOfView;
    public float SearchDuration;
    public float RotationSpeed;
    public float DetectionRange;
    public bool CanReturnToPatrol;

    public AlertLevelSettings(float speedMultiplier, float fieldOfView, float searchDuration, float rotationSpeed, float detectionRange, bool canReturnToPatrol)
    {
        SpeedMultiplier = speedMultiplier;
        FieldOfView = fieldOfView;
        SearchDuration = searchDuration;
        RotationSpeed = rotationSpeed;
        DetectionRange = detectionRange;
        CanReturnToPatrol = canReturnToPatrol;
    }
}

public static class AlertLevelConfig
{
    public static AlertLevelSettings GetSettings(AlertLevel level)
    {
        if (GameManager.Instance?.gameConfig != null)
            return GameManager.Instance.gameConfig.GetAlertSettings(level);

        return level switch
        {
            AlertLevel.Calm => new AlertLevelSettings(
                speedMultiplier: 1.0f,
                fieldOfView: 90f,
                searchDuration: 10f,
                rotationSpeed: 30f,
                detectionRange: 10f,
                canReturnToPatrol: true
            ),
            AlertLevel.Suspicious => new AlertLevelSettings(
                speedMultiplier: 1.2f,
                fieldOfView: 100f,
                searchDuration: 12f,
                rotationSpeed: 40f,
                detectionRange: 12f,
                canReturnToPatrol: true
            ),
            AlertLevel.Alerted => new AlertLevelSettings(
                speedMultiplier: 1.5f,
                fieldOfView: 120f,
                searchDuration: 15f,
                rotationSpeed: 50f,
                detectionRange: 14f,
                canReturnToPatrol: true
            ),
            AlertLevel.Panic => new AlertLevelSettings(
                speedMultiplier: 1.8f,
                fieldOfView: 140f,
                searchDuration: 20f,
                rotationSpeed: 60f,
                detectionRange: 16f,
                canReturnToPatrol: true
            ),
            AlertLevel.Danger => new AlertLevelSettings(
                speedMultiplier: 2.0f,
                fieldOfView: 160f,
                searchDuration: float.MaxValue,
                rotationSpeed: 70f,
                detectionRange: 20f,
                canReturnToPatrol: false
            ),
            _ => new AlertLevelSettings(1.0f, 90f, 10f, 30f, 10f, true)
        };
    }
}
