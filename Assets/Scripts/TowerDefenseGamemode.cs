using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerDefenseGamemode : MonoBehaviour
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }
    public static TowerDefenseGamemode Instance { get; private set; }
    public float gameLength = 500f;
    public int waves = 0;
    public GameObject player;
    public List<GameObject> spawnPoints;
    public GameObject enemy;
    public float gracePeriod = 30f;

    private int currentWave = 0;
    private float timer = 0f;
    private float waveLength;
    private bool started = false;
    [SerializeField] private Difficulty difficulty = Difficulty.Medium;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveLength = (gameLength - gracePeriod)/waves;
        
    }

    public void StartGame()
    {
        Instance = this;
        started = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (started)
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
    }

    private void SpawnWave()
    {
        currentWave++;
        int spawnCount;
        int modifier;
        switch (difficulty) 
        {
            case Difficulty.Easy:      
                modifier = 1;
                break;
            case Difficulty.Medium:
                modifier = 5;
                break;
            case Difficulty.Hard:
                modifier = 10;
                break;
            default:
                modifier = 1;
                break;
        }
        spawnCount = (Random.Range(1, 4) + currentWave) * modifier;
        for (int i = 0; i < spawnCount; i++)
        {
            var spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
            Instantiate(enemy, spawnPoint.transform.position, spawnPoint.transform.rotation);
        }
        Debug.Log("Wave " + currentWave + " spawned with " + spawnCount + " enemies.");
    }

    public GameObject GetPlayer()
    {
        return player;
    }

    public void SetDifficulty(int difficultyIndex)
    {
        switch (difficultyIndex)
        {
            case 0:
                difficulty = Difficulty.Easy;
                break;
            case 1:
                difficulty = Difficulty.Medium;
                break;
            case 2:
                difficulty = Difficulty.Hard;
                break;
        }
    }
}
