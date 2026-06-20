using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private CharacterController characterController;
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private PlayerStats playerStats;
    [SerializeField]
    private GameObject projectile;
    public float speed = 5.0f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        characterController.Move(GetMovementVector());

        var horiz_mouseInput = Input.GetAxis("Mouse X");
        var vert_mouseInput = Input.GetAxis("Mouse Y");

        xRotation += horiz_mouseInput;
        yRotation += vert_mouseInput;
        yRotation = Mathf.Clamp(yRotation, -75f, 80f);

        mainCamera.transform.rotation = Quaternion.Euler(-yRotation, xRotation, 0f);

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            UseAbility();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Add jump 

        }
    }

    private void UseAbility()
    {
        var didConsume = playerStats.ConsumeMana(10.0f);
        if (!didConsume) Debug.Log("Failed to cast: Not enough mana");
        else
        {
            Instantiate(projectile, mainCamera.transform.position, mainCamera.transform.rotation);
        }
        Debug.Log("Mana Remaining:" + playerStats.GetMana());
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
