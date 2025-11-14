using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BossFight.StateMachine
{
    public class StateMachine : MonoBehaviour
    {
        public BaseState CurrentState { get; private set; }

        public BaseState TargetState { get; private set; }

        public bool IsInTransition { get; private set; }

        private Dictionary<Type, BaseState> _states = new();

        public void RegisterState(BaseState state, bool isDefault)
        {
            Type type = state.GetType();
            if (_states.ContainsKey(type))
            {
                Debug.LogWarning($"StateMachine: State of type {type} was already registered.");
                return;
            }

            state.enabled = false;

            if(isDefault && TargetState == null)
            {
                StartCoroutine(TransitionToState(state));
            }

            _states.Add(type, state);
        }

        public void UnregisterState(BaseState state)
        {
            UnregisterState(state.GetType());
        }

        public void UnregisterState(Type state)
        {
            if (!_states.ContainsKey(state))
            {
                Debug.LogWarning($"StateMachine: State of type {state} was not found and could not be removed.");
                return;
            }

            if(CurrentState != null && CurrentState.GetType() == state)
            {
                Debug.LogWarning($"StateMachine: Cannot unregister the currently active state of type {state}.");
                return;
            }

            _states.Remove(state);
        }


        public void GoToState<T>() where T : BaseState
        {
            GoToState(typeof(T));
        }

        public void GoToState(Type state)
        {
            if(CurrentState != null && CurrentState.GetType() == state)
            {
                Debug.LogWarning($"StateMachine: State of type {state} is already active.");
                return;
            }

            if(IsInTransition)
            {
                Debug.LogWarning("StateMachine: Cannot transition to a new state while already in transition.");
                return;
            }

            if(!_states.TryGetValue(state, out BaseState targetState))
            {
                Debug.LogWarning($"StateMachine: State of type {state} was not found.");
                return;
            }

            StartCoroutine(TransitionToState(targetState));
        }

        private IEnumerator TransitionToState(BaseState targetState)
        {
            IsInTransition = true;

            TargetState = targetState;

            if(CurrentState != null)
            {
                CurrentState.enabled = false;
                yield return CurrentState.OnStateExit();
            }

            CurrentState = TargetState;

            yield return CurrentState.OnStateEnter();

            CurrentState.enabled = true;

            IsInTransition = false;
        }
    }
}