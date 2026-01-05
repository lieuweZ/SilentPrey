using System;
using BossFight.InputParser;
using UnityEngine;

namespace BossFight.Player
{

    [RequireComponent(typeof(PlayerInputParser), typeof(PlayerStamina), typeof(Rigidbody))]
    public class PlayerFootsteps : MonoBehaviour
    {
        [Header("AudioClips")]
        [SerializeField]
        private AudioClip _walkClip;
        [SerializeField]
        private AudioClip _runClip;
        [Header("AudioSource")]
        [SerializeField]
        private AudioSource _playerAudio;

        private float _walkingSoundRange = 6f;
        private float _runningSoundRange = 12f;
        public static event Action<Vector3, float> OnPlayerFootstepNoise;
        private PlayerInputParser _playerInput;
        private PlayerStamina _stamina;
        private Rigidbody _rb;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            _playerInput = GetComponent<PlayerInputParser>();
            _stamina = GetComponent<PlayerStamina>();
            _playerAudio = GetComponent<AudioSource>();
            _rb = GetComponent<Rigidbody>();
        }

        // Update is called once per frame
        void Update()
        {
            HandleFootsteps();
        }

        private void HandleFootsteps()
        {
            // Check if isprint, iswalking or isCrouching?
            // Play te correct footstepsound to the right action.
            bool isCrouching = _playerInput.IsCrouching;
            bool isSprinting = _playerInput.IsSprinting && _stamina.CurrentStamina > 0f;
            bool isMoving = _playerInput.MoveDirection.magnitude > 0.001f && _rb.linearVelocity.magnitude > 0f;

            if (!isMoving || isCrouching)
            {
                if (_playerAudio.isPlaying)
                    _playerAudio.Stop();
                return;
            }

            if (isSprinting)
                PlayRunningSound();
            else
                PlayWalkingSound();
        }

        private void PlayWalkingSound()
        {
            if (_playerAudio.clip == _walkClip && _playerAudio.isPlaying) return;

            _playerAudio.clip = _walkClip;
            _playerAudio.pitch = UnityEngine.Random.Range(0.90f, 1.20f);
            _playerAudio.volume = UnityEngine.Random.Range(1f, 1.5f);
            _playerAudio.time = 0.2f;
            _playerAudio.Play();
            Debug.Log("Playing walk clip: " + _walkClip);
            OnPlayerFootstepNoise?.Invoke(transform.position, _walkingSoundRange);
            Debug.Log($"Walk sound Range: {_walkingSoundRange}");
        }

        private void PlayRunningSound()
        {
            if (_playerAudio.clip == _runClip && _playerAudio.isPlaying) return;

            _playerAudio.clip = _runClip;
            _playerAudio.pitch = UnityEngine.Random.Range(0.5f, 0.8f);
            _playerAudio.volume = UnityEngine.Random.Range(0.35f, 0.5f);
            _playerAudio.time = 0.7f;
            _playerAudio.Play();
            Debug.Log("Playing walk clip: " + _runClip);
            OnPlayerFootstepNoise?.Invoke(transform.position, _runningSoundRange);
            Debug.Log($" run sound Range: {_runningSoundRange}");
        }
    }
}

