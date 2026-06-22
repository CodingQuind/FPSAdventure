using Unity.VisualScripting;
using UnityEngine;

public class HomeBase : MonoBehaviour
{
    private GameObject player, gm;
    private TowerDefenseGamemode gmSettings;
    private PlayerStats stats;
    private bool active = false;
    private float goldInterval = 5f, intervalTimer;
    [SerializeField]
    private float baseRestoreRate = 5f;
    private int modifier = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        stats = player.GetComponent<PlayerStats>();
        gm = GameObject.FindGameObjectWithTag("GameController");
        gmSettings = gm.GetComponent<TowerDefenseGamemode>();
        switch (gmSettings.GetDifficulty())
        {
            case Difficulty.Easy:
                modifier = 1;
                break;
            case Difficulty.Medium:
                modifier = 2;
                break;
            case Difficulty.Hard:
                modifier = 5;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            intervalTimer -= Time.deltaTime;
            stats.TakeDamage(-Time.deltaTime * ((baseRestoreRate + 1) - modifier));
            stats.ConsumeMana(-Time.deltaTime * ((baseRestoreRate + 1) - modifier));
            if (intervalTimer <= 0f)
            {
                stats.GiveGold(50 / modifier);
                intervalTimer = goldInterval;
            }
        }
    }

    public void ActivateZone()
    {
        active = true;
        intervalTimer = goldInterval * (1 + stats.GetLevel())/stats.GetLevel();
    }

    public void DeactivateZone()
    {
        active = false;
    }
}
