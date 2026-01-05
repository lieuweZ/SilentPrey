using BossFight.StateMachine;
using System.Collections;
using UnityEngine;

namespace BossFight.Boss
{
    [RequireComponent(typeof(PlayerInSightDetector))]
    public class TurnAroundState : BaseState
    {
        [SerializeField]
        private float _turnDuration = 1f;

        [SerializeField]
        private float _turnAroundAnimationTime = 3f;

        private PlayerInSightDetector _playerInSightDetector;
        private Coroutine _turnAroundCoroutine;
        private Animator _animator;

        private protected override void Awake()
        {
            base.Awake();

            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
            _animator = GetComponentInChildren<Animator>();
        }

        public override IEnumerator OnStateEnter()
        {
            if (_animator != null)
                _animator.SetBool("IsTurnAround", true);
            
            _turnAroundCoroutine = StartCoroutine(FullTurnAround());

            return base.OnStateEnter();
        }

        public override IEnumerator OnStateExit()
        {
            if (_animator != null)
                _animator.SetBool("IsTurnAround", false);
            
            StopCoroutine(_turnAroundCoroutine);

            return base.OnStateExit();
        }

        private void Update()
        {
            CheckStateTransitions();
        }

        private void CheckStateTransitions()
        {
            if(!_playerInSightDetector.IsPlayerInSight())
                return;

            p_stateMachine.GoToState<ChaseState>();
        }

        private IEnumerator FullTurnAround()
        {
            yield return TurnAround();

            yield return new WaitForSeconds(_turnDuration);

            yield return TurnAround();

            p_stateMachine.GoToState<PatrolState>();
        }

        private IEnumerator TurnAround()
        {
            float timeElapsed = 0;
            float time = 0;
            float initialYRotation = transform.eulerAngles.y;
            float targetYRotation = initialYRotation + 180f;

            while(time < 1)
            {
                timeElapsed += Time.deltaTime;

                time = Mathf.Clamp01(timeElapsed / _turnAroundAnimationTime);
                float newYRotation = Mathf.LerpAngle(initialYRotation, targetYRotation, time);
                transform.rotation = Quaternion.Euler(0, newYRotation, 0);

                yield return null;
            }
        }
    }
}