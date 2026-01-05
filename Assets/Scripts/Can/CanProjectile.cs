using System;
using System.Collections.Generic;
using UnityEngine;

namespace BossFight.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class CanProjectile : MonoBehaviour
    {
        // Static event that fires when a can lands with sufficient velocity
        public static event Action<Vector3, CanProjectile> OnCanLanded;

        [Header("Physics Settings")]
        [SerializeField]
        private float _bounciness = 0.3f;

        [SerializeField]
        private float _drag = 0.1f;

        [SerializeField]
        private float _angularDrag = 0.05f;

        [Header("Pickup Settings")]
        [SerializeField]
        private float _pickupRadius = 1f;

        [SerializeField]
        private LayerMask _playerLayer;

        [SerializeField]
        private float _pickupDelay = 0.5f;

        [Header("Audio")]
        [SerializeField]
        private AudioClip _impactSound;

        [SerializeField]
        private float _minImpactVelocity = 2f;

        private Rigidbody _rigidbody;
        private AudioSource _audioSource;
        private bool _hasCollided;
        private Vector3 _landingPosition;
        private bool _hasBeenInvestigated;
        private float _throwTime;
        private bool _canBePickedUp;

        private bool _isAiming;
        private Vector3 _lastPredictedLandingPoint;
        private bool _hasValidLandingPoint;
        private int _maxDots = 10;

        public bool HasLanded => _hasCollided && !_hasBeenInvestigated;
        public Vector3 LandingPosition => _landingPosition;

        public bool TryGetLandingPosition(out Vector3 position)
        {
            position = _landingPosition;
            return _hasCollided && !_hasBeenInvestigated;
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _audioSource = GetComponent<AudioSource>();

            // Configure rigidbody
            _rigidbody.useGravity = true;
            _rigidbody.mass = 0.5f;
            _rigidbody.linearDamping = _drag;
            _rigidbody.angularDamping = _angularDrag;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        private void OnEnable()
        {
            _hasCollided = false;
            _landingPosition = Vector3.zero;
            _hasBeenInvestigated = false;
            _canBePickedUp = false;
        }

        private void FixedUpdate()
        {
            // Enable pickup after delay
            if (!_canBePickedUp && Time.time >= _throwTime + _pickupDelay)
            {
                _canBePickedUp = true;
            }

            // Only check for pickup after delay has passed
            if (_canBePickedUp)
            {
                CheckForPlayerPickup();
            }
        }

        public void Launch(Vector3 velocity)
        {
            _rigidbody.linearVelocity = velocity;

            // Add some random spin for realism
            _rigidbody.angularVelocity = UnityEngine.Random.insideUnitSphere * 5f;

            // Reset all flags when can is thrown 
            _hasBeenInvestigated = false;
            _hasCollided = false;
            _landingPosition = Vector3.zero;
            _throwTime = Time.time;
            _canBePickedUp = false;
            
            Debug.Log("CanProjectile: Launched - all flags reset, pickup disabled for " + _pickupDelay + " seconds");
        }

        public void ClearLandedState()
        {
            _hasCollided = false;
            _landingPosition = Vector3.zero;
            _hasBeenInvestigated = false;
        }

        public void MarkAsInvestigated()
        {
            _hasBeenInvestigated = true;
            Debug.Log("CanProjectile: Marked as investigated");
        }

        private void CheckForPlayerPickup()
        {
            // Use OverlapSphere to detect nearby players
            Collider[] hits = Physics.OverlapSphere(transform.position, _pickupRadius, _playerLayer);

            foreach (var hit in hits)
            {
                CanInventory inventory = hit.GetComponent<CanInventory>();
                if (inventory != null)
                {
                    inventory.AddCan();
                    Destroy(gameObject);
                    Debug.Log("Can picked up via OverlapSphere");
                    return;
                }
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Play impact sound on first collision if velocity is high enough
            if (!_hasCollided && _rigidbody.linearVelocity.magnitude >= _minImpactVelocity)
            {
                _hasCollided = true;
                _landingPosition = collision.contacts[0].point;
                Debug.Log($"CanProjectile: Impact sound played on collision. Landing position: {_landingPosition}");

                if (_impactSound != null && _audioSource != null)
                {
                    _audioSource.PlayOneShot(_impactSound);
                }

                // Fire the static event to notify to the bass that the can has landed
                OnCanLanded?.Invoke(_landingPosition, this);
                Debug.Log($"CanProjectile: OnCanLanded event fired for position {_landingPosition}");
            }

            Vector3 velocity = _rigidbody.linearVelocity;
            Vector3 normal = collision.contacts[0].normal;
            _rigidbody.linearVelocity = Vector3.Reflect(velocity, normal) * _bounciness;
        }
    }
}