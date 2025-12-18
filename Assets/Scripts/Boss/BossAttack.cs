using BossFight.Damage;
using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
    // This makes sure the GameObject has automatically a NavMeshAgent component added when this script is added.
    [RequireComponent(typeof(PlayerInSightDetector))]
    public class BossAttack : MonoBehaviour
    {
        [Header("Player Detection")]
        [SerializeField]
        private GameObject _player;

        [SerializeField]
        private LayerMask _playerLayer, _bossLayer;

        [Header("Attacking")]
        [Tooltip("AttackRange when te boss will notice the player and start Attacking")]
        [SerializeField]
        private float _attackRange;
        private bool _isPlayerInAttackRange;
        private PlayerInSightDetector _playerInSightDetector;
        private Animator _animator;

        // Awake is called when the script instance is being loaded
        private void Awake()
        {
            _playerInSightDetector = GetComponent<PlayerInSightDetector>();
            _animator = GetComponentInChildren<Animator>();
        }

        // Update is called once per frame
        private void Update()
        {
            if (_player == null)
                return;

            _isPlayerInAttackRange = Physics.CheckSphere(transform.position, _attackRange, _playerLayer);

            if (_isPlayerInAttackRange && _playerInSightDetector.IsPlayerInSight())
            {
                if (_animator != null)
                    _animator.SetBool("IsAttacking", true);
                
                if (_player != null)
                    AttackPlayer();
                _animator.SetBool("IsAttacking", false);
            }
        }

        private void AttackPlayer()
        {
            // Attack player, because your are in range (Do damage).
            DamageDealer.DoDamage(_player, 1);
            Debug.Log("Boss does damage to player");
        }
    }
}
