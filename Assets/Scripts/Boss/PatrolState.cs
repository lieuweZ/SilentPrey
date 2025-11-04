using BossFight.StateMachine;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BossFight.Boss
{
    public class PatrolState : BaseState
    {
        public override IEnumerator OnStateEnter()
        {
            yield return base.OnStateEnter();

            Debug.Log("Entering Patrol State");
        }

        public override IEnumerator OnStateExit()
        {
            yield return base.OnStateExit();

            Debug.Log("Exiting Patrol State");
        }

        public override void RegisterState()
        {
            p_stateMachine.RegisterState(this, true);
        }

        private void Update()
        {
            if(Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                p_stateMachine.GoToState<ChaseState>();
            }

            if(Keyboard.current.enterKey.wasPressedThisFrame)
            {
                p_stateMachine.GoToState<StunnedState>();
            }
        }
    }
}