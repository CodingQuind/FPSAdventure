using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerDefenseGamemode : MonoBehaviour
{
    public static TowerDefenseGamemode Instance { get; private set; }
    public int Lives { get; private set; } = 20;
    public int Resources { get; private set; } = 100;
    public float gameLength = 500f;
    public int waves = 0;
    public GameObject player;
    public List<GameObject> spawnPoints;
    public GameObject enemy;
    public float gracePeriod = 30f;

    private int currentWave = 0;
    private float timer = 0f;
    private float waveLength;
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveLength = (gameLength - gracePeriod)/waves;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > gameLength) 
        {
            // End game
        }
        if(timer > gracePeriod && currentWave == 0)
        {
            SpawnWave();
            timer = 0f;
        }
        if (timer > waveLength && currentWave < waves)
        {
            SpawnWave();
            timer = 0f;
        }
        timer+= Time.deltaTime;
    }

    private void SpawnWave()
    {
        currentWave++;
        for (int i = 0; i < Random.Range(2, 4); i++)
        {
            var spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
            var newEnemy = Instantiate(enemy, spawnPoint.transform.position, spawnPoint.transform.rotation);
            spawnedEnemies.Add(newEnemy);
        }
        Debug.Log("Wave " + currentWave + " spawned with " + spawnedEnemies.Count + " enemies.");
    }
}
