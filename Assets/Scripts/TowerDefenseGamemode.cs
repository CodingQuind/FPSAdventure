using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TowerDefenseGamemode : MonoBehaviour
{

    public static TowerDefenseGamemode Instance { get; private set; }
    public float gameLength = 500f;
    public int waves = 0;
    public GameObject player, enemy;
    public List<GameObject> spawnPoints;


    private int currentWave = 0;
    private float timer = 0f, waveLength;
    [SerializeField]
    private float gracePeriod = 30f;
    private bool started = false;
    [SerializeField] private Difficulty difficulty = Difficulty.Medium;
    [SerializeField]
    private GameObject ui;
    private UIManager uiManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveLength = (gameLength - gracePeriod)/waves;
        uiManager = ui.GetComponent<UIManager>();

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
                SceneManager.LoadScene("MainScene");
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
            float waveTimer = timer < gracePeriod ? gracePeriod - timer : waveLength - timer;
            uiManager.SetWave(currentWave, waveTimer);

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
                modifier = 2;
                break;
            case Difficulty.Hard:
                modifier = 4;
                break;
            default:
                modifier = 1;
                break;
        }
        spawnCount = (Random.Range(2, 5) + currentWave) * modifier;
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

    public Difficulty GetDifficulty()
    {
        return difficulty;
    }

    public int GetWave() { return this.currentWave; }

    public void SetGameLength(float length) 
    { 
        this.gameLength = length;
        waveLength = (gameLength - gracePeriod) / waves;
    }

    public void SetWaves(int waves) 
    { 
        this.waves = waves;
        waveLength = (gameLength - gracePeriod) / waves;
    }
}
