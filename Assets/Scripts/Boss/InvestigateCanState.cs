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
        private Player.CanProjectile _targetCan;

        private protected override void Awake()
        {
            base.Awake();

            _navMeshAgent = GetComponent<NavMeshAgent>();
            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
            _canLandingDetector = GetComponent<CanLandingDetector>();
        }

        public override IEnumerator OnStateEnter()
        {
            // Try to find and mark the can immediately when entering the state
            if (_canLandingDetector.TryDetectLandedCan(out Vector3 landingPosition))
            {
                _canLandingPos = landingPosition;
                _targetCan = FindCanAtPosition(_canLandingPos);
                
                // Mark it immediately to prevent re-detection while investigating
                if (_targetCan != null)
                {
                    _targetCan.MarkAsInvestigated();
                    Debug.Log("InvestigateCanState: Marked can as investigated on state enter");
                }
            }

            return base.OnStateEnter();
        }

        public override IEnumerator OnStateExit()
        {
            _navMeshAgent.ResetPath();
            _targetCan = null;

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

                _canLandingDetector.ClearDetection();

                p_stateMachine.GoToState<ChaseState>();
                return;
            }

            // Check if reached the can
            if (Vector3.Distance(transform.position, _canLandingPos) <= 3f)
            {
                _canLandingDetector.ClearDetection();

                Debug.Log("InvestigateCanState: Reached can, returning to patrol");
                p_stateMachine.GoToState<PatrolState>();
                return;
            }
        }

        private void InvestigateCan()
        {
            _navMeshAgent.SetDestination(_canLandingPos);
        }

        private Player.CanProjectile FindCanAtPosition(Vector3 position)
        {
            Collider[] hits = Physics.OverlapSphere(position, 3f);
            foreach (var hit in hits)
            {
                Player.CanProjectile canProjectile = hit.GetComponent<Player.CanProjectile>();
                if (canProjectile != null)
                {
                    return canProjectile;
                }
            }
            return null;
        }
    }
}