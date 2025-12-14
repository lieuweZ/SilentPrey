using UnityEngine;
using UnityEngine.Events;
using System;

namespace BossFight.HealthMap
{
    public class Health : MonoBehaviour
    {
        public Action OnDeath;
        public Action OnDamage;

        [SerializeField]
        private int _maxHP;

        [SerializeField]
        private float _destroyDelayInSeconds;

        public int CurrentHP { get; private set; }

        private bool _isDead;

        // Awake is called before everything else.
        private void Awake()
        {
            CurrentHP = _maxHP;
        }

        public void TakeDamage(int amount)
        {
            // Mathf.Clamp uses (value , min, max)
            CurrentHP = Mathf.Clamp(CurrentHP - amount, 0, _maxHP);
            Debug.Log("GameObject gets damage:" + gameObject.name);
            OnDamage?.Invoke();

            if (CurrentHP <= 0)
                Die();
        }

        private void Die()
        {
            if (_isDead)
                return;

            _isDead = true;
            Debug.Log($"Die called for {gameObject.name}");
            OnDeath?.Invoke();
            Destroy(gameObject, _destroyDelayInSeconds);
            Debug.Log("GameObject dies:" + gameObject.name);
        }
    }
}
