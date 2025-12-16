using UnityEngine;
using BossFight.HealthMap;
using DG.Tweening;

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
        
        [SerializeField]
        private float _slashDuration = 0.2f;
        
        [SerializeField]
        private float _returnDuration = 0.15f;

        private bool _isUsed;
        private Quaternion _originalLocalRotation;
        private Sequence _attackSequence;

        private void Awake()
        {
            _originalLocalRotation = transform.localRotation;
        }
        
        public void Attack()
        {
            if (_isUsed) 
                return;

            _isUsed = true;
            _attackSequence?.Kill();
    
            transform.localRotation = _originalLocalRotation;
            Quaternion targetRotation = _originalLocalRotation * Quaternion.Euler(45f, 0f, 0f);
    
            _attackSequence = DOTween.Sequence()
                .Append(transform.DOLocalRotateQuaternion(targetRotation, _slashDuration).SetEase(Ease.OutQuad))
                .AppendCallback(() => 
                {
                    if (CheckForHit())
                        DestroyWeapon();
                    else
                        ReturnToOrigin();
                });
        }
        
        private bool CheckForHit()
        {
            Collider[] hits = Physics.OverlapSphere(
                _attackPoint.position, 
                _attackRange, 
                _bossLayer
            );

            if (hits.Length > 0)
            {
                Debug.Log("Hit");
                
                Health health = hits[0].GetComponentInParent<Health>();
        
                if (health != null)
                {
                    health.TakeDamage(_meleeDamage);
                    Debug.Log($"Dealt {_meleeDamage} damage");
                }
                
                return true;
            }
            else
            {
                Debug.Log("Miss");
                return false;
            }
        }
        
        private void ReturnToOrigin()
        {
            transform.DOLocalRotate(new Vector3(0f, -20f, 90f), _returnDuration)
                .SetEase(Ease.InQuad)
                .OnComplete(() => 
                {
                    _isUsed = false;
                });
        }
        
        private void DestroyWeapon()
        {
            Debug.Log("Weapon destroyed");
            _attackSequence?.Kill();
            Destroy(gameObject);
        }
        
        private void OnDrawGizmosSelected()
        {
            if (_attackPoint == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPoint.position, _attackRange);
        }
        
        private void OnDestroy()
        {
            _attackSequence?.Kill();
        }
    }
}