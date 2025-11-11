using UnityEngine;

namespace BossFight.Player.Combat
{
    public class MeleeWeapon : MonoBehaviour
    {
        [SerializeField]
        private float _attackRange = 5f;
        
        [SerializeField]
        private float _backStabAngle = 90f;
        
        [SerializeField]
        private LayerMask _bossLayer;
        
        [SerializeField]
        private Transform _attackPoint;

        private bool _attackIsUsed;
        
        private void Attack()
        {
            if (_attackIsUsed)
                return;
            //

        }
        private bool IsBackStab()
        {
            
        }
        
        private void DestroyWeapon()
        {
            Destroy(gameObject);
        }
    }
}