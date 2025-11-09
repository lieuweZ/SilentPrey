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
        
        private Rigidbody _rigidbody;
        private PlayerInputParser _input;
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            _input = GetComponent<PlayerInputParser>();
        }

        private void FixedUpdate()
        {
            ApplyMovement();
        }

        private float GetSpeed()
        {
            float speed = _walkSpeed;
            
            if (_input.IsCrouching) 
                speed *= _crouchMultiplier;
            else if (_input.IsSprinting) 
                speed *= _sprintMultiplier;
            
            return speed;
        }

        private void ApplyMovement()
        {
            Vector2 move = _input.MoveDirection;
            float speed = GetSpeed();

            Vector3 cameraForward = UnityEngine.Camera.main.transform.forward;
            Vector3 cameraRight = UnityEngine.Camera.main.transform.right;
            cameraForward.y = 0;
            cameraRight.y = 0;
            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 moveDirection = (cameraForward * move.y + cameraRight * move.x).normalized;

            Vector3 current = _rigidbody.linearVelocity;
            Vector3 currentHorizontal = new Vector3(current.x, 0, current.z);

            Vector3 targetHorizontal = moveDirection * speed;
            
            float step = _acceleration * Time.fixedDeltaTime;
            Vector3 nextHorizontal = Vector3.MoveTowards(currentHorizontal, targetHorizontal, step);
            
            _rigidbody.linearVelocity = new Vector3(nextHorizontal.x, current.y, nextHorizontal.z);
        }
    }
}
