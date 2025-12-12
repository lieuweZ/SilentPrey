using BossFight.InputParser;
using BossFight.Player;
using BossFight.StateMachine;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
    [RequireComponent(typeof(NavMeshAgent), typeof(PlayerInSightDetector), typeof(CanLandingDetector))]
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

        [Header("Turn around interval settings")]

        [SerializeField]
        private float _minTurnAroundInterval = 15f;

        [SerializeField]
        private float _maxTurnAroundInterval = 30f;

        private NavMeshAgent _navMeshAgent;
        private PlayerInSightDetector _playerInSightDetector;
        private CanLandingDetector _canLandingDetector;
        private Vector3 _walkPoint;
        private bool _isWalkPointSet;
        private float _nextTurnAroundInterval;
        private float _turnAroundIntervalTime;

        private protected override void Awake()
        {
            base.Awake();

            _navMeshAgent = GetComponent<NavMeshAgent>();
            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
            _canLandingDetector = GetComponent<CanLandingDetector>();

            CalculateNewTurnAroundInterval();
        }

        public override void RegisterState()
        {
            p_stateMachine.RegisterState(this, true);
        }

        public override IEnumerator OnStateExit()
        {
            _navMeshAgent.ResetPath();
            _isWalkPointSet = false;

            return base.OnStateExit();
        }

        private void Update()
        {
            CheckStateTransitions();
            Patrolling();
            CheckTurnAround();
        }

        private void CheckStateTransitions()
        {
            // Check for player in sight first
            if (_playerInSightDetector.IsPlayerInSight())
            {
                p_stateMachine.GoToState<ChaseState>();
                return;
            }

            // Check for landed cans
            if (_canLandingDetector.TryDetectLandedCan(out Vector3 landingPosition))
            {
                Debug.Log($"PatrolState: Detected landed can at {landingPosition}. Switching to CanState.");
                p_stateMachine.GoToState<InvestigateCanState>();
                return;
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
                _navMeshAgent.SetDestination(_walkPoint);
            }
            // Distance to walk point
            if (Vector3.Distance(transform.position, _walkPoint) < 1f)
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
            if (Physics.Raycast(_walkPoint, Vector3.down, _groundLayer))
            {
                _isWalkPointSet = true;
            }
        }

        private void CheckTurnAround()
        {
            _turnAroundIntervalTime += Time.deltaTime;

            if (_turnAroundIntervalTime < _nextTurnAroundInterval)
                return;

            p_stateMachine.GoToState<TurnAroundState>();

            CalculateNewTurnAroundInterval();
        }

        private void CalculateNewTurnAroundInterval()
        {
            _nextTurnAroundInterval = Random.Range(_minTurnAroundInterval, _maxTurnAroundInterval);
            _turnAroundIntervalTime = 0f;
        }

    }
}