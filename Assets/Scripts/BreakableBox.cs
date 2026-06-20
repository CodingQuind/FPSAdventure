using UnityEngine;

public class BreakableBox : MonoBehaviour
{
    public GameObject brokenBoxPrefab, rewardObject;
    public void Break()
    {
        Instantiate(brokenBoxPrefab, transform.position, transform.rotation);
        if (rewardObject != null) Instantiate(rewardObject, transform.position, transform.rotation);
        Destroy(this.gameObject);
    }
}
