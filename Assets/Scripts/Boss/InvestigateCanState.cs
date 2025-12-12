using BossFight.StateMachine;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
    [RequireComponent(typeof(NavMeshAgent), typeof(PlayerInSightDetector), typeof(CanLandingDetector))]
    public class InvestigateCanState : BaseState
    {
        private NavMeshAgent _navMeshAgent;
        private PlayerInSightDetector _playerInSightDetector;
        private CanLandingDetector _canLandingDetector;
        private Vector3 _canLandingPos;

        private protected override void Awake()
        {
            base.Awake();

            _navMeshAgent = GetComponent<NavMeshAgent>();
            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
            _canLandingDetector = GetComponent<CanLandingDetector>();
        }

        public override IEnumerator OnStateExit()
        {
            _navMeshAgent.ResetPath();

            return base.OnStateExit();
        }

        private void Update()
        {
            CheckStateTransitions();
            InvestigateCan();
        }

        private void CheckStateTransitions()
        {
            // Check for player in sight first - higher priority
            if (_playerInSightDetector.IsPlayerInSight())
            {
                p_stateMachine.GoToState<ChaseState>();
                return;
            }

            // Check if still detecting a can
            if (_canLandingDetector.TryDetectLandedCan(out Vector3 landingPosition))
            {
                _canLandingPos = landingPosition;

                // Check if reached the can
                if (Vector3.Distance(transform.position, _canLandingPos) <= 2f)
                {
                    // Clear the can's landed state so it won't be detected again
                    ClearCanAtPosition(_canLandingPos);
                    _canLandingDetector.ClearDetection();

                    Debug.Log("InvestigateCanState: Reached can, returning to patrol");
                    p_stateMachine.GoToState<PatrolState>();
                    return;
                }

                return;
            }

            // No can detected anymore, return to patrol
            p_stateMachine.GoToState<PatrolState>();
        }

        private void InvestigateCan()
        {
            _navMeshAgent.SetDestination(_canLandingPos);
        }

        private void ClearCanAtPosition(Vector3 position)
        {
            Collider[] hits = Physics.OverlapSphere(position, 3f);
            foreach (var hit in hits)
            {
                Player.CanProjectile canProjectile = hit.GetComponent<Player.CanProjectile>();
                if (canProjectile != null && canProjectile.HasLanded)
                {
                    canProjectile.ClearLandedState();
                    Debug.Log("InvestigateCanState: Cleared landed state of can");
                    break;
                }
            }
        }
    }
}