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
        
        public float Current {  get; private set; }
        public bool CanSprint => Current > 0f;

        private PlayerInputParser _input;
        
        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            Current = _maxStamina;
        }

        private void Update()
        {
            ApplyStamina();
        }

        private void ApplyStamina()
        {
            if (_input.IsSprinting)
                Current = Mathf.Max(0f, Current - _drainPerSecond * Time.deltaTime);
            else 
                Current = Mathf.Min(_maxStamina, Current + _regenPerSecond * Time.deltaTime);
            
            Debug.Log(Current);
        }
    }
}
