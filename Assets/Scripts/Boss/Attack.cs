using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
    // This makes sure the GameObject has automatically a NavMeshAgent component added when this script is added.
    [RequireComponent(typeof(NavMeshAgent), typeof(PlayerInSightDetector))]
    public class Attack : MonoBehaviour
    {
        [Header("Player Detection")]
        [SerializeField]
        private GameObject _player;

        private DamageDealer _bossDamage;

        [SerializeField]
        private LayerMask _playerLayer, _bossLayer;

        [Header("Attacking")]
        [Tooltip("AttackRange when te boss will notice the player and start Attacking")]
        [SerializeField]
        private float _attackRange;
        private float _timeBetweenAttacks = 3f;
        private float _stopDistanceToAttack = 1.5f;
        private bool _alreadyAttacked;
        private bool _isPlayerInAttackRange;
        private NavMeshAgent _agent;

        // Awake is called when the script instance is being loaded
        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _bossDamage = GetComponent<DamageDealer>();
        }

        // Update is called once per frame
        private void Update()
        {
            _isPlayerInAttackRange = Physics.CheckSphere(transform.position, _attackRange, _playerLayer);

            if (_isPlayerInAttackRange)
            {
                AttackPlayer();
            }
        }
        private void CheckAttackRange()
        {
            // Check if in attack range
            float distance = Vector3.Distance(transform.position, _player.transform.position);

            if (distance <= _stopDistanceToAttack)
            {
                // Stop moving and LookAt Player
                _agent.SetDestination(transform.position);
                transform.LookAt(_player.transform);
            }
        }

        private void AttackPlayer()
        {
            if (!_alreadyAttacked)
            {
                // Attack player, because your are in range (Do damage).
                _bossDamage.DoDamage(_player, _playerLayer, 1);
                Debug.Log("Boss does damage to player");
                _alreadyAttacked = true;
                Invoke("ResetAttack", _timeBetweenAttacks);
            }

            else
            {
                // Start moving to player again
                _agent.SetDestination(_player.transform.position);
            }
            CheckAttackRange();
        }
        private void ResetAttack()
        {
            _alreadyAttacked = false;
        }
    }
}
