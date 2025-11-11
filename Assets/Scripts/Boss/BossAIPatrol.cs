using BossFight.InputParser;
using BossFight.Health;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace BossFight.Boss
{
    // This makes sure the GameObject has automatically a NavMeshAgent component added when this script is added.
    [RequireComponent(typeof(NavMeshAgent), typeof(PlayerInputParser), typeof(HealthScript))]
    public class BossAIPatrol : MonoBehaviour
    {
        [Header("Player Detection")]
        private GameObject _player;

        [Header("Detection Spheres")]
        [Tooltip("Layers that represent the ground and the player")]
        [SerializeField]
        private LayerMask _whatIsGround, _whatIsPlayer;

        //Point the boss is walking to
        private Vector3 _walkPoint;

         private PlayerInputParser _input;

        //Is a walk point set for the boss to walk to.
        private bool _isWalkPointSet;

        [Header("Patrolling")]

        [Tooltip("Range in which the boss will pick a random point to walk to")]
        [SerializeField]
        private float _walkPointRange;

        [Header("Chasing")]

        [Tooltip("Range in which te boss will notice the player and start chasing")]
        [SerializeField]
        private float _sightRange;
        private bool _isPlayerInSightRange;

        [Header("Attacking")]
        [Tooltip("AttackRange in which te boss will notice the player and start Attacking")]

        [SerializeField]
        private float _attackTriggerRange = 5f;
        private float _stopDistanceToAttack = 1f;
        private bool _isPlayerInAttackRange;
        private NavMeshAgent _agent;

        // Awake is called when the script instance is being loaded
        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _player = GameObject.Find("Player");
        }

        // Update is called once per frame
        private void Update()
        {
            // Check for sight - and AttackRange
            _isPlayerInSightRange = Physics.CheckSphere(transform.position, _sightRange, _whatIsPlayer);
            _isPlayerInAttackRange = Physics.CheckSphere(transform.position, _attackTriggerRange, _whatIsPlayer);

            if (!_isPlayerInSightRange && !_isPlayerInAttackRange)
                Patrolling();

            else if (_isPlayerInSightRange && !_isPlayerInAttackRange)
                ChasePlayer();

            else AttackPlayer();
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
                _isWalkPointSet = true;
            }
        }

        private void Patrolling()
        {
            // If there is no walk point, search for one
            if (!_isWalkPointSet)
            {
                SearchWalkPoint();
            }
            // If there is a walk point, go to it
            if (_isWalkPointSet)
            {
                _agent.SetDestination(_walkPoint);

            }
            // Distance to walk point
            if (Vector3.Distance(transform.position, _walkPoint) < 1f)
            {
                _isWalkPointSet = false;
            }
        }

        private void ChasePlayer()
        {
            // Chase the player
            _agent.SetDestination(_player.transform.position);

        }

        private void AttackPlayer()
        {
            // Check if in attack range
            if (Vector3.Distance(transform.position, _player.transform.position) <= _stopDistanceToAttack)
            {
                // Stop moving and LookAt Player
                _agent.SetDestination(transform.position);
                transform.LookAt(_player.transform);

                // Attack player, because your are in range (Do damage).
            }
            else
            {
                // Start moving to player again
                _agent.SetDestination(_player.transform.position);
            }
        }

    }
}
