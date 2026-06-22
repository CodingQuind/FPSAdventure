using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using static UnityEngine.ParticleSystem;

public class ProjectileBehavior : MonoBehaviour
{
    [SerializeField]
    private float lifeTime = 5f, projectileSpeed = 30f;
    private float timer = 0f;
    public float projectileDamage = 25f;
    public float lerpDuration = 1f;
    public ParticleSystem particles;
    private float lerpTime = 0f;
    private Rigidbody rb;
    [SerializeField]
    private GameObject target = null, owner = null;
    private bool launched = false;
    [SerializeField]
    private AudioClip explosionClip, startClip;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioSource.PlayClipAtPoint(startClip, transform.position, 3f);
        rb = this.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * projectileSpeed, ForceMode.Impulse);
    }

    void Awake()
    {
        audioSource = this.GetComponent<AudioSource>();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > lifeTime)
        {
            Destroy(this.gameObject);
        }
        lerpTime += Time.deltaTime / lerpDuration;
        if (launched)
        {
            float smoothForce = Mathf.Lerp(0f, projectileSpeed, lerpTime);
            Vector3 direction = target != null ? (target.transform.position - transform.position).normalized : transform.forward;
            if (target != null) transform.LookAt(target.transform);
            rb.AddForce(direction * smoothForce);
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if(other.gameObject.TryGetComponent<PlayerStats>(out PlayerStats stats))
            {
                stats.TakeDamage(projectileDamage, owner);
            }
            
        }
        particles.transform.parent = null;
        particles.Stop();
        Destroy(particles.gameObject, particles.main.duration + particles.main.startLifetime.constantMax);
        Explode();
        Destroy(this.gameObject);
    }

    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
    }

    public void Launch()
    {
        launched = true;
    }

    public void SetOwner(GameObject newOwner)
    {
        owner = newOwner;
    }

    public void SetSpeed(int speed) { projectileSpeed = speed; }

    private void Explode()
    {
        AudioSource.PlayClipAtPoint(explosionClip, transform.position);
    }
}

    
