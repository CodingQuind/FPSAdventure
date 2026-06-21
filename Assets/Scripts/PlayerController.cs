using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private PlayerStats playerStats;
    [SerializeField]
    private GameObject projectile;
    [SerializeField]
    private float speed = 5.0f, manaCost = 5.0f, attackTime = 1f, damage = 25f;
    private float cooldown = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.Mouse0))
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
                GameObject projObj = Instantiate(projectile, mainCamera.transform.position, mainCamera.transform.rotation);
                projObj.GetComponent<ProjectileBehavior>().projectileDamage = damage;
                cooldown = attackTime;
            }
        }
    }

    private Vector3 GetMovementVector()
    {
        var horiz_walkInput = Input.GetAxis("Horizontal");
        var vert_walkInput = Input.GetAxis("Vertical");

        var cameraForward = mainCamera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        var cameraRight = mainCamera.transform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();

        var forwardDirection = cameraForward * vert_walkInput * speed * Time.deltaTime;
        var rightDirection = cameraRight * horiz_walkInput * speed * Time.deltaTime;

        return forwardDirection + rightDirection;
    }
}
