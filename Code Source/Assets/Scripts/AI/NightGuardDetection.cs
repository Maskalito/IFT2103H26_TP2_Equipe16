using UnityEngine;

public class NightGuardDetection : MonoBehaviour
{
    [Header("References")]
    public Grid grid;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] footsteps;
    private float stepInterval = 1.8f;
    private float _guardFootstepVolume = 0.4f;

    private FootstepAudioHelper _footstepHelper;

    public bool isActive = false;

    [Header("Detection Settings")]
    [SerializeField] private float baseDetectionRate = 0.5f;
    [SerializeField] private float detectionDecayRate = 0.3f;
    [SerializeField] private float maxDistanceMultiplier = 3f;
    [SerializeField] private LayerMask visionBlockingMask;

    private float _difficultyMultiplier = 1f;
    private float _difficultyFOVMultiplier = 1f;
    private float _difficultyDecayMultiplier = 1f;
    private float _sfxVolumeMultiplier = 1f;

    private float _eyeHeight = 3f;
    private float _captureDistance = 1.5f;
    private Vector3 _playerFeetOffset = new(0f, 0f, 0f);
    private Vector3 _playerHeadOffset = new(0f, 2f, 0f);

    private float FieldOfView => (_stateMachine?.CurrentFieldOfView ?? 90f) * _difficultyFOVMultiplier;
    private float DetectionRange => GetCurrentSettings().DetectionRange * _difficultyMultiplier;

    private float _nextDetectionTime;
    private float _lastCheckTime;
    private float _footstepTimer;

    private NightGuardStateMachine _stateMachine;
    private LastKnownPosition _lastKnownPosition;
    private bool _wasFullyDetected;
    private Transform _visiblePlayer;
    private float _visiblePlayerDistance;
    private float _detectionProgress;
    private GuardState _stateWhenDetectionStarted;
    private bool _hasTriggeredAlertIncrease;

    public Transform CurrentlySeenPlayer => _wasFullyDetected ? _visiblePlayer : null;
    public Transform VisiblePlayer => _visiblePlayer;
    public float DetectionProgress => _detectionProgress;
    public GuardState CurrentState => _stateMachine?.CurrentState ?? GuardState.Patrol;

    public void InvestigateNoise(Vector3 noisePosition)
    {
        if (!isActive) return;
        if (_stateMachine == null) return;
        if (NightGuardManager.Instance != null && NightGuardManager.Instance.IsEMPActive) return;

        _stateMachine.ForceInvestigateMode(noisePosition);
    }

    void Start()
    {
        LoadConfig();

        if (audioSource != null)
        {
            audioSource.volume = _guardFootstepVolume;
            audioSource.spatialBlend = 1f;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
        }

        _footstepHelper = new FootstepAudioHelper(audioSource, footsteps);
        _nextDetectionTime = Time.time;
        _lastCheckTime = Time.time;

        var pathfinding = GetComponent<AStars>();
        var animator = GetComponent<Animator>();

        _stateMachine = new NightGuardStateMachine(transform, animator, grid, pathfinding);
        _lastKnownPosition = GetComponent<LastKnownPosition>();

        if (DifficultyManager.Instance != null)
        {
            _difficultyMultiplier = DifficultyManager.Instance.GetGuardDetectionMultiplier();
            _difficultyFOVMultiplier = DifficultyManager.Instance.GetGuardFOVMultiplier();
            _difficultyDecayMultiplier = DifficultyManager.Instance.GetDetectionDecayMultiplier();
        }
        DifficultyManager.OnDifficultyChanged += OnDifficultyChanged;

        if (AudioManager.Instance != null)
            _sfxVolumeMultiplier = AudioManager.Instance.SFXVolume;
        AudioManager.OnSFXVolumeChanged += OnSFXVolumeChanged;
    }

    private void LoadConfig()
    {
        var config = GameManager.Instance?.gameConfig;
        if (config?.guardAI != null)
        {
            var guard = config.guardAI;
            baseDetectionRate = guard.baseDetectionRate;
            detectionDecayRate = guard.detectionDecayRate;
            maxDistanceMultiplier = guard.maxDistanceMultiplier;
            _eyeHeight = guard.eyeHeight;
            _captureDistance = guard.captureDistance;
            stepInterval = guard.footstepInterval;
        }

        if (config?.audioVolumes != null)
        {
            _guardFootstepVolume = config.audioVolumes.guardFootstep;
        }
    }

    private Transform[] GetPlayers()
    {
        if (PlayerManager.Instance != null)
            return PlayerManager.Instance.Players;

        return System.Array.Empty<Transform>();
    }

    void Update()
    {
        if (!isActive) return;
        if (_stateMachine == null) return;

        bool isEMPActive = NightGuardManager.Instance != null && NightGuardManager.Instance.IsEMPActive;

        if (isEMPActive)
        {
            UpdateDetectionProgress();
            return;
        }

        CheckForCapture();

        _stateMachine.UpdateMovement();
        UpdateFootsteps();
        UpdateDetectionProgress();

        if (Time.time >= _nextDetectionTime)
        {
            float deltaTime = Time.time - _lastCheckTime;
            _lastCheckTime = Time.time;
            _nextDetectionTime = Time.time + 0.2f;

            bool isFullyDetected = _detectionProgress >= 1f;

            if (isFullyDetected && !_hasTriggeredAlertIncrease && NightGuardManager.Instance != null)
            {
                if (_stateWhenDetectionStarted != GuardState.Alert)
                {
                    NightGuardManager.Instance.IncreaseAlertLevel();
                    NightGuardManager.Instance.PlayerSpotted();
                    _hasTriggeredAlertIncrease = true;
                }
            }

            if (!isFullyDetected && _wasFullyDetected && _lastKnownPosition != null)
                _lastKnownPosition.UpdatePosition(_stateMachine.LastKnownPlayerPosition);

            _wasFullyDetected = isFullyDetected;

            Vector3 playerPosition = _visiblePlayer != null
                ? _visiblePlayer.position
                : _stateMachine.LastKnownPlayerPosition;
            _stateMachine.UpdateState(isFullyDetected, playerPosition, deltaTime);
        }
    }

    private void UpdateDetectionProgress()
    {
        bool isEMPActive = NightGuardManager.Instance != null && NightGuardManager.Instance.IsEMPActive;

        if (isEMPActive)
        {
            _visiblePlayer = null;
            _visiblePlayerDistance = 0f;
            _detectionProgress = Mathf.Max(0f, _detectionProgress - detectionDecayRate * _difficultyDecayMultiplier * Time.deltaTime);
            return;
        }

        bool playerInView = CheckPlayerVisibility(out Transform player, out float distance);

        _visiblePlayer = player;
        _visiblePlayerDistance = distance;

        if (playerInView)
        {
            if (_detectionProgress == 0f)
            {
                _stateWhenDetectionStarted = _stateMachine?.CurrentState ?? GuardState.Patrol;
                _hasTriggeredAlertIncrease = false;
            }

            float distanceRatio = DetectionRange > 0f ? 1f - (distance / DetectionRange) : 0f;
            float detectionRate = baseDetectionRate * _difficultyMultiplier * (1f + distanceRatio * maxDistanceMultiplier);
            _detectionProgress = Mathf.Min(1f, _detectionProgress + detectionRate * Time.deltaTime);
        }
        else
        {
            _detectionProgress = Mathf.Max(0f, _detectionProgress - detectionDecayRate * _difficultyDecayMultiplier * Time.deltaTime);
        }
    }

    private void UpdateFootsteps()
    {
        if (_footstepHelper == null || !_footstepHelper.HasClips) return;
        if (_stateMachine == null) return;

        bool isWalking = _stateMachine.CurrentState == GuardState.Patrol ||
                         _stateMachine.CurrentState == GuardState.Alert ||
                         _stateMachine.CurrentState == GuardState.Investigate;

        float speedMultiplier = GetCurrentSpeedMultiplier();
        _footstepHelper.UpdateWithSpeedMultiplier(Time.deltaTime, isWalking, stepInterval, speedMultiplier, _guardFootstepVolume);

        if (!isWalking) return;

        _footstepTimer -= Time.deltaTime;
        if (_footstepTimer <= 0f)
        {
            _footstepTimer = stepInterval / speedMultiplier;

            int index = Random.Range(0, footsteps.Length);
            audioSource.PlayOneShot(footsteps[index], _sfxVolumeMultiplier);
        }
    }

    private AlertLevelSettings GetCurrentSettings()
    {
        AlertLevel level = NightGuardManager.Instance != null
            ? NightGuardManager.Instance.CurrentAlertLevel
            : AlertLevel.Calm;
        return AlertLevelConfig.GetSettings(level);
    }

    private float GetCurrentSpeedMultiplier()
    {
        return GetCurrentSettings().SpeedMultiplier;
    }

    private void CheckForCapture()
    {
        if (PrisonSystem.Instance == null) return;

        Transform[] activePlayers = GetPlayers();
        for (int i = 0; i < activePlayers.Length; i++)
        {
            if (activePlayers[i] == null) continue;

            float distance = Vector3.Distance(transform.position, activePlayers[i].position);
            if (distance <= _captureDistance)
            {
                GameObject playerObject = activePlayers[i].gameObject;
                if (PrisonSystem.Instance.IsPlayerInPrison(playerObject)) continue;

                Vector3 directionToPlayer = (activePlayers[i].position - transform.position).normalized;
                float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
                bool isInFieldOfView = angleToPlayer < FieldOfView / 2;

                if (isInFieldOfView)
                {
                    PrisonSystem.Instance.CapturePlayer(playerObject);
                }
                else
                {
                    _stateMachine.ForceSearchMode(activePlayers[i].position);
                }
            }
        }
    }

    private bool CheckPlayerVisibility(out Transform player, out float distance)
    {
        player = null;
        distance = 0f;
        Vector3 guardEyePosition = transform.position + Vector3.up * _eyeHeight;

        Transform[] activePlayers = GetPlayers();
        for (int i = 0; i < activePlayers.Length; i++)
        {
            if (activePlayers[i] == null) continue;

            Vector3 playerFeetPosition = activePlayers[i].position - _playerFeetOffset;
            Vector3 playerHeadPosition = activePlayers[i].position + _playerHeadOffset;

            Vector3 directionToPlayer = (activePlayers[i].position - transform.position).normalized;
            Vector3 directionToHead = (playerHeadPosition - guardEyePosition).normalized;
            Vector3 directionToFeet = (playerFeetPosition - guardEyePosition).normalized;

            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
            float playerDistance = Vector3.Distance(transform.position, activePlayers[i].position);
            float distanceToFeet = Vector3.Distance(guardEyePosition, playerFeetPosition);
            float distanceToHead = Vector3.Distance(guardEyePosition, playerHeadPosition);

            bool isHeadBlocked = Physics.Raycast(guardEyePosition, directionToHead, distanceToHead, visionBlockingMask);
            bool areFeetBlocked = Physics.Raycast(guardEyePosition, directionToFeet, distanceToFeet, visionBlockingMask);

            bool isInRange = playerDistance <= DetectionRange;
            bool isInFieldOfView = angleToPlayer < FieldOfView / 2;
            bool isVisible = !isHeadBlocked || !areFeetBlocked;

            if (isInRange && isInFieldOfView && isVisible)
            {
                player = activePlayers[i];
                distance = playerDistance;
                return true;
            }
        }

        return false;
    }

    private void OnDifficultyChanged()
    {
        if (DifficultyManager.Instance == null) return;
        _difficultyMultiplier = DifficultyManager.Instance.GetGuardDetectionMultiplier();
        _difficultyFOVMultiplier = DifficultyManager.Instance.GetGuardFOVMultiplier();
        _difficultyDecayMultiplier = DifficultyManager.Instance.GetDetectionDecayMultiplier();
    }

    private void OnSFXVolumeChanged(float volume)
    {
        _sfxVolumeMultiplier = volume;
    }

    private void OnDestroy()
    {
        DifficultyManager.OnDifficultyChanged -= OnDifficultyChanged;
        AudioManager.OnSFXVolumeChanged -= OnSFXVolumeChanged;
    }

    void OnDrawGizmos()
    {
        Vector3 guardEyePosition = transform.position + Vector3.up * _eyeHeight;
        Vector3 forwardDirection = transform.forward * DetectionRange;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + Quaternion.Euler(0, FieldOfView / 2, 0) * forwardDirection);
        Gizmos.DrawLine(transform.position, transform.position + Quaternion.Euler(0, -FieldOfView / 2, 0) * forwardDirection);

        Gizmos.color = Color.yellow;
        Transform[] activePlayers = GetPlayers();
        if (activePlayers != null)
        {
            for (int i = 0; i < activePlayers.Length; i++)
            {
                if (activePlayers[i] != null)
                {
                    Gizmos.DrawLine(guardEyePosition, activePlayers[i].position - _playerFeetOffset);
                    Gizmos.DrawLine(guardEyePosition, activePlayers[i].position + _playerHeadOffset);
                }
            }
        }

        if (_stateMachine?.CurrentPath != null && _stateMachine.CurrentPath.Count > 1)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < _stateMachine.CurrentPath.Count - 1; i++)
            {
                Gizmos.DrawLine(
                    _stateMachine.CurrentPath[i].worldPosition,
                    _stateMachine.CurrentPath[i + 1].worldPosition
                );
            }
        }
    }
}
