using BossFight.InputParser;
using BossFight.Player;
using UnityEngine;
using UnityCamera = UnityEngine.Camera;

namespace BossFight.Player
{
    [RequireComponent(typeof(PlayerInputParser))]
    [RequireComponent(typeof(CanInventory))]
    public class CanThrower : MonoBehaviour
    {
        [SerializeField]
        private GameObject _canPrefab;

        [SerializeField]
        private Transform _throwPoint;

        [SerializeField]
        private UnityCamera _playerCamera;

        [Header("Throw Settings")]
        [SerializeField]
        private float _minThrowForce = 5f;

        [SerializeField]
        private float _maxThrowForce = 20f;

        [SerializeField]
        private float _maxChargeTime = 2f;

        [Header("Trajectory Visualization")]
        [SerializeField]
        private ThrowTrajectoryVisualizer _trajectoryVisualizer;

        [SerializeField]
        [Tooltip("Offset for trajectory start from camera (Right, Up, Forward)")]
        private Vector3 _trajectoryOffset = new Vector3(0.5f, -0.2f, 1f);

        [SerializeField]
        [Tooltip("Layers to check for walls (e.g., Default, Weapons)")]
        private LayerMask _wallCheckMask = ~0;

        private PlayerInputParser _input;
        private CanInventory _canInventory;
        private float _chargeStartTime;
        private bool _isAiming;
        private float _currentCharge;

        public bool IsAiming => _isAiming;
        public float CurrentCharge => _currentCharge;
        public float CurrentThrowForce => Mathf.Lerp(_minThrowForce, _maxThrowForce, _currentCharge);

        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            _canInventory = GetComponent<CanInventory>();

            // Auto-assign camera if not set
            if (_playerCamera == null)
                _playerCamera = UnityCamera.main;

            // Auto-find trajectory visualizer if not assigned
            if (_trajectoryVisualizer == null)
                _trajectoryVisualizer = GetComponent<ThrowTrajectoryVisualizer>();
        }

        private void OnEnable()
        {
            _input.OnThrowStarted += StartAiming;
            _input.OnThrowCanceled += ThrowCan;
        }

        private void OnDisable()
        {
            _input.OnThrowStarted -= StartAiming;
            _input.OnThrowCanceled -= ThrowCan;
        }

        private void Update()
        {
            if (_isAiming)
            {
                UpdateCharge();
                UpdateTrajectoryVisualization();
            }
        }

        private void StartAiming()
        {
            // Can only aim if we have cans in inventory
            if (_canInventory.CanCount > 0)
            {
                _isAiming = true;
                _chargeStartTime = Time.time;

                // Show trajectory
                if (_trajectoryVisualizer != null)
                    _trajectoryVisualizer.ShowTrajectory();
            }
        }

        private void UpdateCharge()
        {
            float chargeTime = Time.time - _chargeStartTime;
            _currentCharge = Mathf.Clamp01(chargeTime / _maxChargeTime);
        }

        private void UpdateTrajectoryVisualization()
        {
            if (_trajectoryVisualizer != null)
            {
                Vector3 startPosition = CalculateSafeSpawnPosition();
                Vector3 throwVelocity = CalculateThrowVelocity();
                _trajectoryVisualizer.UpdateTrajectory(startPosition, throwVelocity);
            }
        }

        /// <summary>
        /// Calculates a safe spawn position for the can.
        /// Uses right-side offset when clear, falls back to center if wall detected.
        /// Uses CAMERA position as base so it automatically updates when crouching.
        /// </summary>
        private Vector3 CalculateSafeSpawnPosition()
        {
            // Use camera position as base - this updates automatically when crouching!
            Vector3 cameraPos = _playerCamera.transform.position;
            
            // Calculate center fallback position (from camera)
            Vector3 centerPosition = cameraPos + _playerCamera.transform.forward * 1f;

            // Calculate desired offset position (to the right) from camera
            Vector3 rightOffset = _playerCamera.transform.right * _trajectoryOffset.x;
            Vector3 upOffset = _playerCamera.transform.up * _trajectoryOffset.y;
            Vector3 forwardOffset = _playerCamera.transform.forward * _trajectoryOffset.z;
            Vector3 offsetPosition = cameraPos + rightOffset + upOffset + forwardOffset;

            // Check if there's a wall between camera and offset position
            Vector3 checkDirection = offsetPosition - cameraPos;
            float checkDistance = checkDirection.magnitude;

            // If offset is very small, just use it
            if (checkDistance < 0.01f)
                return offsetPosition;

            // Raycast to detect walls
            if (Physics.Raycast(cameraPos, checkDirection.normalized, out RaycastHit hit, checkDistance, _wallCheckMask))
            {
                // Wall detected! Use safe center position to prevent glitching
                return centerPosition;
            }

            // No wall, safe to use offset position (shoots from right side)
            return offsetPosition;
        }

        private Vector3 CalculateThrowVelocity()
        {
            float throwForce = Mathf.Lerp(_minThrowForce, _maxThrowForce, _currentCharge);
            Vector3 direction = _playerCamera.transform.forward;
            return direction * throwForce;
        }

        private void ThrowCan()
        {
            if (!_isAiming || _canInventory.CanCount <= 0)
                return;

            _isAiming = false;
            _canInventory.RemoveCan();

            // Hide trajectory
            if (_trajectoryVisualizer != null)
                _trajectoryVisualizer.HideTrajectory();

            // Spawn and throw the can using the same safe position
            Vector3 spawnPosition = CalculateSafeSpawnPosition();
            GameObject canObject = Instantiate(_canPrefab, spawnPosition, Quaternion.identity);
            CanProjectile canProjectile = canObject.GetComponent<CanProjectile>();

            if (canProjectile != null)
            {
                Vector3 throwVelocity = CalculateThrowVelocity();
                canProjectile.Launch(throwVelocity);
            }

            _currentCharge = 0f;
        }
    }
}

