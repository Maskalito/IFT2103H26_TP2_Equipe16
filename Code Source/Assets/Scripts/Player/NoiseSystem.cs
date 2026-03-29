using System;
using System.Collections.Generic;
using UnityEngine;

public enum MovementState
{
    Idle,
    CrouchWalking,
    Walking,
    Running,
    Jumping,
    Emote
}

public class NoiseSystem : MonoBehaviour
{
    [Header("Noise Levels")]
    [SerializeField, Range(0f, 2f)] private float emoteNoise = 1f;
    [SerializeField, Range(0f, 1f)] private float idleNoise = 0f;
    [SerializeField, Range(0f, 1f)] private float crouchNoise = 0.1f;
    [SerializeField, Range(0f, 1f)] private float walkNoise = 0.4f;
    [SerializeField, Range(0f, 1f)] private float runNoise = 0.7f;
    [SerializeField, Range(0f, 1f)] private float jumpNoise = 0.8f;
    [SerializeField, Range(0f, 1f)] private float landNoise = 0.9f;

    [Header("Emote Settings")]
    [SerializeField] private float shoutDuration = 2.25f;
    [SerializeField] private float danceDuration = 15.2f;

    [Header("Settings")]
    [SerializeField] private float maxRadius = 15f;
    [SerializeField] private float noiseDecayRate = 2f;
    [SerializeField] private float alertCooldown = 2f;
    [SerializeField] private LayerMask wallMask;

    private readonly Color _gizmoColor = new Color(1f, 0.5f, 0f, 0.3f);

    private float _currentNoise;
    private float _targetNoise;
    private MovementState _state = MovementState.Idle;
    private bool _wasGrounded = true;
    private Dictionary<NightGuardDetection, float> _alertedGuards = new Dictionary<NightGuardDetection, float>();

    private bool _isEmoting;
    private float _emoteEndTime;
    private float _cleanupTimer;

    public float CurrentNoise => _currentNoise;
    public float Radius => maxRadius * _currentNoise;
    public bool IsAudible => _currentNoise > 0.01f;
    public bool IsEmoting => _isEmoting;

    public event Action<float> OnNoiseChanged;

    void Start()
    {
        LoadConfig();
    }

    private void LoadConfig()
    {
        var config = GameManager.Instance?.gameConfig;
        if (config?.noiseConfig == null) return;

        var nc = config.noiseConfig;
        emoteNoise = nc.emoteNoise;
        idleNoise = nc.idleNoise;
        crouchNoise = nc.crouchNoise;
        walkNoise = nc.walkNoise;
        runNoise = nc.runNoise;
        jumpNoise = nc.jumpNoise;
        landNoise = nc.landNoise;
        maxRadius = nc.maxRadius;
        noiseDecayRate = nc.noiseDecayRate;
        alertCooldown = nc.alertCooldown;
    }

    void Update()
    {
        if (_isEmoting && Time.time >= _emoteEndTime)
        {
            _isEmoting = false;
            _state = MovementState.Idle;
            _targetNoise = idleNoise;
        }

        float prev = _currentNoise;
        float speed = _currentNoise < _targetNoise ? noiseDecayRate * 3f : noiseDecayRate;
        _currentNoise = Mathf.MoveTowards(_currentNoise, _targetNoise, speed * Time.deltaTime);

        if (!Mathf.Approximately(prev, _currentNoise))
            OnNoiseChanged?.Invoke(_currentNoise);

        CleanupDestroyedGuards();
    }

    private void CleanupDestroyedGuards()
    {
        _cleanupTimer += Time.deltaTime;
        if (_cleanupTimer < 5f) return;
        _cleanupTimer = 0f;

        var keysToRemove = new List<NightGuardDetection>();
        foreach (var kvp in _alertedGuards)
        {
            if (kvp.Key == null)
                keysToRemove.Add(kvp.Key);
        }

        foreach (var key in keysToRemove)
        {
            _alertedGuards.Remove(key);
        }
    }

    public void UpdateState(bool isMoving, bool isCrouching, bool isSprinting, bool isGrounded)
    {
        if (_isEmoting) return;

        if (_wasGrounded && !isGrounded)
        {
            EmitNoiseEvent(jumpNoise);
        }

        if (!_wasGrounded && isGrounded)
        {
            EmitNoiseEvent(landNoise);
        }
        _wasGrounded = isGrounded;

        MovementState newState;
        if (!isGrounded) newState = MovementState.Jumping;
        else if (!isMoving) newState = MovementState.Idle;
        else if (isCrouching) newState = MovementState.CrouchWalking;
        else if (isSprinting) newState = MovementState.Running;
        else newState = MovementState.Walking;

        if (newState != _state)
        {
            float previousNoise = GetNoiseFor(_state);
            _state = newState;
            _targetNoise = GetNoiseFor(newState);

            bool isLouderTransition = _targetNoise > previousNoise;
            if (_state != MovementState.Jumping && _targetNoise > 0.01f && isLouderTransition)
                EmitNoiseEvent(_targetNoise);
        }
    }

    public void Shout()
    {
        if (_isEmoting) return;
        _isEmoting = true;
        _emoteEndTime = Time.time + shoutDuration;
        _state = MovementState.Emote;
        _targetNoise = emoteNoise;
        EmitNoiseEvent(emoteNoise);
    }

    public void Dance()
    {
        if (_isEmoting) return;
        _isEmoting = true;
        _emoteEndTime = Time.time + danceDuration;
        _state = MovementState.Emote;
        _targetNoise = emoteNoise;
        EmitNoiseEvent(emoteNoise);
    }

    public void EmitNoiseEvent(float level)
    {
        _currentNoise = Mathf.Max(_currentNoise, level);
        OnNoiseChanged?.Invoke(_currentNoise);

        if (level > 0.01f)
            AlertNearbyGuards(transform.position, maxRadius * level);
    }

    private float GetNoiseFor(MovementState state)
    {
        switch (state)
        {
            case MovementState.CrouchWalking: return crouchNoise;
            case MovementState.Walking: return walkNoise;
            case MovementState.Running: return runNoise;
            case MovementState.Jumping: return idleNoise;
            case MovementState.Emote: return emoteNoise;
            default: return idleNoise;
        }
    }

    private void AlertNearbyGuards(Vector3 noiseOrigin, float radius)
    {
        AlertGuardsAtPosition(noiseOrigin, radius, wallMask, _alertedGuards, alertCooldown);
    }

    public static void EmitNoise(Vector3 position, float noiseLevel, float maxRadius, LayerMask wallMask)
    {
        float radius = maxRadius * noiseLevel;
        AlertGuardsAtPosition(position, radius, wallMask, null, 0f);
    }

    private static void AlertGuardsAtPosition(Vector3 position, float radius, LayerMask wallMask,
        Dictionary<NightGuardDetection, float> cooldownTracker, float cooldown)
    {
        if (NightGuardManager.Instance == null) return;
        if (NightGuardManager.Instance.nightGuards == null) return;

        foreach (var guard in NightGuardManager.Instance.nightGuards)
        {
            if (guard == null || !guard.isActive) continue;
            if (guard.CurrentState == GuardState.Alert) continue;
            if (guard.CurrentState == GuardState.Investigate) continue;

            if (cooldownTracker != null && cooldownTracker.TryGetValue(guard, out float lastAlertTime))
            {
                if (Time.time - lastAlertTime < cooldown) continue;
            }

            float distance = Vector3.Distance(position, guard.transform.position);
            if (distance > radius) continue;

            if (CanSoundReach(position, guard.transform.position, wallMask))
            {
                Vector3 investigatePos = GetRandomPointNear(position, radius * 0.3f);
                guard.InvestigateNoise(investigatePos);
                if (cooldownTracker != null)
                    cooldownTracker[guard] = Time.time;
            }
        }
    }

    private static bool CanSoundReach(Vector3 from, Vector3 to, LayerMask wallMask)
    {
        Vector3 direction = to - from;
        float distance = direction.magnitude;

        if (wallMask == 0) return true;

        RaycastHit[] hits = Physics.RaycastAll(from + Vector3.up, direction.normalized, distance, wallMask);

        foreach (var hit in hits)
        {
            if (hit.collider.CompareTag("Door")) continue;
            return false;
        }

        return true;
    }

    private static Vector3 GetRandomPointNear(Vector3 center, float radius)
    {
        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * radius;
        return new Vector3(center.x + randomCircle.x, center.y, center.z + randomCircle.y);
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        if (!IsAudible) return;

        Gizmos.color = _gizmoColor;
        DrawCircle(transform.position, Radius, 32);

        Gizmos.color = new Color(_gizmoColor.r, _gizmoColor.g, _gizmoColor.b, _gizmoColor.a * 0.5f);
        Gizmos.DrawWireSphere(transform.position, Radius);
    }

    private void DrawCircle(Vector3 center, float radius, int segments)
    {
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(radius, 0, 0);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 newPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prevPoint, newPoint);
            prevPoint = newPoint;
        }
    }
}
