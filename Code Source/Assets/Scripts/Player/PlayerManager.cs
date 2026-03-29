using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    private readonly List<Transform> _players = new List<Transform>();
    private readonly List<Inventory> _inventories = new List<Inventory>();

    public Transform[] Players => _players.ToArray();
    public int PlayerCount => _players.Count;

    public event Action<Transform> OnPlayerRegistered;
    public event Action<Transform> OnPlayerUnregistered;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RegisterPlayer(Transform playerTransform, Inventory inventory = null)
    {
        if (playerTransform == null) return;
        if (_players.Contains(playerTransform)) return;

        _players.Add(playerTransform);

        if (inventory != null && !_inventories.Contains(inventory))
            _inventories.Add(inventory);

        OnPlayerRegistered?.Invoke(playerTransform);
    }

    public void UnregisterPlayer(Transform playerTransform, Inventory inventory = null)
    {
        if (playerTransform == null) return;

        _players.Remove(playerTransform);

        if (inventory != null)
            _inventories.Remove(inventory);

        OnPlayerUnregistered?.Invoke(playerTransform);
    }

    public int GetTotalInventoryValue()
    {
        int total = 0;
        for (int i = _inventories.Count - 1; i >= 0; i--)
        {
            if (_inventories[i] == null)
            {
                _inventories.RemoveAt(i);
                continue;
            }
            total += _inventories[i].GetTotalValue();
        }
        return total;
    }

    public bool TryGetPlayer(int index, out Transform player)
    {
        if (index >= 0 && index < _players.Count)
        {
            player = _players[index];
            return player != null;
        }
        player = null;
        return false;
    }
}
