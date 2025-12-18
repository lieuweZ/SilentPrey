using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BossFight.InputParser
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerInputParser : MonoBehaviour
    {
        public Action<Vector2> OnMove;

        public Action<bool> OnCrouch;

        public Action<bool> OnSprint;

        public Action OnAttack;

        public Action OnThrowStarted;

        public Action OnThrowCanceled;

        public Vector2 MoveDirection { get; private set; }

        public bool IsCrouching { get; private set; }

        public bool IsSprinting { get; private set; }

        public bool IsAiming { get; private set; }

        private PlayerInput _playerInput;

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        private void OnEnable()
        {
            _playerInput.actions["Move"].performed += OnMovePerformed;
            _playerInput.actions["Move"].canceled += OnMoveCanceled;
            _playerInput.actions["Crouch"].performed += OnCrouchPerformed;
            _playerInput.actions["Attack"].performed += OnAttackPerformed;
            _playerInput.actions["Sprint"].performed += OnSprintPerformed;
            _playerInput.actions["Sprint"].canceled += OnSprintCanceled;
            _playerInput.actions["Throw"].started += OnThrowStartedPerformed;
            _playerInput.actions["Throw"].canceled += OnThrowCanceledPerformed;
        }

        private void OnDisable()
        {
            _playerInput.actions["Move"].performed -= OnMovePerformed;
            _playerInput.actions["Move"].canceled -= OnMoveCanceled;
            _playerInput.actions["Crouch"].performed -= OnCrouchPerformed;
            _playerInput.actions["Attack"].performed -= OnAttackPerformed;
            _playerInput.actions["Sprint"].performed -= OnSprintPerformed;
            _playerInput.actions["Sprint"].canceled -= OnSprintCanceled;
            _playerInput.actions["Throw"].started -= OnThrowStartedPerformed;
            _playerInput.actions["Throw"].canceled -= OnThrowCanceledPerformed;
        }

        private void OnThrowStartedPerformed(InputAction.CallbackContext context)
        {
            IsAiming = true;
            OnThrowStarted?.Invoke();
        }

        private void OnThrowCanceledPerformed(InputAction.CallbackContext context)
        {
            IsAiming = false;
            OnThrowCanceled?.Invoke();
        }

        private void OnSprintCanceled(InputAction.CallbackContext context)
        {
            IsSprinting = false;

            OnSprint?.Invoke(IsSprinting);
        }

        private void OnSprintPerformed(InputAction.CallbackContext context)
        {
            IsSprinting = true;

            OnSprint?.Invoke(IsSprinting);
        }

        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            OnAttack?.Invoke();
        }

        private void OnCrouchPerformed(InputAction.CallbackContext context)
        {
            IsCrouching = !IsCrouching;

            OnCrouch?.Invoke(IsCrouching);
        }

        private void OnMoveCanceled(InputAction.CallbackContext context)
        {
            MoveDirection = Vector2.zero;

            OnMove?.Invoke(MoveDirection);
        }

        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            MoveDirection = context.ReadValue<Vector2>();

            OnMove?.Invoke(MoveDirection);
        }
    }
}
