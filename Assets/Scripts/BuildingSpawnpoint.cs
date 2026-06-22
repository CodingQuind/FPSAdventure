using UnityEngine;

public class BuildingSpawnpoint : MonoBehaviour
{
    [SerializeField]
    private GameObject buildingPrefab;

    [SerializeField]
    private int buildingCost = 50;
    private PlayerStats playerStats;

    void Start()
    {
        GameObject.FindWithTag("Player").TryGetComponent<PlayerStats>(out playerStats);
    }

    private void SpawnBuilding(GameObject prefab)
    {
        Instantiate(prefab, transform.position, transform.rotation);
        Destroy(this.gameObject);
    }

    public void ActivateSpawner()
    {
        if (CheckCost())
        {
            CommitCost(playerStats);
            SpawnBuilding(buildingPrefab);
        }
    }

    private bool CheckCost()
    {
        if (playerStats.GetGold() >= buildingCost)
        {
            return true;
        }
        return false;
    }

    private void CommitCost(PlayerStats playerStats)
    {
        playerStats.GiveGold(-buildingCost);
    }
}
