using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private PlayerStats playerStats;
    [SerializeField]
    private GameObject projectile, projectileLaunchRef;
    [SerializeField]
    private float manaCost = 5.0f, attackTime = 1f, baseDamage = 25f;
    private float cooldown = 0f;
    private bool attackEnabled = false;

    public void EnableAttack()
    {
        attackEnabled = true;
    }

    public void DisableAttack() 
    { 
        attackEnabled = false; 
    }

    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.Mouse0) && attackEnabled)
        {
            UseAbility();
        }
        cooldown -= Time.deltaTime;

    }

    private void UseAbility()
    {
        if (cooldown <= 0f) 
        {
            var didConsume = playerStats.ConsumeMana(manaCost);
            if (didConsume) 
            {
                GameObject projObj = Instantiate(projectile, projectileLaunchRef.transform.position, mainCamera.transform.rotation);
                var settings = projObj.GetComponent<ProjectileBehavior>();
                settings.projectileDamage = CalculateDamage();
                settings.SetOwner(this.gameObject);
                settings.Launch();
                cooldown = attackTime;
            }
        }
    }

    private float CalculateDamage()
    {
        return playerStats.GetDamageModifier() * baseDamage;
    }
}
