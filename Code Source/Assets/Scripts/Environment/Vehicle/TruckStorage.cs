using System;
using System.Collections.Generic;
using UnityEngine;

public class TruckStorage : MonoBehaviour
{
    private List<GameObject> _storedItems = new();
    private int _storedValue = 0;
    private float _cleanupTimer = 0f;
    private const float CleanupInterval = 0.5f;

    public int StoredValue => _storedValue;
    public int ItemCount => _storedItems.Count;

    public static event Action<int> OnStoredValueChanged;

    private void OnTriggerEnter(Collider other)
    {
        if (ItemLayerMapping.IsPickupableItem(other.gameObject))
        {
            if (!_storedItems.Contains(other.gameObject))
            {
                _storedItems.Add(other.gameObject);
                RecalculateValue();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (_storedItems.Contains(other.gameObject))
        {
            _storedItems.Remove(other.gameObject);
            RecalculateValue();
        }
    }

    private void Update()
    {
        if (_storedItems.Count == 0) return;

        _cleanupTimer += Time.deltaTime;
        if (_cleanupTimer < CleanupInterval) return;
        _cleanupTimer = 0f;

        int countBefore = _storedItems.Count;
        _storedItems.RemoveAll(item => item == null);

        if (_storedItems.Count != countBefore)
        {
            RecalculateValue();
        }
    }

    private void RecalculateValue()
    {
        _storedValue = 0;
        foreach (var item in _storedItems)
        {
            if (ItemLayerMapping.TryGetItemType(item, out ItemType itemType))
            {
                _storedValue += Item.GetValue(itemType);
            }
        }

        OnStoredValueChanged?.Invoke(_storedValue);
    }
}
