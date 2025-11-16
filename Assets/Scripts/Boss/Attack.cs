using UnityEngine;
using UnityEngine.AI;

namespace BossFight.Boss
{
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
        private float _timeBetweenAttacks = 2f;
        private float _stopDistanceToAttack = 1.5f;
        private bool _alreadyAttacked;
        private bool _isPlayerInAttackRange;
        private NavMeshAgent _agent;

    }
}
