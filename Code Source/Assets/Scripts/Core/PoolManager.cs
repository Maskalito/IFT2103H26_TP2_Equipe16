using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    [Header("Pool Configuration")]
    [SerializeField] private PoolConfig[] poolConfigs;

    private Dictionary<string, GameObjectPool> _pools = new Dictionary<string, GameObjectPool>();
    private Transform _poolParent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _poolParent = new GameObject("PooledObjects").transform;
        _poolParent.SetParent(transform);

        InitializePools();
    }

    private void InitializePools()
    {
        if (poolConfigs == null) return;

        foreach (var config in poolConfigs)
        {
            if (config.prefab == null) continue;

            Transform parent = new GameObject(config.poolName + "_Pool").transform;
            parent.SetParent(_poolParent);

            var pool = new GameObjectPool(config.prefab, parent, config.initialSize);
            _pools[config.poolName] = pool;
        }
    }

    public GameObject Get(string poolName, Vector3 position, Quaternion rotation)
    {
        if (_pools.TryGetValue(poolName, out var pool))
        {
            return pool.Get(position, rotation);
        }
        return null;
    }

    public void Return(string poolName, GameObject obj)
    {
        if (_pools.TryGetValue(poolName, out var pool))
        {
            pool.Return(obj);
        }
    }

    public void CreatePool(string poolName, GameObject prefab, int initialSize = 0)
    {
        if (_pools.ContainsKey(poolName)) return;

        Transform parent = new GameObject(poolName + "_Pool").transform;
        parent.SetParent(_poolParent);

        var pool = new GameObjectPool(prefab, parent, initialSize);
        _pools[poolName] = pool;
    }

    public void ReturnAll(string poolName)
    {
        if (_pools.TryGetValue(poolName, out var pool))
        {
            pool.ReturnAll();
        }
    }

    public void ClearAll()
    {
        foreach (var pool in _pools.Values)
        {
            pool.Clear();
        }
        _pools.Clear();
    }
}

[System.Serializable]
public class PoolConfig
{
    public string poolName;
    public GameObject prefab;
    public int initialSize = 5;
}
