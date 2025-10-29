using System.Collections;
using UnityEngine;

namespace BossFight.StateMachine
{
    [RequireComponent(typeof(StateMachine))]
    public abstract class BaseState : MonoBehaviour
    {
        private protected StateMachine p_stateMachine;

        private void Awake()
        {
            p_stateMachine = GetComponent<StateMachine>();
            RegisterState();
        }

        public abstract IEnumerator OnStateEnter();

        public abstract IEnumerator OnStateExit();

        public virtual void RegisterState()
        {
            p_stateMachine.RegisterState(this, false);
        }
    }
}