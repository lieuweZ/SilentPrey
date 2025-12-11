using UnityEngine;
using Unity.Cinemachine;
using BossFight.InputParser;

namespace BossFight.Camera
{
    [RequireComponent(typeof(PlayerInputParser), typeof(Rigidbody))]
    public class CameraBobbing : MonoBehaviour
    {
        [SerializeField]
        private float _cameraHeight = 1.7f;
        
        [SerializeField]
        private float _idleBobbingSpeed = 1f;
        
        [SerializeField]
        private float _idleBobbingAmount = 0.01f;
        
        [SerializeField]
        private float _walkBobbingSpeed = 14f;
        
        [SerializeField]
        private float _walkBobbingAmount = 0.05f;
        
        [SerializeField]
        private float _sprintBobbingSpeed = 18f;
        
        [SerializeField]
        private float _sprintBobbingAmount = 0.1f;
        
        [SerializeField]
        private float _crouchBobbingSpeed = 10f;
        
        [SerializeField]
        private float _crouchBobbingAmount = 0.03f;
        
        [SerializeField]
        private CinemachineCamera _cinemachineCamera;
        
        private PlayerInputParser _input;
        private Rigidbody _rigidbody;
        private float _timer;
        private Vector3 _originalPosition;
        
        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            ApplyCameraBobbing();
        }

        void ApplyCameraBobbing()
        {
            if (_cinemachineCamera == null)
                return;

            float speed = new Vector3(_rigidbody.linearVelocity.x, 0, _rigidbody.linearVelocity.z).magnitude;
            bool isMoving = speed > 0.1f;

            float bobbingSpeed;
            float bobbingAmount;

            if (!isMoving)
            {
                // Idle
                bobbingSpeed = _idleBobbingSpeed;
                bobbingAmount = _idleBobbingAmount;
            }
            else if (_input.IsCrouching)
            {
                // Crouch
                bobbingSpeed = _crouchBobbingSpeed;
                bobbingAmount = _crouchBobbingAmount;
            }
            else if (_input.IsSprinting)
            {
                // Sprint
                bobbingSpeed = _sprintBobbingSpeed;
                bobbingAmount = _sprintBobbingAmount;
            }
            else
            {
                // Walk
                bobbingSpeed = _walkBobbingSpeed;
                bobbingAmount = _walkBobbingAmount;
            }

            _timer += Time.deltaTime * bobbingSpeed;

            float y = Mathf.Sin(_timer) * bobbingAmount;
            float x = Mathf.Cos(_timer * 0.5f) * bobbingAmount * 0.5f;

            _cinemachineCamera.transform.localPosition = new Vector3(x, _cameraHeight + y, 0);
        }
    }
}