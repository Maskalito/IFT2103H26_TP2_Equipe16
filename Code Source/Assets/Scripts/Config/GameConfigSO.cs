using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Config/GameConfig")]
public class GameConfigSO : ScriptableObject
{
    [Header("Item Configuration")]
    public ItemConfig[] itemConfigs;

    [Header("Alert Level Configuration")]
    public AlertLevelConfigData[] alertLevelConfigs;

    [Header("Noise System Configuration")]
    public NoiseConfig noiseConfig;

    [Header("Throwing System Configuration")]
    public ThrowingConfig throwingConfig;

    [Header("Player Movement Configuration")]
    public PlayerMovementConfig playerMovement;

    [Header("Guard AI Configuration")]
    public GuardAIConfig guardAI;

    [Header("Camera Configuration")]
    public CameraConfig cameraConfig;

    [Header("Audio Volume Configuration")]
    public AudioVolumeConfig audioVolumes;

    private Dictionary<ItemType, ItemConfig> _itemLookup;
    private Dictionary<AlertLevel, AlertLevelSettings> _alertLookup;

    public void Initialize()
    {
        _itemLookup = new Dictionary<ItemType, ItemConfig>();
        foreach (var config in itemConfigs)
        {
            _itemLookup[config.itemType] = config;
        }

        _alertLookup = new Dictionary<AlertLevel, AlertLevelSettings>();
        foreach (var config in alertLevelConfigs)
        {
            _alertLookup[config.level] = config.settings;
        }
    }

    public int GetItemValue(ItemType type)
    {
        if (_itemLookup == null) Initialize();
        return _itemLookup.TryGetValue(type, out var config) ? config.value : 0;
    }

    public ThrowableProperties GetThrowableProperties(ItemType type)
    {
        if (_itemLookup == null) Initialize();
        if (_itemLookup.TryGetValue(type, out var config))
        {
            return new ThrowableProperties(config.weight, config.breaksOnImpact, config.impactNoiseLevel);
        }
        return new ThrowableProperties(1f, false, 0.3f);
    }

    public AlertLevelSettings GetAlertSettings(AlertLevel level)
    {
        if (_alertLookup == null) Initialize();
        return _alertLookup.TryGetValue(level, out var settings) ? settings : new AlertLevelSettings(1.0f, 90f, 10f, 30f, 10f, true);
    }
}

[Serializable]
public class ItemConfig
{
    public ItemType itemType;
    public int value;
    [Header("Throwable Properties")]
    public float weight = 1f;
    public bool breaksOnImpact;
    public float impactNoiseLevel = 0.3f;
}

[Serializable]
public class AlertLevelConfigData
{
    public AlertLevel level;
    public AlertLevelSettings settings;
}

[Serializable]
public class NoiseConfig
{
    [Range(0f, 2f)] public float emoteNoise = 1f;
    [Range(0f, 1f)] public float idleNoise = 0f;
    [Range(0f, 1f)] public float crouchNoise = 0.1f;
    [Range(0f, 1f)] public float walkNoise = 0.4f;
    [Range(0f, 1f)] public float runNoise = 0.7f;
    [Range(0f, 1f)] public float jumpNoise = 0.8f;
    [Range(0f, 1f)] public float landNoise = 0.9f;
    public float maxRadius = 15f;
    public float noiseDecayRate = 2f;
    public float alertCooldown = 2f;
}

[Serializable]
public class ThrowingConfig
{
    public float holdTimeToAim = 1f;
    public float minThrowForce = 5f;
    public float maxThrowForce = 20f;
    public float powerOscillationSpeed = 2f;
    public int trajectoryPoints = 30;
    public float trajectoryTimeStep = 0.1f;
    public float impactNoiseMaxRadius = 25f;
}

[Serializable]
public class PlayerMovementConfig
{
    public float baseSpeed = 1.8f;
    public float crouchMultiplier = 0.5f;
    public float sprintMultiplier = 2.2f;
    public float jumpForce = 5f;
    public float pickUpRange = 8f;
    public float pickUpRadius = 0.5f;

    [Header("Footstep Timing")]
    public float walkStepInterval = 0.5f;
    public float sprintStepInterval = 0.3f;
    public float crouchStepInterval = 0.845f;
}

[Serializable]
public class GuardAIConfig
{
    public float baseSpeed = 1f;
    public float baseDetectionRate = 0.5f;
    public float detectionDecayRate = 0.3f;
    public float maxDistanceMultiplier = 3f;
    public float eyeHeight = 3f;
    public float captureDistance = 1.5f;
    public float footstepInterval = 1.8f;
}

[Serializable]
public class CameraConfig
{
    public Vector3 offset = new Vector3(0f, -0.5f, -3f);
    public float smoothSpeed = 5f;
    public float minVerticalAngle = -70f;
    public float maxVerticalAngle = 70f;
}

[Serializable]
public class AudioVolumeConfig
{
    [Header("Player Footsteps")]
    [Range(0f, 2f)] public float walkFootstep = 1f;
    [Range(0f, 2f)] public float sprintFootstep = 1.2f;
    [Range(0f, 2f)] public float crouchFootstep = 0.5f;

    [Header("Player Actions")]
    [Range(0f, 2f)] public float landing = 1.5f;
    [Range(0f, 2f)] public float shout = 1.5f;
    [Range(0f, 2f)] public float dance = 1f;
    [Range(0f, 2f)] public float pickup = 1f;

    [Header("Impact Sounds")]
    [Range(0f, 2f)] public float objectImpact = 1f;
    [Range(0f, 2f)] public float glassBreak = 1.5f;

    [Header("Guard")]
    [Range(0f, 2f)] public float guardFootstep = 0.4f;
}
