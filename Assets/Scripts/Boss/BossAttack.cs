using System.Collections;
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
        [SerializeField]
        private float _timerBetweenAttacks = 3f;
        private bool _isOnAttackCooldown;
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

            if (_isPlayerInAttackRange && _playerInSightDetector.IsPlayerInSight() && !_isOnAttackCooldown)
            {
                _isOnAttackCooldown = true;
                StartCoroutine(AttackPlayer());
            }
        }

        private IEnumerator AttackPlayer()
        {
            _animator.SetBool("IsAttacking", true);
            
            DamageDealer.DoDamage(_player, 1);
            Debug.Log("Boss does damage to player");

            yield return new WaitForSeconds(_timerBetweenAttacks);
            Debug.Log("Boss next attack is after 3 sec!");

            _isOnAttackCooldown = false;
            _animator.SetBool("IsAttacking", false);
        }
    }
}
