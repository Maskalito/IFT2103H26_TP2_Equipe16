using System.Collections.Generic;
using UnityEngine;

public class NightGuardStateMachine
{
    private readonly Transform _transform;
    private readonly Animator _animator;
    private readonly Grid _grid;
    private readonly AStars _pathfinding;

    private readonly float _baseSpeed = 1f;

    private GuardState _currentState = GuardState.Patrol;
    private float _investigationTimer = 0f;
    private bool _isAlerted = false;
    private int _currentPathIndex = 0;
    private bool _isFollowingPath = false;
    private List<Node> _currentPath = new List<Node>();

    private Vector3 _lastPathTarget;
    private float _pathRecalculateTimer = 0f;
    private const float PathRecalculateInterval = 0.5f;
    private const float PathRecalculateDistanceThreshold = 2f;

    private const string WALK = "Walk";
    private const string IDLE = "Idle";

    public Vector3 LastKnownPlayerPosition { get; set; }
    public GuardState CurrentState => _currentState;
    public float CurrentFieldOfView => GetCurrentSettings().FieldOfView;
    public List<Node> CurrentPath => _currentPath;

    public NightGuardStateMachine(Transform transform, Animator animator, Grid grid, AStars pathfinding)
    {
        _transform = transform;
        _animator = animator;
        _grid = grid;
        _pathfinding = pathfinding;
        _animator?.SetBool(IDLE, true);
        LastKnownPlayerPosition = Vector3.forward;
    }

    private AlertLevelSettings GetCurrentSettings()
    {
        AlertLevel level = AlertLevel.Calm;
        if (NightGuardManager.Instance != null)
            level = NightGuardManager.Instance.CurrentAlertLevel;
        return AlertLevelConfig.GetSettings(level);
    }

    public void UpdateMovement()
    {
        FollowPath();
    }

    public void UpdateState(bool seesPlayer, Vector3 playerPosition, float deltaTime)
    {
        if (seesPlayer)
        {
            LastKnownPlayerPosition = playerPosition;
            _isAlerted = true;
        }

        ProcessState(seesPlayer, deltaTime);
    }

    public void ForceSearchMode(Vector3 playerPosition)
    {
        LastKnownPlayerPosition = playerPosition;
        _isAlerted = true;
        _currentState = GuardState.Search;
        _investigationTimer = 0f;
        _isFollowingPath = false;
        _animator?.SetBool(WALK, false);
        _animator?.SetBool(IDLE, true);
    }

    public void ForceInvestigateMode(Vector3 noisePosition)
    {
        if (_currentState == GuardState.Alert) return;
        if (_currentState == GuardState.Investigate && _isFollowingPath) return;

        Vector3 targetPos = noisePosition;
        if (!IsPositionInGrid(targetPos))
        {
            targetPos = GetClosestPointInGrid(targetPos);
        }

        LastKnownPlayerPosition = targetPos;
        _isAlerted = true;
        _currentState = GuardState.Investigate;
        _investigationTimer = 0f;
        _animator?.SetBool(IDLE, false);
        _animator?.SetBool(WALK, true);
        RushTo(targetPos);
    }

    private bool IsPositionInGrid(Vector3 position)
    {
        if (_grid == null || _grid.gridPosition == null) return false;

        Vector3 gridCenter = _grid.gridPosition.position;
        float halfX = _grid.worldSize.x / 2f;
        float halfY = _grid.worldSize.y / 2f;

        return position.x >= gridCenter.x - halfX &&
               position.x <= gridCenter.x + halfX &&
               position.z >= gridCenter.z - halfY &&
               position.z <= gridCenter.z + halfY;
    }

    private Vector3 GetClosestPointInGrid(Vector3 position)
    {
        if (_grid == null || _grid.gridPosition == null) return _transform.position;

        Vector3 gridCenter = _grid.gridPosition.position;
        float halfX = _grid.worldSize.x / 2f;
        float halfY = _grid.worldSize.y / 2f;

        float clampedX = Mathf.Clamp(position.x, gridCenter.x - halfX + 1f, gridCenter.x + halfX - 1f);
        float clampedZ = Mathf.Clamp(position.z, gridCenter.z - halfY + 1f, gridCenter.z + halfY - 1f);

        return new Vector3(clampedX, position.y, clampedZ);
    }

    private void ProcessState(bool seesPlayer, float deltaTime)
    {
        var settings = GetCurrentSettings();

        switch (_currentState)
        {
            case GuardState.Patrol:
                _animator?.SetBool(IDLE, false);
                _animator?.SetBool(WALK, true);

                if (seesPlayer)
                {
                    _currentState = GuardState.Alert;
                }
                else if (!_isFollowingPath && _grid != null && _grid.grid != null)
                {
                    Node targetNode = FindRandomWalkableNode();
                    if (targetNode != null)
                    {
                        LookAt(targetNode.worldPosition, settings.RotationSpeed);
                        RushTo(targetNode.worldPosition);
                    }
                }
                break;

            case GuardState.Alert:
                if (seesPlayer)
                {
                    LookAt(LastKnownPlayerPosition, settings.RotationSpeed);

                    _pathRecalculateTimer += deltaTime;
                    float distanceToTarget = Vector3.Distance(_lastPathTarget, LastKnownPlayerPosition);
                    bool shouldRecalculate = _pathRecalculateTimer >= PathRecalculateInterval ||
                                             distanceToTarget > PathRecalculateDistanceThreshold ||
                                             !_isFollowingPath;

                    if (shouldRecalculate)
                    {
                        RushTo(LastKnownPlayerPosition);
                        _lastPathTarget = LastKnownPlayerPosition;
                        _pathRecalculateTimer = 0f;
                    }
                }
                else if (_isAlerted)
                {
                    _currentState = GuardState.Investigate;
                }
                break;

            case GuardState.Investigate:
                if (seesPlayer)
                {
                    _currentState = GuardState.Alert;
                }
                else
                {
                    float distanceToLastKnown = Vector3.Distance(_transform.position, LastKnownPlayerPosition);

                    if (distanceToLastKnown <= 3f)
                    {
                        _currentState = GuardState.Search;
                        _investigationTimer = 0f;
                        _isFollowingPath = false;
                    }
                    else if (!_isFollowingPath)
                    {
                        _investigationTimer += deltaTime;
                        LookAt(LastKnownPlayerPosition, settings.RotationSpeed);

                        if (_investigationTimer >= 1f)
                        {
                            _currentState = GuardState.Search;
                            _investigationTimer = 0f;
                        }
                    }
                    else
                    {
                        LookAt(LastKnownPlayerPosition, settings.RotationSpeed);
                    }
                }
                break;

            case GuardState.Search:
                _animator?.SetBool(WALK, false);
                _animator?.SetBool(IDLE, true);

                if (seesPlayer)
                {
                    _currentState = GuardState.Alert;
                    _animator?.SetBool(IDLE, false);
                    _animator?.SetBool(WALK, true);
                    _investigationTimer = 0f;
                }
                else
                {
                    _investigationTimer += deltaTime;
                    _transform.Rotate(0, settings.RotationSpeed * deltaTime, 0);

                    if (settings.CanReturnToPatrol && _investigationTimer >= settings.SearchDuration)
                    {
                        _currentState = GuardState.Patrol;
                        _investigationTimer = 0f;
                        _isAlerted = false;
                        _isFollowingPath = false;
                    }
                }
                break;
        }
    }

    private void LookAt(Vector3 position, float rotationSpeed)
    {
        Vector3 direction = position - _transform.position;
        direction.y = 0;
        if (direction == Vector3.zero) return;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        _transform.rotation = Quaternion.Slerp(_transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
    }

    private Node FindRandomWalkableNode()
    {
        const int maxAttempts = 10;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            int randomX = Random.Range(0, _grid.gridSizeX);
            int randomY = Random.Range(0, _grid.gridSizeY);

            if (randomX >= _grid.grid.GetLength(0) || randomY >= _grid.grid.GetLength(1))
                continue;

            Node node = _grid.grid[randomX, randomY];
            if (node != null && node.walkable)
                return node;
        }
        return null;
    }

    private void RushTo(Vector3 position)
    {
        if (_pathfinding == null)
        {
            _isFollowingPath = false;
            return;
        }

        _currentPath = _pathfinding.FindPath(_transform.position, position);
        _currentPathIndex = 0;
        _isFollowingPath = _currentPath != null && _currentPath.Count > 0;
    }

    private void FollowPath()
    {
        if (!_isFollowingPath || _currentPath == null || _currentPath.Count == 0)
            return;

        if (_currentPathIndex >= _currentPath.Count)
        {
            _isFollowingPath = false;
            return;
        }

        var settings = GetCurrentSettings();
        float currentSpeed = _baseSpeed * settings.SpeedMultiplier;

        Vector3 targetPosition = _currentPath[_currentPathIndex].worldPosition;
        targetPosition.y = _transform.position.y;

        LookAt(targetPosition, settings.RotationSpeed);

        Vector3 direction = (targetPosition - _transform.position).normalized;
        _transform.position += direction * currentSpeed * Time.deltaTime;

        float distanceToTarget = Vector3.Distance(_transform.position, targetPosition);
        if (distanceToTarget < 0.3f)
        {
            _currentPathIndex++;
        }
    }
}
