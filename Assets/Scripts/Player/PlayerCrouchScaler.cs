using UnityEngine;
using BossFight.InputParser;

namespace BossFight.Player
{
    [RequireComponent(typeof(PlayerInputParser))]
    public class PlayerCrouchScaler : MonoBehaviour
    {
        [SerializeField]
        private Transform _playerModel;
        
        [SerializeField]
        private float _crouchY = 0.5f;
        
        [SerializeField]
        private float _lerpSpeed = 10f;
        
        private PlayerInputParser _input;
        float defaultY = 1f;

        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            defaultY = _playerModel.localScale.y;
        }

        private void Update()
        {
            float target = _input.IsCrouching ? _crouchY : defaultY;
            var scale = _playerModel.localScale; 
            scale.y = Mathf.Lerp(scale.y, target, _lerpSpeed * Time.deltaTime);
            _playerModel.localScale = scale;
        }
    }
}