using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly Queue<T> _pool = new Queue<T>();
    private readonly HashSet<T> _activeObjects = new HashSet<T>();

    public int ActiveCount => _activeObjects.Count;
    public int PooledCount => _pool.Count;

    public ObjectPool(T prefab, Transform parent = null, int initialSize = 0)
    {
        _prefab = prefab;
        _parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            CreatePooledObject();
        }
    }

    private T CreatePooledObject()
    {
        T obj = Object.Instantiate(_prefab, _parent);
        obj.gameObject.SetActive(false);
        _pool.Enqueue(obj);
        return obj;
    }

    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = _pool.Count > 0 ? _pool.Dequeue() : Object.Instantiate(_prefab, _parent);

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.gameObject.SetActive(true);
        _activeObjects.Add(obj);

        return obj;
    }

    public void Return(T obj)
    {
        if (obj == null) return;
        if (!_activeObjects.Contains(obj)) return;

        _activeObjects.Remove(obj);
        obj.gameObject.SetActive(false);
        _pool.Enqueue(obj);
    }

    public void ReturnAll()
    {
        foreach (var obj in _activeObjects)
        {
            if (obj != null)
            {
                obj.gameObject.SetActive(false);
                _pool.Enqueue(obj);
            }
        }
        _activeObjects.Clear();
    }

    public void Clear()
    {
        foreach (var obj in _activeObjects)
        {
            if (obj != null)
                Object.Destroy(obj.gameObject);
        }
        _activeObjects.Clear();

        while (_pool.Count > 0)
        {
            var obj = _pool.Dequeue();
            if (obj != null)
                Object.Destroy(obj.gameObject);
        }
    }
}

public class GameObjectPool
{
    private readonly GameObject _prefab;
    private readonly Transform _parent;
    private readonly Queue<GameObject> _pool = new Queue<GameObject>();
    private readonly HashSet<GameObject> _activeObjects = new HashSet<GameObject>();

    public int ActiveCount => _activeObjects.Count;
    public int PooledCount => _pool.Count;

    public GameObjectPool(GameObject prefab, Transform parent = null, int initialSize = 0)
    {
        _prefab = prefab;
        _parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            CreatePooledObject();
        }
    }

    private GameObject CreatePooledObject()
    {
        GameObject obj = Object.Instantiate(_prefab, _parent);
        obj.SetActive(false);
        _pool.Enqueue(obj);
        return obj;
    }

    public GameObject Get(Vector3 position, Quaternion rotation)
    {
        GameObject obj = _pool.Count > 0 ? _pool.Dequeue() : Object.Instantiate(_prefab, _parent);

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        _activeObjects.Add(obj);

        return obj;
    }

    public void Return(GameObject obj)
    {
        if (obj == null) return;
        if (!_activeObjects.Contains(obj)) return;

        _activeObjects.Remove(obj);
        obj.SetActive(false);
        _pool.Enqueue(obj);
    }

    public void ReturnAll()
    {
        foreach (var obj in _activeObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                _pool.Enqueue(obj);
            }
        }
        _activeObjects.Clear();
    }

    public void Clear()
    {
        foreach (var obj in _activeObjects)
        {
            if (obj != null)
                Object.Destroy(obj);
        }
        _activeObjects.Clear();

        while (_pool.Count > 0)
        {
            var obj = _pool.Dequeue();
            if (obj != null)
                Object.Destroy(obj);
        }
    }
}
