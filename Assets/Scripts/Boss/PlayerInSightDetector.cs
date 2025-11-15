using UnityEngine;

namespace BossFight.Boss
{
    public class PlayerInSightDetector : MonoBehaviour
    {
        [Header("Chasing")]
        [Tooltip("Range in which te boss will notice the player and start chasing")]
        [SerializeField]
        private float _sightRange;

        [SerializeField]
        private LayerMask _playerLayer;

        public bool IsPlayerInSight()
        {
            return Physics.CheckSphere(transform.position, _sightRange, _playerLayer);
        }
    }
}
