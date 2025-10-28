using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

namespace Boss
{
    // This makes sure the GameObject has automatically a NavMeshAgent component added when this script is added.
    [RequireComponent(typeof(NavMeshAgent))]
    public class BossAIPatrol : MonoBehaviour
    {
        [Header("Player Detection")]
        private GameObject _player;

        [Header("Detection Spheres")]
        [SerializeField] private LayerMask _whatIsGround, _whatIsPlayer;

        [Header("Patroling")]

        [Tooltip("Point the boss is walking to")]
        private Vector3 _walkPoint;

        [Tooltip("Is a walk point set for the boss to walk to")]
        private bool _walkPointSet;

        [Tooltip("Range in which the boss will pick a random point to walk to")]
        [SerializeField] private float _walkPointRange;

        [Header("Chasing")]
        [SerializeField] private float _sightRange;
        private bool _playerInSightRange;
        public NavMeshAgent agent;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            _player = GameObject.Find("Player");
        }

        // Update is called once per frame
        private void Update()
        {
            // Check for sight range
            _playerInSightRange = Physics.CheckSphere(transform.position, _sightRange, _whatIsPlayer);

            if (!_playerInSightRange) Patroling();
            if (_playerInSightRange) Chase();
        }
        private void Patroling()
        {
            // If there is no walk point, search for one
            if (!_walkPointSet)
            {
                SearchWalkPoint();
            }
            // If there is a walk point, go to it
            if (_walkPointSet)
            {
                agent.SetDestination(_walkPoint);
            }
            // Distance to walk point
            if (Vector3.Distance(transform.position, _walkPoint) < 1f)
            {
                _walkPointSet = false;
            }
        }
        private void Chase()
        {
            // Chase the player
            agent.SetDestination(_player.transform.position);
        }
        private void SearchWalkPoint()
        {
            // Calculate random point in range
            float randomZ = Random.Range(-_walkPointRange, _walkPointRange);
            float randomX = Random.Range(-_walkPointRange, _walkPointRange);

            // Set walk point to random point
            _walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

            // Check if walk point is on the ground
            if (Physics.Raycast(_walkPoint, Vector3.down, _whatIsGround))
            {
                _walkPointSet = true;
            }
        }
    }
}
