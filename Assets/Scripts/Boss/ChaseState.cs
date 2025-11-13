using BossFight.StateMachine;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BossFight.Boss
{
    public class ChaseState : BaseState
    {
        public override IEnumerator OnStateEnter()
        {
            yield return base.OnStateEnter();

            Debug.Log("Entering Chase State");
        }

        public override IEnumerator OnStateExit()
        {
            yield return base.OnStateExit();

            Debug.Log("Exiting Chase State");
        }

        private void Update()
        {
            if(Keyboard.current.pKey.wasPressedThisFrame)
            {
                p_stateMachine.GoToState<PatrolState>();
            }
        }
    }
}