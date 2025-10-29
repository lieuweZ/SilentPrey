using BossFight.InputParser;
using UnityEngine;

namespace BossFight.Player
{
    [RequireComponent(typeof(PlayerInputParser))]
    public class PlayerStamina : MonoBehaviour
    {
        [SerializeField] 
        private float _maxStamina = 100f;
        
        [SerializeField]
        private float _drainPerSecond = 10f;

        [SerializeField] 
        private float _regenPerSecond = 5f;
        
        [SerializeField]
        private float _regenDelaySeconds = 3f;
        
        public float Current {  get; private set; }
        public bool CanSprint => Current > 0f;

        private PlayerInputParser _input;
        private float _regenBlockedUntil;
        
        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            Current = _maxStamina;
            _regenBlockedUntil = 0f;
        }

        private void Update()
        {
            ApplyStamina();
        }

        private void ApplyStamina()
        {
            float before = Current;
            
            if (_input.IsSprinting && Current > 0f && !_input.IsCrouching)
                Current = Mathf.Max(0f, Current - _drainPerSecond * Time.deltaTime);
            if (Current < before)
                _regenBlockedUntil  = Time.time + _regenDelaySeconds;
            
            else if (Time.time >= _regenBlockedUntil && Current < _maxStamina) 
                Current = Mathf.Min(_maxStamina, Current + _regenPerSecond * Time.deltaTime);
            
            Debug.Log(Current);
        }
    }
}
