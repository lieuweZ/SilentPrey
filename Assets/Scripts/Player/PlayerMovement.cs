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
            Vector2 move = _input.MoveDirection; //parser input
            
            float speed = _walkSpeed;
            if (_input.IsSprinting)
                speed *= _sprintMultiplier;
            if (_input.IsCrouching)
                speed *= _crouchMultiplier;
            
            Vector3 desiredXZ = new Vector3(move.x, 0, move.y) * speed;
            
            //Velocity waardes
            Vector3 currentVelocity = _rigidbody.linearVelocity;
            Vector2 currentHorizonalVelocity = new Vector2(currentVelocity.x, currentVelocity.z);
            Vector2 targetVerticalVelocity = new Vector2(desiredXZ.x, desiredXZ.z);
            
            Vector2 nextHorizonalVelocity = Vector2.MoveTowards(currentHorizonalVelocity, targetVerticalVelocity, _acceleration * Time.fixedDeltaTime);
            
            _rigidbody.linearVelocity = new Vector3(nextHorizonalVelocity.x, currentVelocity.y, nextHorizonalVelocity.y);
        }
    }
}
