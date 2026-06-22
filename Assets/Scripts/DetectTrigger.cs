using UnityEngine;

public class DetectTrigger : MonoBehaviour
{
    [SerializeField]
    private GameObject homeBase;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("You have entered the trigger area");
        homeBase.GetComponent<HomeBase>().ActivateZone();
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("You are still in the trigger area");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("You have exited the trigger area");
        homeBase.GetComponent<HomeBase>().DeactivateZone();
    }
}
