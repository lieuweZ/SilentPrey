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
        private float _drainagePerSecond = 10f;

        [SerializeField] 
        private float _regeneratePerSecond = 5f;
        
        [SerializeField]
        private float _regenerateDelaySeconds = 3f;
        
        public float CurrentStamina {  get; private set; }
        public bool CanSprint => CurrentStamina > 0f;

        private PlayerInputParser _input;
        private float _regenBlockedUntil;
        
        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            CurrentStamina = _maxStamina;
            _regenBlockedUntil = 0f;
        }

        private void Update()
        {
            ApplyStamina();
        }

        private void ApplyStamina()
        {
            float lastCurrentStamina = CurrentStamina;
            
            if (_input.IsSprinting && CurrentStamina > 0f && !_input.IsCrouching)
                CurrentStamina = Mathf.Max(0f, CurrentStamina - _drainagePerSecond * Time.deltaTime);
            
            if (CurrentStamina < lastCurrentStamina)
                _regenBlockedUntil  = Time.time + _regenerateDelaySeconds;
            
            else if (Time.time >= _regenBlockedUntil && CurrentStamina < _maxStamina) 
                CurrentStamina = Mathf.Min(_maxStamina, CurrentStamina + _regeneratePerSecond * Time.deltaTime);
            
            Debug.Log(CurrentStamina);
        }
    }
}
