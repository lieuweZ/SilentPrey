using System.Collections;
using UnityEngine;

namespace BossFight.StateMachine
{
    [RequireComponent(typeof(StateMachine))]
    public abstract class BaseState : MonoBehaviour
    {
        private protected StateMachine p_stateMachine;

        private protected virtual void Awake()
        {
            p_stateMachine = GetComponent<StateMachine>();
            RegisterState();
        }

        public virtual IEnumerator OnStateEnter()
        {
            yield return null;
        }

        public virtual IEnumerator OnStateExit()
        {
            yield return null;
        }

        public virtual void RegisterState()
        {
            p_stateMachine.RegisterState(this, false);
        }
    }
}