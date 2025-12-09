using UnityEngine;

namespace BossFight.Boss
{
    public class PlayerInSightDetector : MonoBehaviour
    {
        [Header("Detection Player")]
        [SerializeField]
        private Transform _player;
        [SerializeField]
        private float _viewDist;

        [SerializeField]
        // change look height in the inspector if it's not correct;
        private Vector3 _lookFromEye = new Vector3(0f, 1.7f, 0f);

        [SerializeField]
        private float _angleFOV = 60f;

        [Header("Chasing")]
        [Tooltip("Range in which te boss will notice the player and start chasing")]

        [SerializeField]
        private LayerMask _playerLayer, _obstacleMask;

        public bool IsPlayerInSight()
        {
            if (_player == null)
                return false;
            // Distance = (point B, point A);
            float dist = Vector3.Distance(_player.transform.position, transform.position);

            if (dist > _viewDist)
                return false;

            // direction = point b - point a;
            Vector3 dirToPlayer = (_player.transform.position - transform.position).normalized;

            // calculate angle between to vectors (lines) = Angle(from point, to point)
            float angle = Vector3.Angle(transform.forward, dirToPlayer);

            // if player.postion is >
            if (angle > _angleFOV / 2)
                return false;

            // Check if nothing is between bossview and player (transfrom.position)
            if (Physics.Raycast(transform.position + _lookFromEye, dirToPlayer, out RaycastHit hitInfo, _viewDist, _obstacleMask))
            {
                if (hitInfo.transform != _player)
                    return false;
            }

            return true;
        }

        private void OnDrawGizmos()
        {
            if (_player == null)
                return;

            // draw radius (circle) around boss.pos to see distance;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _viewDist);

            // Shoot ray(line) from bosseyes to player location.
            Vector3 eyeHeight = transform.position + _lookFromEye;
            Vector3 directionToPlayer = (_player.transform.position - eyeHeight).normalized;
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(eyeHeight, directionToPlayer * _viewDist);

            Vector3 leftDir = Quaternion.Euler(0, -_angleFOV / 2, 0) * transform.forward;
            Vector3 rightDir = Quaternion.Euler(0, _angleFOV / 2, 0) * transform.forward;

            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(eyeHeight, leftDir * _viewDist);
            Gizmos.DrawRay(eyeHeight, rightDir * _viewDist);

            if (IsPlayerInSight())
            {
                Gizmos.color = Color.green;
            }
        }
    }
}
