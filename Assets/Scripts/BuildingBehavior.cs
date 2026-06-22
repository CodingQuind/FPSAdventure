using UnityEngine;
using static Unity.Cinemachine.CinemachineFreeLookModifier;

public class BuildingBehavior : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField]
    private float range = 15f, baseDamage = 10f, attackSpeed = 1f;
    [SerializeField]
    private BuildingType buildingType = BuildingType.Turret;
    
    private GameObject playerRef;
    private TowerDefenseGamemode gm;
    private int diffModifier;
    
    // Settings for turrets grouped for unity editor. not sure its worth it
    [Header("Projectile Settings for Turrets")]
    [SerializeField] private projectileSettings turretSettings = new projectileSettings();
    [System.Serializable]
    public class projectileSettings
    {
        public GameObject projectile, projectileSpawner;
        public int projectileSpeed = 10;
    }
    private float attackTimer, damage;

    [Header("Farm Settings")]
    [SerializeField] private FarmSettings farmSettings;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackTimer = attackSpeed;
        playerRef = GameObject.FindGameObjectWithTag("Player");
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<TowerDefenseGamemode>();
        switch (gm.GetComponent<TowerDefenseGamemode>().GetDifficulty())
        {
            case Difficulty.Easy:
                diffModifier = 1;
                break;
            case Difficulty.Medium:
                diffModifier = 2;
                break;
            case Difficulty.Hard:
                diffModifier = 5;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        switch (buildingType)
        {
            case BuildingType.Turret:
                TurretBehavior();
                break;
            case BuildingType.Farm:
                FarmBehavior();
                break;
        }
        attackTimer -= Time.deltaTime;
        
    }

    private GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = 999f;
        GameObject closestEnemy = null;
        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy; 
            }
        }
        return closestEnemy;
    }

    private void Attack(GameObject enemy)
    {
        CheckStats();
        GameObject projObj = Instantiate(turretSettings.projectile, turretSettings.projectileSpawner.transform.position, Quaternion.LookRotation((enemy.transform.position - turretSettings.projectileSpawner.transform.position).normalized));
        ProjectileBehavior projSettings = projObj.GetComponent<ProjectileBehavior>();
        projSettings.projectileDamage = damage;
        projSettings.SetOwner(GameObject.FindGameObjectWithTag("Player"));
        projSettings.SetTarget(enemy);
        projSettings.SetSpeed(turretSettings.projectileSpeed);
        projSettings.Launch();
    }

    private void CheckStats()
    {
        PlayerStats stats = playerRef.GetComponent<PlayerStats>();
        damage = baseDamage + (8 * stats.GetLevel()) - (2 * diffModifier);
    }

    private void TurretBehavior()
    {
        GameObject enemy = FindClosestEnemy();
        if (attackTimer <= 0f && enemy != null && Vector3.Distance(transform.position, enemy.transform.position) <= range)
        {
            Attack(enemy);
            attackTimer = attackSpeed;
        }
    }

    private void FarmBehavior()
    {
        farmSettings.farmTimer -= Time.deltaTime;
        if (farmSettings.farmTimer <= 0f)
        {
            playerRef.GetComponent<PlayerStats>().GiveGold(farmSettings.goldPerTime);
            farmSettings.farmTimer = farmSettings.goldInterval;
        }
    }
}
