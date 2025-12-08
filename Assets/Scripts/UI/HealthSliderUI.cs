using UnityEngine;
using UnityEngine.UI;
using BossFight.HealthMap;

namespace BossFight.UI
{
    public class HealthSliderUI : MonoBehaviour
    {
        [SerializeField]
        private Health _health;
        
        [SerializeField]
        private Slider _slider;
        
        [SerializeField]
        private Image _fillImage;
        
        [SerializeField]
        private Color _highHealth = new Color(0.8f, 0f, 0f);
        
        [SerializeField]
        private Color _lowHealth = new Color(0.4f, 0f, 0f);
        
        [SerializeField]
        private bool _pulseOnLowHealth = true;
        
        [SerializeField]
        private float _lowHealthThreshold = 0.3f;
        
        [SerializeField]
        private bool _flashOnDamage = true;
        
        private int _maxHealth;
        
        private void Start()
        {
            _maxHealth = _health.CurrentHP;
            _slider.maxValue = _maxHealth;
            _slider.value = _maxHealth;
            
            _health.OnDamage += UpdateSlider;
            UpdateSlider();
        }
        
        private void OnDestroy()
        {
            if (_health != null)
                _health.OnDamage -= UpdateSlider;
        }
        
        private void Update()
        {
            if (_pulseOnLowHealth && _slider.normalizedValue < _lowHealthThreshold)
            {
                float pulse = Mathf.PingPong(Time.time * 2f, 0.4f);
                _fillImage.color = Color.Lerp(_lowHealth, Color.black, pulse);
            }
        }
        
        private void UpdateSlider()
        {
            _slider.value = _health.CurrentHP;
            
            if (_flashOnDamage)
            {
                StartCoroutine(DamageFlash());
            }
            else
            {
                UpdateColor();
            }
        }
        
        private void UpdateColor()
        {
            _fillImage.color = Color.Lerp(_lowHealth, _highHealth, _slider.normalizedValue);
        }
        
        private System.Collections.IEnumerator DamageFlash()
        {
            _fillImage.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            UpdateColor();
        }
    }
}