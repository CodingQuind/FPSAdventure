using Unity.Cinemachine;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private float playerDistance;
    [SerializeField]
    private float chaseRange = 12f, attackRange = 2f, speed = 5f, maxDistance = 20f, wanderRange = 5f;
    private Vector3 homeLoc = Vector3.zero;
    private GameObject player;
    private bool idle = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        homeLoc = transform.position;
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
        playerDistance = Vector3.Distance(transform.position, player.transform.position);
        var homeDistance = Vector3.Distance(transform.position, homeLoc);

        if (playerDistance < chaseRange && homeDistance < maxDistance)
        {
            idle = false;
            transform.LookAt(player.transform.position);
            if (playerDistance < attackRange)
            {
                //Attack player
                Debug.Log("Attacking player");

            }
            else
            {
                //Chase player
                Move(transform.position, player.transform.position);
            }
        }
        else if (idle)
        {
            // Find a new wander location every 25 frames otherise continue to the current one
            if (Random.Range(0f,10000f) < 25) Wander(true); else Wander(false);
        }
        else
        {
            GoHome();
        } 
    }
    // Move towards the home location and look at it, once we are there set idle to true and reset the wander location
    private void GoHome()
    {
        Debug.Log("Returning to home location");
        Move(transform.position, homeLoc);
        transform.LookAt(homeLoc);
        if (transform.position - homeLoc == Vector3.zero)
        {
            idle = true;
            wanderLoc = transform.position;
        }
    }

    private void Move(Vector3 source, Vector3 dest)
    {
        transform.LookAt(dest);
        transform.position = Vector3.MoveTowards(source, dest, Time.deltaTime * speed);
    }

    private Vector3 wanderLoc = Vector3.zero;
    private void Wander(bool newLocation)
    {
        if (newLocation)
        {
            wanderLoc = new Vector3(transform.position.x + Random.Range(-wanderRange, wanderRange),
                                        transform.position.y,
                                        transform.position.z + Random.Range(-wanderRange, wanderRange));
            Move(transform.position, wanderLoc);

        }
        else if (wanderLoc != Vector3.zero)
        {
            Move(transform.position, wanderLoc);
        }

    }
}
