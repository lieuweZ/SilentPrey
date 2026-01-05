using BossFight.StateMachine;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
    [RequireComponent(typeof(NavMeshAgent), typeof(PlayerInSightDetector))]
    public class ChaseState : BaseState
    {
        [Header("Player Detection")]
        [SerializeField]
        private GameObject _player;

        private NavMeshAgent _navMeshAgent;
        private PlayerInSightDetector _playerInSightDetector;
        private Animator _animator;

        private protected override void Awake()
        {
            base.Awake();

            _navMeshAgent = GetComponent<NavMeshAgent>();
            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
            _animator = GetComponentInChildren<Animator>();
        }

        public override IEnumerator OnStateExit()
        {
            _navMeshAgent.ResetPath();

            return base.OnStateExit();
        }

        private void Update()
        {
            CheckStateTransitions();
            Chase();
        }

        private void CheckStateTransitions()
        {
            if (_playerInSightDetector.IsPlayerInSight())
                return;
            
            _animator.SetBool("InSight", false);

            p_stateMachine.GoToState<PatrolState>();
        }

        private void Chase()
        {
            if (_player != null)
                _navMeshAgent.SetDestination(_player.transform.position);
            if (_animator != null)
                _animator.SetBool("InSight", true);
        }
    }
}

