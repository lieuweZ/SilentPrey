using UnityEngine;
using BossFight.Player.Combat;

namespace BossFight.Pickups
{
    public class KnifePickup : MonoBehaviour
    {
        [SerializeField]
        private GameObject _knifePrefab;
        
        private void OnTriggerEnter(Collider other)
        {
            PlayerAttack playerAttack = other.GetComponent<PlayerAttack>();
            
            if (playerAttack != null && !playerAttack.HasWeapon)
            {
                playerAttack.EquipWeapon(_knifePrefab);
                Destroy(gameObject);
                Debug.Log("Picked up knife"); //temp
            }
        }
    }
}