using UnityEngine;
using BossFight.HealthMap;

namespace BossFight.Player.Combat
{
    public class MeleeWeapon : MonoBehaviour
    {
        [SerializeField]
        private float _attackRange = 2.5f;
        
        [SerializeField]
        private LayerMask _bossLayer;
        
        [SerializeField]
        private Transform _attackPoint;
        
        [SerializeField]
        private int _meleeDamage = 1;

        private bool _isUsed;
        
        public void Attack()
        {
            if (_isUsed)
                return;

            Collider[] hits = Physics.OverlapSphere(
                _attackPoint.position, 
                _attackRange, 
                _bossLayer
            );

            if (hits.Length > 0)
            {
                Debug.Log("Hit"); //temp
                
                HealthScript health = hits[0].GetComponent<HealthScript>();
        
                if (health != null)
                {
                    health.TakeDamage(_meleeDamage);
                    Debug.Log($"Dealt {_meleeDamage} damage"); //temp
                }
        
                _isUsed = true;
                DestroyWeapon();
            }
            else
            {
                Debug.Log("Miss"); //temp
            }
        }
        
        private void DestroyWeapon()
        {
            Debug.Log("Weapon destroyed");
            Destroy(gameObject);        //temp
        }
        
        private void OnDrawGizmosSelected()
        {
            if (_attackPoint == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPoint.position, _attackRange);
        }
        
    }
}