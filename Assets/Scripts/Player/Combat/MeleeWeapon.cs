using UnityEngine;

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
                //health script 
        
                _isUsed = true;
                DestroyWeapon();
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