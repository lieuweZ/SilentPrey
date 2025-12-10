using UnityEngine;
using BossFight.Player;

namespace BossFight.Pickups
{
    public class CanPickup : MonoBehaviour
    {
        [SerializeField]
        private CanInventory _canInventory;

        private void OnTriggerEnter(Collider other)
        {
            if (_canInventory == null)
                _canInventory = other.GetComponent<CanInventory>();

            if (_canInventory != null)
            {
                _canInventory.AddCan();
                Destroy(gameObject);
                Debug.Log("Picked up can");
            }
        }
    }
}
