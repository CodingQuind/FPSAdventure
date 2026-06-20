using UnityEngine;

public class DetectTrigger : MonoBehaviour
{
    [SerializeField]
    private GameObject activateLight;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("You have entered the trigger area");
        activateLight.SetActive(true);
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("You are still in the trigger area");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("You have exited the trigger area");
        activateLight.SetActive(false);
    }
}
