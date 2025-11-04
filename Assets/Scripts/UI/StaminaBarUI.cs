using UnityEngine;

namespace BossFight.UI
{
    public class StaminaBarUI : MonoBehaviour
    {
        [SerializeField]
        private PlayerStamina _stamina;
        
        [SerializeField]
        private CanvasGroup _group;
        
        [SerializeField]
        private float _hideAfterSeconds = 3f;

        [SerializeField]
        private float _fadeSpeed = 5f;

    }
}
