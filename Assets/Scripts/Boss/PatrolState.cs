using BossFight.StateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
    [RequireComponent(typeof(NavMeshAgent), typeof(PlayerInSightDetector))]
    public class PatrolState : BaseState
    {
        [Header("Patrolling")]
        [Tooltip("Range in which the boss will pick a random point to walk to")]
        [SerializeField]
        private float _walkPointRange;

        [Header("Detection Spheres")]
        [Tooltip("Layers that represent the ground")]
        [SerializeField]
        private LayerMask _groundLayer;

        private NavMeshAgent _navMeshAgent;
        private PlayerInSightDetector _playerInSightDetector;
        private Vector3 _walkPoint;
        private bool _isWalkPointSet;

        private protected override void Awake()
        {
            base.Awake();

            _navMeshAgent = GetComponent<NavMeshAgent>();
            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
        }

        public override void RegisterState()
        {
            p_stateMachine.RegisterState(this, true);
        }

        private void Update()
        {
            CheckStateTransitions();
            Patrolling();
        }

        private void CheckStateTransitions()
        {
            if(!_playerInSightDetector.IsPlayerInSight())
                return;

            Debug.Log("speler in zicht.");
            p_stateMachine.GoToState<ChaseState>();
        }

        private void Patrolling()
        {
            // If there is no walk point, search for one
            if(!_isWalkPointSet)
            {
                SearchWalkPoint();
            }
            // If there is a walk point, go to it
            if(_isWalkPointSet)
            {
                _navMeshAgent.SetDestination(_walkPoint);
            }
            // Distance to walk point
            if(Vector3.Distance(transform.position, _walkPoint) < 1f)
            {
                _isWalkPointSet = false;
            }
        }

        private void SearchWalkPoint()
        {
            // Calculate random point in range
            float randomZ = Random.Range(-_walkPointRange, _walkPointRange);
            float randomX = Random.Range(-_walkPointRange, _walkPointRange);

            // Set walk point to random point
            _walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

            // Check if walk point is on the ground
            if(Physics.Raycast(_walkPoint, Vector3.down, _groundLayer))
            {
                _isWalkPointSet = true;
            }
        }
    }
}