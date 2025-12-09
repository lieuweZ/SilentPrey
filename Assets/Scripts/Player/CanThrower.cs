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

        private PlayerInputParser _input;
        private CanInventory _canInventory;
        private float _chargeStartTime;
        private bool _isAiming;
        private float _currentCharge;

        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            _canInventory = GetComponent<CanInventory>();

            // Auto-assign camera if not set
            if (_playerCamera == null)
                _playerCamera = UnityCamera.main;

            // Setup throw point if not assigned
            if (_throwPoint == null)
                _throwPoint = _playerCamera.transform;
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
                UpdateCharge();
        }

        private void StartAiming()
        {
            // Can only aim if we have cans in inventory
            if (_canInventory.CanCount > 0)
            {
                _isAiming = true;
                _chargeStartTime = Time.time;
            }
        }

        private void UpdateCharge()
        {
            float chargeTime = Time.time - _chargeStartTime;
            _currentCharge = Mathf.Clamp01(chargeTime / _maxChargeTime);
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

            // Spawn and throw the can
            Vector3 spawnPosition = _throwPoint.position + _playerCamera.transform.forward * 0.5f;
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
