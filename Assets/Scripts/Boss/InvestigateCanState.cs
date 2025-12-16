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
            // Check for player in sight 
            if (_playerInSightDetector.IsPlayerInSight())
            {
                Debug.Log("InvestigateCanState: Player detected, switching to ChaseState");

                MarkCanAsInvestigated(_canLandingPos);
                _canLandingDetector.ClearDetection();

                p_stateMachine.GoToState<ChaseState>();
                return;
            }

            // Check if still detecting a can
            if (_canLandingDetector.TryDetectLandedCan(out Vector3 landingPosition))
            {
                _canLandingPos = landingPosition;

                // Check if reached the can
                if (Vector3.Distance(transform.position, _canLandingPos) <= 3f)
                {
                    // Mark the can as investigated so it won't be detected again
                    MarkCanAsInvestigated(_canLandingPos);
                    _canLandingDetector.ClearDetection();

                    Debug.Log("InvestigateCanState: Reached can, marked as investigated, returning to patrol");
                    p_stateMachine.GoToState<PatrolState>();
                    return;
                }

                return;
            }

            p_stateMachine.GoToState<PatrolState>();
        }

        private void InvestigateCan()
        {
            _navMeshAgent.SetDestination(_canLandingPos);
        }

        private void MarkCanAsInvestigated(Vector3 position)
        {
            Collider[] hits = Physics.OverlapSphere(position, 3f);
            foreach (var hit in hits)
            {
                Player.CanProjectile canProjectile = hit.GetComponent<Player.CanProjectile>();
                if (canProjectile != null)
                {
                    canProjectile.MarkAsInvestigated();
                    Debug.Log("InvestigateCanState: Marked can as investigated");
                    break;
                }
            }
        }
    }
}