using UnityEngine;
using UnityEngine.AI;

// This makes sure the GameObject has automatically a NavMeshAgent component added when this script is added.
[RequireComponent(typeof(NavMeshAgent))]
public class BossAIPatrol : MonoBehaviour
{
    [Header("Player Detection")]
    private GameObject player;

    [Header("Detection Spheres")]
    [SerializeField] private LayerMask whatIsGround, whatIsPlayer;

    [Header("Patroling")]

    [Tooltip("Point the boss is walking to")]
    [SerializeField] private Vector3 walkPoint;

    [Tooltip("Is a walk point set for the boss to walk to")]
    [SerializeField] private bool walkPointSet;

    [Tooltip("Range in which the boss will pick a random point to walk to")]
    [SerializeField] private float walkPointRange;
    public NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        Patroling();
    }

    void Patroling()
    {
        // If there is no walk point, search for one
        if (!walkPointSet)
        {
            SearchWalkPoint();
        }
        // If there is a walk point, go to it
        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }
        // Distance to walk point
        if (Vector3.Distance(transform.position, walkPoint) < 10f)
        {
            walkPointSet = false;
        }
    }
    void SearchWalkPoint()
    {
        // Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        // Set walk point to random point
        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        // Check if walk point is on the ground
        if (Physics.Raycast(walkPoint, Vector3.down, whatIsGround))
        {
            walkPointSet = true;
        }
    }
}
