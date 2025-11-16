using UnityEngine;
using UnityEngine.Events;
using System;

namespace BossFight.Health
{
    public class HealthScript : MonoBehaviour
    {
        [SerializeField]
        private int _maxHP;
        public int CurrentHP { get; private set; }
        private bool _isDeath;
        public Action OnDeath;
        public Action OnDamage;
        [SerializeField]
        private float _secBeforeDestroy;

        // Awake is called before everything else.
        private void Awake()
        {
            CurrentHP = _maxHP;
        }

        public void TakeDamage(int amount)
        {
            // Mathf.Clamp uses (value , min, max)
            CurrentHP = Mathf.Clamp(CurrentHP - amount, 0, _maxHP);
            Debug.Log("GameObject gets damage:");
            OnDamage?.Invoke();

            if (CurrentHP <= 0)
                Die();
        }
        
        private void Die()
        {
            if (_isDeath) return;

            _isDeath = true;
            OnDeath?.Invoke();
            Destroy(gameObject, _secBeforeDestroy);
        }
    }
}
