using UnityEngine;
using UnityEngine.UI;
using BossFight.Player;

namespace BossFight.UI
{
    public class StaminaBarUI : MonoBehaviour
    {
        [SerializeField]
        private PlayerStamina _stamina;
        
        [SerializeField]
        private Image _fillImage;
        
        [SerializeField]
        private CanvasGroup _group;
        
        [SerializeField]
        private float _maxStamina = 100f;
        
        [SerializeField]
        private float _hideAfterSeconds = 3f;
        
        [SerializeField]
        private float _fadeSpeed = 5f;
        
        private float _lastChangeTime;
        private float _lastShownValue = -1f;

        private void Update()
        {
            HandleStamina();
            HandleFade();
        }

        private void HandleStamina()
        {
            float normalized = Mathf.Clamp01(_stamina.CurrentStamina / _maxStamina);
            
            if (!Mathf.Approximately(normalized, _lastShownValue))
            {
                _fillImage.fillAmount = normalized;
                _lastShownValue = normalized;
                _lastChangeTime = Time.time;
                _group.alpha = 1f;
            }
        } 
        
        private void HandleFade()
        {
            if (Time.time - _lastChangeTime > _hideAfterSeconds)
                _group.alpha = Mathf.MoveTowards(_group.alpha, 0f, _fadeSpeed * Time.deltaTime);
        }
    }
}