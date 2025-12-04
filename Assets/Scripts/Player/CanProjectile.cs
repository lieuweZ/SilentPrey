using UnityEngine;

namespace BossFight.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class CanProjectile : MonoBehaviour
    {
        [Header("Physics Settings")]
        [SerializeField]
        private float _bounciness = 0.3f;

        [SerializeField]
        private float _drag = 0.5f;

        [SerializeField]
        private float _angularDrag = 0.5f;

        [Header("Lifetime Settings")]
        [SerializeField]
        private float _lifetime = 10f;

        [Header("Audio")]
        [SerializeField]
        private AudioClip _impactSound;

        [SerializeField]
        private float _minImpactVelocity = 2f;

        private Rigidbody _rigidbody;
        private AudioSource _audioSource;
        private float _spawnTime;
        private bool _hasCollided;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _audioSource = GetComponent<AudioSource>();

            // Configure rigidbody
            _rigidbody.linearDamping = _drag;
            _rigidbody.angularDamping = _angularDrag;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        private void OnEnable()
        {
            _spawnTime = Time.time;
            _hasCollided = false;
        }

        private void Update()
        {
            // Destroy after lifetime expires
            if (Time.time - _spawnTime >= _lifetime)
            {
                Destroy(gameObject);
            }
        }

        public void Launch(Vector3 velocity)
        {
            _rigidbody.linearVelocity = velocity;
            
            // Add some random spin for realism
            _rigidbody.angularVelocity = Random.insideUnitSphere * 5f;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Play impact sound on first collision if velocity is high enough
            if (!_hasCollided && _rigidbody.linearVelocity.magnitude >= _minImpactVelocity)
            {
                _hasCollided = true;
                
                if (_impactSound != null && _audioSource != null)
                {
                    _audioSource.PlayOneShot(_impactSound);
                }
            }

            // Apply bounce based on surface
            float bounce = _bounciness;
            if (collision.gameObject.CompareTag("Ground"))
            {
                bounce *= 0.7f; // Less bouncy on ground
            }

            // Apply custom bounce physics
            Vector3 velocity = _rigidbody.linearVelocity;
            Vector3 normal = collision.contacts[0].normal;
            _rigidbody.linearVelocity = Vector3.Reflect(velocity, normal) * bounce;
        }
    }
}
