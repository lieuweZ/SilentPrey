using UnityEngine;
using UnityEngine.Events;
using System;

namespace BossFight.Health
{
    public class HealthScript : MonoBehaviour
    {
        [SerializeField]
        private int _maxHP;
        public int MaxHP { get; private set; }
        public int CurrentHP { get; private set; }
        private bool _isDeath;
        public Action OnDeath;
        public Action OnDamage;

        // Awake is called before everything else.
        private void Awake()
        {
            MaxHP = _maxHP;
            CurrentHP = _maxHP;
        }

        public void TakeDamage(int amount)
        {
            // Mathf.Clamp uses (value , min, max)
            CurrentHP = Mathf.Clamp(CurrentHP - amount, 0, MaxHP);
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
            Destroy(gameObject, 0.5f);
        }
    }
}
