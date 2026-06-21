using UnityEngine;

public class CollectibleBehavior : MonoBehaviour
{
    [SerializeField]
    private int value = 50;
    private GameObject player;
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Collect()
    {
        if (collectibleType == CollectibleTypes.Health)
        {
            player.GetComponent<PlayerStats>().TakeDamage(-value);
        }
        else if (collectibleType == CollectibleTypes.Mana)
        {
            player.GetComponent<PlayerStats>().ConsumeMana(-value);
        }
        else if (collectibleType == CollectibleTypes.Gold)
        {
            player.GetComponent<PlayerStats>().AddGold(value);
        }
        Destroy(this.gameObject);
    }
}
