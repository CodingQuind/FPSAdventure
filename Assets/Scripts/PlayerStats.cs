using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private static float curHealth = 100;
    private static float curMana = 100;
    private static float maxHealth = 100;
    private static float maxMana = 100;

    public void TakeDamage(float damage)
    {
        var tempHealth = curHealth - damage;
        curHealth = tempHealth < 0 ? 0 : tempHealth;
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

}
