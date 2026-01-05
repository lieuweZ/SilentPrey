using UnityEngine;
using BossFight.InputParser;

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
        private Vector3 _trajectoryOffset = new Vector3(0.5f, -0.2f, 0f);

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
                // Calculate start position with right offset
                Vector3 rightOffset = _playerCamera.transform.right * _trajectoryOffset.x;
                Vector3 upOffset = _playerCamera.transform.up * _trajectoryOffset.y;
                Vector3 forwardOffset = _playerCamera.transform.forward * _trajectoryOffset.z;

                Vector3 startPosition = _throwPoint.position + rightOffset + upOffset + forwardOffset + _playerCamera.transform.forward * 1f;
                Vector3 throwVelocity = CalculateThrowVelocity();
                _trajectoryVisualizer.UpdateTrajectory(startPosition, throwVelocity);
            }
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

            // Spawn and throw the can
            Vector3 spawnPosition = _throwPoint.position + _playerCamera.transform.forward * 1f;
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

