using UnityEngine;

public class DetectCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Entered Collision Area");
    }

    private void OnCollisionStay(Collision collision)
    {
        Debug.Log("Staying in Collision Area");
    }

    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("Exited Collision Area");
    }
}
