using System;
using Unity.VisualScripting;
using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    [SerializeField]
    private float lifeTime = 5f, projectileSpeed = 30f;
    private float timer = 0f;
    public float projectileDamage = 25f;
    public float lerpDuration = 1f;

    private float lerpTime = 0f;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * projectileSpeed, ForceMode.Impulse);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > lifeTime)
        {
            Destroy(this.gameObject);
        }
        lerpTime += Time.deltaTime / lerpDuration;

        // Smoothly interpolate force magnitude
        float smoothForce = Mathf.Lerp(0f, projectileSpeed, lerpTime);

        // Apply force along forward direction
        rb.AddForce(transform.forward * smoothForce, ForceMode.Force);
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
