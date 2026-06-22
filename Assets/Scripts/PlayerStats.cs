using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]
    private float curHealth = 100, curMana = 100, maxHealth = 100, maxMana = 100, regenRate = 2f;
    [SerializeField]
    private int gold = 50, level = 1, xp = 0;
    public GameObject DeadPrefab;
    [SerializeField]
    private GameObject ui;
    private UIManager uiManager;
    public bool AI = true;
    [SerializeField]
    private int xpOnDeath = 25, goldOnDeath = 10;
    private int requiredXp = 100;
    private int damageModifier = 1;

    void Start()
    {
        
        if (!AI)
        {
            uiManager = ui.GetComponent<UIManager>();
            uiManager.SetHealth(curHealth / maxHealth);
            uiManager.SetMana(curMana / maxMana);
            uiManager.SetGold(gold);
            uiManager.SetXp((float)xp / requiredXp);
            uiManager.SetLevelText(level);
        }
    }

    void Update()
    {
        if (!AI)
        {
            uiManager.SetHealth(curHealth / maxHealth);
            uiManager.SetMana(curMana / maxMana);
            uiManager.SetGold(gold);
            uiManager.SetXp((float)xp / requiredXp);
            uiManager.SetLevelText(level);
            RegenMana();
        }
    }

    public void TakeDamage(float damage, GameObject damager = null)
    {
        var tempHealth = curHealth - damage;
        if (tempHealth <= 0) KillPlayer(damager);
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

    public void GiveGold(int value)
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

    private void KillPlayer(GameObject killer)
    {
        var knockbackForce = 5f;
        GameObject deadAsset = Instantiate(DeadPrefab, transform.position, transform.rotation);
        deadAsset.GetComponent<Rigidbody>().AddForce(transform.forward * knockbackForce, ForceMode.Impulse);
        Destroy(deadAsset, 5f);
        if (killer)
        {
            killer.GetComponent<PlayerStats>().GiveXP(xpOnDeath);
            killer.GetComponent<PlayerStats>().GiveGold(goldOnDeath);
        }
        if (!AI) { SceneManager.LoadScene("MainScene"); }
        Destroy(gameObject);
    }

    private void LevelUp()
    {
        level++;
        maxHealth = 100 * level;
        curHealth = maxHealth;
        maxMana = 100 * level;
        curMana = maxMana;
        requiredXp = 100 * level*level;
        xp = 0;
        damageModifier++;
    }

    public void GiveXP(int xpGiven)
    {
        xp += xpGiven;
        if (xp >= requiredXp)
        {
            LevelUp();
        }
    }

    public int GetDamageModifier()
    {
        return damageModifier;
    }

    public void SetStats(float health, float mana, int level, int gold)
    {
        curHealth = health; maxHealth = health;
        curMana = mana; maxMana = mana;
        this.level = level > 0 ? level : this.level;
        this.gold = gold > 0 ? gold : this.gold;

    }
    public void SetStats(float health, float mana, int level)
    {
        SetStats(health, mana, level, -1);
    }

    public void SetStats(float health, float mana)
    {
        SetStats(health, mana, -1, -1);
    }

    public int GetLevel() { return this.level; }

    private void RegenMana()
    {
        if (curMana < maxMana)
        {
            curMana += Time.deltaTime * regenRate;
        }
    }

}
