using UnityEngine;

namespace Player.Stamina
{
    public class PlayerStamina : MonoBehaviour
    {
        [SerializeField] private float _stamina = 100f;

        [SerializeField] private float _staminaRegenRate = 5f;

        private void Awake()
        {
            
        }
    }
}
