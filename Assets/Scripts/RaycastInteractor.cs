using UnityEngine;

public class RaycastInteractor : MonoBehaviour
{
    public Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Create a raycast variable to store the hit information
            RaycastHit hit;

            // Perform the raycast
            if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit))
            {
                var hitObject = hit.collider.gameObject;
                if (hitObject.TryGetComponent<BreakableBox>(out BreakableBox box)) 
                {
                    box.Break();
                }
                else if (hitObject.CompareTag("Collectible"))
                {
                    hitObject.GetComponent<CollectibleBehavior>().Collect();
                }
                else if (hitObject.CompareTag("Building"))
                {
                    hitObject.GetComponent<BuildingSpawnpoint>().ActivateSpawner();
                }
                else if(hitObject.TryGetComponent<Rigidbody>(out Rigidbody rb)) 
                {
                    rb.AddForce(mainCamera.transform.forward * 500f);
                }
            }
        }
    }
}
