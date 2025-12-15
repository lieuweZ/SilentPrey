using UnityEngine;
using UnityEngine.UI;
using BossFight.Player;

namespace BossFight.UI
{
    public class StaminaSliderUI : MonoBehaviour
    {
        [SerializeField]
        private PlayerStamina _stamina;

        [SerializeField]
        private Slider _slider;

        [SerializeField]
        private Image _fillImage;

        [SerializeField]
        private Color _highStamina = new Color(0f, 0.6f, 0.8f);

        [SerializeField]
        private Color _lowStamina = new Color(0f, 0.4f, 0.4f);

        [SerializeField]
        private bool _pulseOnLowStamina = true;
        
        [SerializeField]
        private float _lowStaminaThreshold = 0.3f;
        
        private float _maxStamina;
        
        private void Start()
        {
            _maxStamina = _stamina.CurrentStamina;
            _slider.maxValue = _maxStamina;
            _slider.value = _maxStamina;
        }
        
        private void Update()
        {
            UpdateSlider();
            
            if (_pulseOnLowStamina && _slider.normalizedValue < _lowStaminaThreshold)
            {
                float pulse = Mathf.PingPong(Time.time * 2f, 0.4f);
                _fillImage.color = Color.Lerp(_lowStamina, Color.black, pulse);
            }
            else
            {
                UpdateColor();
            }
        }
        
        private void UpdateSlider()
        {
            _slider.value = _stamina.CurrentStamina;
        }
        
        private void UpdateColor()
        {
            _fillImage.color = Color.Lerp(_lowStamina, _highStamina, _slider.normalizedValue);
        }
    }
}