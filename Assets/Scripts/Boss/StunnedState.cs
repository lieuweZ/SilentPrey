using BossFight.StateMachine;
using System.Collections;
using UnityEngine;

namespace BossFight.Boss
{
    public class StunnedState : BaseState
    {
        [SerializeField]
        private float _stunDuration = 3f;

        public override IEnumerator OnStateEnter()
        {
            Debug.Log("Stunned state entered");

            yield return new WaitForSeconds(_stunDuration);

            yield return base.OnStateEnter();
        }

        public override IEnumerator OnStateExit()
        {
            Debug.Log("Stunned state exited");

            yield return base.OnStateExit();
        }

        private void Update()
        {
            CheckTransitionConditions();
        }

        private void CheckTransitionConditions()
        {
            if(p_stateMachine.IsInTransition)
                return;

            p_stateMachine.GoToState<PatrolState>();
        }
    }
}