using UnityEngine;
using BossFight.Player.Combat;

namespace BossFight.Pickups
{
    public class KnifePickup : MonoBehaviour
    {
        [SerializeField]
        private GameObject _knifePrefab;

        [SerializeField]
        private Transform _visualKnife;
        
        [SerializeField]
        private float _rotationSpeed = 70f;
        
        [SerializeField]
        private float _bobSpeed = 2f;
        
        [SerializeField]
        private float _bobHeight = 0.10f;
        
        private Vector3 _startPosition;
        
        private void Start()
        {
            if (_visualKnife != null)
                _startPosition = _visualKnife.localPosition;
        }

        private void Update()
        {
            RotateItem();
            BopItem();
        }
        
        private void RotateItem()
        {
            if (_visualKnife != null)
            {
                _visualKnife.Rotate(Vector3.right, _rotationSpeed * Time.deltaTime);
            }
        }

        private void BopItem()
        {
            if (_visualKnife != null)
            {
                float newY = _startPosition.y + Mathf.Sin(Time.time * _bobSpeed) * _bobHeight;
                _visualKnife.localPosition = new Vector3(_startPosition.x, newY, _startPosition.z);
            }
        }
        
        private void OnTriggerEnter(Collider other)
        {
            PlayerAttack playerAttack = other.GetComponent<PlayerAttack>();
            
            if (playerAttack != null && !playerAttack.HasWeapon)
            {
                playerAttack.EquipWeapon(_knifePrefab);
                Destroy(gameObject);
                Debug.Log("Picked up knife"); // temp
            }
        }
    }
}