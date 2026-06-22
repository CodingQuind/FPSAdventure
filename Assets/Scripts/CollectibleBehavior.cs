using NUnit.Framework.Constraints;
using UnityEngine;

public class CollectibleBehavior : MonoBehaviour
{
    [SerializeField]
    private int baseValue = 50;
    private GameObject player;
    private GameObject gm;
    public enum CollectibleTypes
    {
        Health,
        Mana,
        Gold
    }
    [SerializeField]
    private CollectibleTypes collectibleType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gm = GameObject.FindGameObjectWithTag("GameController");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Collect()
    {
        if (collectibleType == CollectibleTypes.Health)
        {
            player.GetComponent<PlayerStats>().TakeDamage(-CalculateValue());
        }
        else if (collectibleType == CollectibleTypes.Mana)
        {
            player.GetComponent<PlayerStats>().ConsumeMana(-CalculateValue());
        }
        else if (collectibleType == CollectibleTypes.Gold)
        {
            player.GetComponent<PlayerStats>().GiveGold(CalculateValue());
        }
        Destroy(this.gameObject);
    }

    private int CalculateValue() => baseValue
            * (4 + player.GetComponent<PlayerStats>().GetLevel()
            - (2 * ((int)gm.GetComponent<TowerDefenseGamemode>().GetDifficulty())));
}
