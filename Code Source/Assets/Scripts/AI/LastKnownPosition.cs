using System;
using UnityEngine;

public class LastKnownPosition : MonoBehaviour
{
    [Header("Marker")]
    [SerializeField] private GameObject markerPrefab;
    [SerializeField] private float duration = 10f;
    [SerializeField] private float heightOffset = 0f;

    [Header("Animation")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.1f;

    private Vector3 _position;
    private float _lastSeenTime;
    private bool _hasPosition;
    private GameObject _marker;
    private float _timer;
    private Vector3 _baseScale;

    public Vector3 Position => _position;
    public bool HasPosition => _hasPosition;
    public float TimeSinceSeen => Time.time - _lastSeenTime;
    public bool IsValid => _hasPosition && TimeSinceSeen < duration;

    public event Action<Vector3> OnUpdated;
    public event Action OnCleared;

    void Update()
    {
        if (_marker == null || !_marker.activeSelf) return;

        _timer += Time.deltaTime;
        if (_timer >= duration)
        {
            Hide();
            return;
        }

        float pulse = 1f + Mathf.Sin(_timer * pulseSpeed) * pulseAmount;
        _marker.transform.localScale = _baseScale * pulse;
    }

    public void UpdatePosition(Vector3 pos)
    {
        _position = pos;
        _lastSeenTime = Time.time;
        _hasPosition = true;
        _timer = 0f;
        OnUpdated?.Invoke(pos);

        if (markerPrefab != null)
            ShowMarker(pos);
    }

    public void Clear()
    {
        _hasPosition = false;
        Hide();
        OnCleared?.Invoke();
    }

    private void ShowMarker(Vector3 pos)
    {
        Vector3 markerPos = pos + Vector3.up * heightOffset;

        if (_marker == null)
        {
            _marker = Instantiate(markerPrefab, markerPos, Quaternion.identity);
            _baseScale = _marker.transform.localScale;
        }
        else
        {
            _marker.transform.position = markerPos;
            _marker.SetActive(true);
        }
    }

    private void Hide()
    {
        if (_marker) _marker.SetActive(false);
    }

    void OnDestroy()
    {
        if (_marker) Destroy(_marker);
    }
}
