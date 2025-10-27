using System;
using UnityEngine;
using BossFight.InputParser;

namespace BossFight.Player
{
    [RequireComponent(typeof(PlayerInputParser))]
    public class PlayerCrouchScaler : MonoBehaviour
    {
        [SerializeField]
        private Transform _playerModel;

        [SerializeField]
        private Transform _pivot;
        
        [SerializeField]
        private float _crouchY = 0.5f;
        
        [SerializeField]
        private float _lerpSpeed = 10f;
        
        private PlayerInputParser _input;
        private float _defaultY = 1f;
        private float _targetY = 0.5f;

        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            _defaultY = _playerModel.localScale.y;
            _targetY = _defaultY;
        }

        private void OnEnable()
        {
            _input.OnCrouch += HandleCrouch;
            HandleCrouch(_input.IsCrouching);
        }

        private void OnDisable()
        {
            _input.OnCrouch -= HandleCrouch;
            
        }

        private void Update()
        {
            ApplyCrouch();
        }

        private void HandleCrouch(bool isCrouching)
        {
            _targetY = isCrouching ? _crouchY : _defaultY;
        }

        private void ApplyCrouch()
        {
            Vector3 scale = _pivot.localScale;
            scale.y = Mathf.Lerp(scale.y, _targetY, _lerpSpeed * Time.deltaTime);
            _pivot.localScale = scale;
        }
    }
}