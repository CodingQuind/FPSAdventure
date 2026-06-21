using UnityEngine;

public class DetectCollision : MonoBehaviour
{
    private GameObject other;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("collectible"))
        {
            other = collision.gameObject;
        }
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
