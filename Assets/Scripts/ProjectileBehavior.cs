using Unity.VisualScripting;
using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    [SerializeField]
    private float lifeTime = 5f, projectileSpeed = 30f;
    private float timer = 0f;
    public float projectileDamage = 25f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var rb = this.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * projectileSpeed, ForceMode.Impulse);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > lifeTime)
        {
            Destroy(this.gameObject);
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if(other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats stats))
            {
                stats.TakeDamage(projectileDamage);
            }
            
        }
        Destroy(this.gameObject);
    }
}
