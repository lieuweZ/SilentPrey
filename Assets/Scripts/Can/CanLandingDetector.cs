using BossFight.Player;
using UnityEngine;

namespace BossFight.Boss
{
    public class CanLandingDetector : MonoBehaviour
    {
        [Header("Can Detection")]
        [Tooltip("Range in which the boss will detect landed cans")]
        [SerializeField]
        private float _detectionRange = 20f;

        [SerializeField]
        private LayerMask _canLayer;

        private Vector3 _lastDetectedCanPosition;
        private bool _hasDetectedCan;

        public Vector3 LastDetectedCanPosition => _lastDetectedCanPosition;
        public bool HasDetectedCan => _hasDetectedCan;

        public bool TryDetectLandedCan(out Vector3 landingPosition)
        {
            landingPosition = Vector3.zero;

            Collider[] hits = Physics.OverlapSphere(transform.position, _detectionRange, _canLayer);

            foreach (var hit in hits)
            {
                CanProjectile canProjectile = hit.GetComponent<CanProjectile>();
                if (canProjectile != null && canProjectile.HasLanded && canProjectile.TryGetLandingPosition(out Vector3 canLandingPos))
                {
                    _lastDetectedCanPosition = canLandingPos;
                    _hasDetectedCan = true;
                    landingPosition = canLandingPos;
                    return true;
                }
            }

            return false;
        }

        public void ClearDetection()
        {
            _hasDetectedCan = false;
            _lastDetectedCanPosition = Vector3.zero;
        }
    }
}