using System;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class Movement : MonoBehaviour
    {
        [SerializeField] 
        private float _walkSpeed = 5f;
        
        [SerializeField]
        private float _runMultiplier = 1.5f;
        
        [SerializeField]
        private float _sneakMultiplier = 0.5f;
        
        [SerializeField]
        private float _acceleration = 20f;
        
        [SerializeField]
        private Transform _visual;
        
        [SerializeField]
        private float _sneakScaleY = 0.5f;
        
        [SerializeField]
        private float _scaleLerpSpeed = 10f;
        
        private Rigidbody _rb;
        private float _defaultScaleY = 1f;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.constraints = RigidbodyConstraints.FreezeRotation;
            
            if (_visual != null)
                _defaultScaleY = _visual.localScale.y;
        }

        private void FixedUpdate()
        {
            float x = Input.GetAxis("Horizontal");
            float y = Input.GetAxis("Vertical");
            float speed = _walkSpeed;
            
            Vector2 input = new Vector2(x, y);
            
            bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);       //Voorkeur?
            bool isSneaking = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);  //Voorkeur?
            
            if (isRunning) speed *= _runMultiplier;
            if (isSneaking) speed *= _sneakMultiplier; 
            
            Vector3 targetVelocity = new Vector3(input.x, 0f, input.y) * speed;
            _rb.linearVelocity = Vector3.MoveTowards(_rb.linearVelocity, targetVelocity, _acceleration * Time.fixedDeltaTime);

            if (_visual != null)
            {
                float targetY = isSneaking ? _sneakScaleY : _defaultScaleY;
                Vector3 s = _visual.localScale;
                s.y = Mathf.Lerp(s.y, targetY, _scaleLerpSpeed * Time.fixedDeltaTime);
                _visual.localScale = s;
            }
        }
        
    }
}
