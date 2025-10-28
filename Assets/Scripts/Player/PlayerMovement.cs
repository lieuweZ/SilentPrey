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
            
            Vector3 current = _rigidbody.linearVelocity;
            Vector2 currentHorizontal = new Vector2(current.x, current.z);
            
            Vector2 targetHorizontal = move * speed;
            
            float step = _acceleration * Time.fixedDeltaTime;
            Vector2 nextHorizontal = Vector2.MoveTowards(currentHorizontal, targetHorizontal, step);
            
            _rigidbody.linearVelocity = new Vector3(nextHorizontal.x, current.y, nextHorizontal.y);
        }
    }
}
