using UnityEngine;

public class ProjectileInteraction : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject projectile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            Instantiate(projectile, mainCamera.transform.position, mainCamera.transform.rotation);
        }
    }
}
