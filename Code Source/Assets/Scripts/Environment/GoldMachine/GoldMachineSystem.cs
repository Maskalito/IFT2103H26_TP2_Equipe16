using System.Collections.Generic;
using UnityEngine;

public class GoldMachineSystem : MonoBehaviour
{
    public Transform goldSpawnPoint;
    private Queue<GameObject> _mineralQueue = new();
    private float _spawnTimer = 0f;
    private float _spawnInterval = 5f;

    void Update()
    {
        if (_mineralQueue.Count > 0)
        {
            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= _spawnInterval)
            {
                SpawnGoldBar();
                _spawnTimer = 0f;
            }
        }
    }

    public void AddMineral(GameObject mineral)
    {
        _mineralQueue.Enqueue(mineral);
    }

    private void SpawnGoldBar()
    {
        if (goldSpawnPoint == null || _mineralQueue.Count == 0) return;
        if (GameManager.Instance == null) return;

        GameObject mineral = _mineralQueue.Dequeue();
        GameManager.Instance.DespawnItem(ItemType.GoldenOres, mineral);
        GameManager.Instance.SpawnItem(ItemType.GoldBar, goldSpawnPoint.position, goldSpawnPoint.rotation);
    }
}
