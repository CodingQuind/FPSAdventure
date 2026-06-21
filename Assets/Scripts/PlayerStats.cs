using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]
    private float curHealth = 100, curMana = 100, maxHealth = 100, maxMana = 100;
    [SerializeField]
    private int gold = 50;
    public GameObject DeadPrefab;
    [SerializeField]
    private GameObject ui;
    private UIManager uiManager;
    public bool AI = true;

    void Start()
    {
        
        if (!AI)
        {
        uiManager = ui.GetComponent<UIManager>();
        uiManager.SetHealth(curHealth / maxHealth);
        uiManager.SetMana(curMana / maxMana);
        uiManager.SetGold(gold);
        }
    }

    void Update()
    {
        if (!AI)
        {
        uiManager.SetHealth(curHealth / maxHealth);
        uiManager.SetMana(curMana / maxMana);
        uiManager.SetGold(gold);
        }
    }

    public void TakeDamage(float damage)
    {
        var tempHealth = curHealth - damage;
        if (tempHealth <= 0) KillPlayer();
        curHealth = tempHealth > maxHealth ? maxHealth : tempHealth;
    }

    public void TakeDamage(int damage)
    {
        var tempHealth = curHealth - damage;
        if (tempHealth <= 0) KillPlayer();
        curHealth = tempHealth > maxHealth ? maxHealth : tempHealth;
    }

    public bool ConsumeMana(float mana)
    {
        var tempMana = curMana - mana;
        if (tempMana < 0)
        {
            return false;
        }
        else if (tempMana > maxMana)
        {
            curMana = maxMana;
            return true;
        } else
        {
            curMana = tempMana;
            return true;
        }
    }

    public bool ConsumeMana(int mana)
    {
        var tempMana = curMana - mana;
        if (tempMana < 0)
        {
            return false;
        }
        else if (tempMana > maxMana)
        {
            curMana = maxMana;
            return true;
        }
        else
        {
            curMana = tempMana;
            return true;
        }
    }

    public void AddGold(int value)
    {
        gold+= value;
    }

    public int GetGold()
    {
        return gold;
    }

    public float GetMana()
    {
        return curMana;
    }
    public float GetManaNormalized()
    {
        return curMana/maxMana;
    }

    public float GetHealth()
    {
        return curHealth; 
    }
    public float GetHealthNormalized()
    {
        return curHealth/maxHealth;
    }

    private void KillPlayer()
    {
        var knockbackForce = 5f;
        GameObject deadAsset = Instantiate(DeadPrefab, transform.position, transform.rotation);
        deadAsset.GetComponent<Rigidbody>().AddForce(transform.forward * knockbackForce, ForceMode.Impulse);
        Destroy(deadAsset, 5f);
        Destroy(gameObject);
    }

}
