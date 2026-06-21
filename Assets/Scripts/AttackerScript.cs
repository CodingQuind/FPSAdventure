using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;

public class AttackerScript : MonoBehaviour
{
    private float playerDistance;
    [SerializeField]
    private float attackRange = 2f, speed = 5f;
    private GameObject player;
    [SerializeField]
    private float attackRate = 5f, attackTimer = 0f, damage = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {

        playerDistance = Vector3.Distance(transform.position, player.transform.position);

        transform.LookAt(player.transform.position);
        if (playerDistance < attackRange) Attack();
        else
        {
            //Pursure Player
            Move(transform.position, player.transform.position);
        }
    }
    
    // Move towards the home location and look at it, once we are there set idle to true and reset the wander location
 

    private void Move(Vector3 source, Vector3 dest)
    {
        transform.LookAt(dest);
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
     
        agent.destination = player.transform.position;
    }

    private void Attack()
    {
        if (attackTimer <= 0f)
        {
            Debug.Log("Attacking player");
            player.GetComponent<PlayerStats>().TakeDamage(damage);
            attackTimer = attackRate;
        }
        else
        {
            attackTimer -= Time.deltaTime;
        }
    }

}
