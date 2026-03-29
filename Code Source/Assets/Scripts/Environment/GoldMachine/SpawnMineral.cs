using UnityEngine;

public class SpawnMineral : MonoBehaviour
{
    public Transform spawnPoint;
    private float _spawnTimer = 0f;
    private float _spawnInterval = 10f;

    void Update()
    {
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= _spawnInterval)
        {
            SpawnMineralObject();
            _spawnTimer = 0f;
            _spawnInterval = Random.Range(10f, 30f);
        }
    }

    private void SpawnMineralObject()
    {
        if (spawnPoint == null) return;
        GameManager.Instance?.SpawnItem(ItemType.GoldenOres, spawnPoint.position, spawnPoint.rotation);
    }
}
