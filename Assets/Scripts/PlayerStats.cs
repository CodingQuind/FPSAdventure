using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]
    private float curHealth = 100, curMana = 100, maxHealth = 100, maxMana = 100;
    public GameObject DeadPrefab;
    [SerializeField]
    private GameObject uiManager;
    public bool AI = true;

    void Start()
    {
        if (!AI)
        {
        uiManager.GetComponent<UIManager>().SetHealth(curHealth / maxHealth);
        uiManager.GetComponent<UIManager>().SetMana(curMana / maxMana);
        }
    }

    void Update()
    {
        if (!AI)
        {
        uiManager.GetComponent<UIManager>().SetHealth(curHealth / maxHealth);
        uiManager.GetComponent<UIManager>().SetMana(curMana / maxMana);
        }
    }

    public void TakeDamage(float damage)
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
