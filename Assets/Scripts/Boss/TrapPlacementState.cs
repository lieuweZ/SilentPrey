using BossFight.StateMachine;
using System.Collections;
using UnityEngine;

namespace BossFight.Boss
{
    public class TrapPlacementState : BaseState
    {
        [SerializeField]
        private GameObject _bearTrapPrefab;
        
        [SerializeField]
        private float _trapPlacementRadius = 0.5f;
        
        [SerializeField]
        private float _placementDuration = 2f;
        
        private Coroutine _placementCoroutine;
        private Animator _animator;
        
        private protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
        }
        
        public override void RegisterState()
        {
            p_stateMachine.RegisterState(this, true);
        }
        
        public override IEnumerator OnStateEnter()
        {
            Debug.Log("Boss is placing a trap");
            
            if (_animator != null)
            {
                _animator.SetBool("IsPlacingTrap", true);
            }
            
            _placementCoroutine = StartCoroutine(PlaceTrapSequence());
            
            return base.OnStateEnter();
        }
        
        public override IEnumerator OnStateExit()
        {
            if (_animator != null)
            {
                _animator.SetBool("IsPlacingTrap", false);
            }
            
            if (_placementCoroutine != null)
                StopCoroutine(_placementCoroutine);
            
            return base.OnStateExit();
        }
        
        private IEnumerator PlaceTrapSequence()
        {
            yield return new WaitForSeconds(_placementDuration);
            
            PlaceTrap();
            
            p_stateMachine.GoToState<PatrolState>();
        }
        
        private void PlaceTrap()
        {
            Vector3 randomOffset = Random.insideUnitSphere * _trapPlacementRadius;
            randomOffset.y = 0;
            Vector3 trapPosition = transform.position + randomOffset;
            
            Instantiate(_bearTrapPrefab, trapPosition, Quaternion.identity);
            
            Debug.Log("Boss placed trap");
        }
    }
}