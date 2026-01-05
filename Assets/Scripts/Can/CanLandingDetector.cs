using BossFight.Player;
using UnityEngine;

namespace BossFight.Boss
{
    public class CanLandingDetector : MonoBehaviour
    {
        [Header("Can Detection")]
        [Tooltip("Minimum velocity required for the boss to investigate a landed can")]
        [SerializeField]
        private float _minLandingVelocity = 2f;

        [Tooltip("Maximum distance to detect cans")]
        [SerializeField]
        private float _canDetectionRange = 20f;

        [Tooltip("Layers to check for obstructions when detecting cans")]
        [SerializeField]
        private LayerMask _detectionMask;

        [Tooltip("Eye height offset for line of sight checks")]
        [SerializeField]
        private Vector3 _lookFromEye = new Vector3(0f, 1.7f, 0f);

        private Vector3 _lastDetectedCanPosition;
        private bool _hasDetectedCan;
        private CanProjectile _lastDetectedCan;

        public Vector3 LastDetectedCanPosition => _lastDetectedCanPosition;
        public bool HasDetectedCan => _hasDetectedCan;

        private void OnEnable()
        {
            // Subscribe to the can landing event
            CanProjectile.OnCanLanded += OnCanLanded;
        }

        private void OnDisable()
        {
            // Unsubscribe to prevent memory leaks
            CanProjectile.OnCanLanded -= OnCanLanded;
        }

        private void OnCanLanded(Vector3 landingPosition, CanProjectile canProjectile)
        {
            // Store the landing position and mark that we've detected a can
            _lastDetectedCanPosition = landingPosition;
            _lastDetectedCan = canProjectile;
            _hasDetectedCan = true;

            Debug.Log($"CanLandingDetector: Can landed at {landingPosition}, boss will investigate");
        }

        public bool TryDetectLandedCan(out Vector3 landingPosition)
        {
            landingPosition = _lastDetectedCanPosition;

            // Check if we have a detected can and it's still valid (not picked up or investigated)
            if (_hasDetectedCan && _lastDetectedCan != null && _lastDetectedCan.HasLanded)
            {
                // Check if boss can actually see the can
                if (!IsCanInSight(landingPosition, _lastDetectedCan.transform))
                {
                    return false;
                }

                return true;
            }

            // If the can is no longer valid, clear the detection
            if (_hasDetectedCan && (_lastDetectedCan == null || !_lastDetectedCan.HasLanded))
            {
                ClearDetection();
                landingPosition = Vector3.zero;
            }

            return false;
        }

        public bool IsCanInSight(Vector3 canPosition, Transform canTransform)
        {
            if (canTransform == null)
                return false;

            // Check distance first
            float distanceToCan = Vector3.Distance(transform.position, canPosition);
            if (distanceToCan > _canDetectionRange)
                return false;

            // Calculate direction to can
            Vector3 eyePosition = transform.position + _lookFromEye;
            Vector3 directionToCan = (canPosition - eyePosition).normalized;

            // Raycast to check if there's a clear line of sight
            if (Physics.Raycast(eyePosition, directionToCan, out RaycastHit hitInfo, distanceToCan, _detectionMask))
            {
                // Check if the raycast hit the can itself or something else
                if (hitInfo.transform != canTransform)
                {
                    Debug.Log($"CanLandingDetector: Can is blocked by {hitInfo.transform.name}");
                    return false;
                }
            }

            return true;
        }

        public void ClearDetection()
        {
            _hasDetectedCan = false;
            _lastDetectedCanPosition = Vector3.zero;
            _lastDetectedCan = null;
        }
    }
}