using UnityEngine;

public class LootcrateSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] lootPrefabs;
    [SerializeField]
    private float minSpawnRate = 10f, maxSpawnRate = 30f, spawnRadius = 3f;
    private float timer = 0f;
    [SerializeField]
    private int maxItemSpawns = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnLootcrate();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > Random.Range(minSpawnRate, maxSpawnRate))
        {
            SpawnLootcrate();
            timer = 0f;
        }
    }

    private void SpawnLootcrate()
    {
        for (int i = 0; i < Random.Range(0, maxItemSpawns); i++)
        {
            var lootcratePrefab = lootPrefabs[Random.Range(0, lootPrefabs.Length)];
            var spawnPosition = new Vector3(transform.position.x + Random.Range(-spawnRadius, spawnRadius), transform.position.y, transform.position.z + Random.Range(-spawnRadius, spawnRadius));
            Instantiate(lootcratePrefab, spawnPosition, Quaternion.identity);
        }
    }
}
