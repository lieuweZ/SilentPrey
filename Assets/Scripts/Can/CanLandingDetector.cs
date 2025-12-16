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
            // The boss will investigate regardless of distance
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

        public void ClearDetection()
        {
            _hasDetectedCan = false;
            _lastDetectedCanPosition = Vector3.zero;
            _lastDetectedCan = null;
        }
    }
}