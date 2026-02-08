using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("スポーン設定")]
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnRangeX = 8f;
    [SerializeField] private float spawnZ = 30f;
    [SerializeField] private float collectibleChance = 0.3f;

    private float spawnTimer;

    void Update()
    {
        if (!GameManager.Instance.IsGameActive())
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnObject();
            spawnTimer = 0f;
        }
    }

    void SpawnObject()
    {
        // ランダムなX座標を生成
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, 0.5f, spawnZ);

        // 確率で宝石か障害物を生成
        if (Random.value < collectibleChance)
        {
            Instantiate(collectiblePrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        }
    }
}
