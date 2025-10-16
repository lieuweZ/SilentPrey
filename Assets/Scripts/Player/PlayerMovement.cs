using UnityEngine;
using BossFight.InputParser;

namespace BossFight.Player
{
    [RequireComponent(typeof(Rigidbody), typeof(PlayerInputParser))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] 
        private float _walkSpeed = 5f;
        
        [SerializeField]
        private float _sprintMultiplier = 1.5f;
        
        [SerializeField]
        private float _crouchMultiplier = 0.5f;
        
        [SerializeField]
        private float _acceleration = 20f;
        
        [SerializeField]
        private Transform _playerModel;
        
        [SerializeField]
        private float _crouchScaleY = 0.5f;
        
        [SerializeField]
        private float _scaleLerpSpeed = 10f;
        
        private Rigidbody _rigidbody;
        private PlayerInputParser _input;
        
        private Vector2 _moveInput;
        private bool _isSprinting;
        private bool _isCrouching;
        private float _defaultScaleY = 1f;
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            
            _input = GetComponent<PlayerInputParser>();
            
            if (_playerModel != null)
                _defaultScaleY = _playerModel.localScale.y;
        }

        private void OnEnable() //subscribe
        {
           _input.OnMove += OnMove;
           _input.OnSprint += OnSprint;
           _input.OnCrouch += OnCrouch;
        }

        private void OnDisable() //unsubscribe 
        { 
            _input.OnMove -= OnMove;
            _input.OnSprint -= OnSprint;
            _input.OnCrouch -= OnCrouch;
        }
        
        private void OnMove(Vector2 dir) => _moveInput = dir;
        private void OnSprint(bool isSprinting) => _isSprinting = isSprinting;
        private void OnCrouch(bool isCrouching) => _isCrouching = isCrouching;

        private void FixedUpdate()
        {
            float speed = _walkSpeed;
            
            if (_isSprinting) speed *= _sprintMultiplier;
            if (_isCrouching) speed *= _crouchMultiplier; 
            
            Vector3 targetVelocity = new Vector3(_moveInput.x, 0f, _moveInput.y) * speed;
            _rigidbody.linearVelocity = Vector3.MoveTowards(_rigidbody.linearVelocity, targetVelocity, _acceleration * Time.fixedDeltaTime);

            if (_playerModel != null)
            {
                float targetY = _isCrouching ? _crouchScaleY : _defaultScaleY;
                Vector3 scale = _playerModel.localScale;
                scale.y = Mathf.Lerp(scale.y, targetY, _scaleLerpSpeed * Time.fixedDeltaTime);
                _playerModel.localScale = scale;
            }
        }
    }
}
