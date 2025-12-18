using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BossFight.Player;

namespace BossFight.UI
{
    public class CanCounterUI : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _canCountText;

        [SerializeField]
        private Image _canIconImage;

        [SerializeField]
        private float _updateAnimationDuration = 0.2f;

        [SerializeField]
        private float _scaleAmount = 1.1f;

        private CanInventory _canInventory;
        private float _lastCanCount = -1f;
        private Vector3 _originalScale;

        private void Awake()
        {
            // Automatically find CanInventory in the scene
            _canInventory = FindObjectOfType<CanInventory>();
            
            if (_canInventory == null)
            {
                Debug.LogError("CanCounterUI: Could not find CanInventory in the scene!");
            }

            _originalScale = _canCountText.transform.localScale;
        }

        private void Update()
        {
            if (_canInventory != null)
            {
                UpdateCanCount();
            }
        }

        private void UpdateCanCount()
        {
            int currentCanCount = _canInventory.CanCount;

            if (currentCanCount != _lastCanCount)
            {
                _canCountText.text = currentCanCount.ToString();
                _lastCanCount = currentCanCount;

                // Play scale animation on count change
                StopCoroutine(PlayScaleAnimation());
                StartCoroutine(PlayScaleAnimation());
            }
        }

        private System.Collections.IEnumerator PlayScaleAnimation()
        {
            float elapsedTime = 0f;

            // Scale up
            while (elapsedTime < _updateAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / _updateAnimationDuration;
                float scale = Mathf.Lerp(1f, _scaleAmount, progress);

                _canCountText.transform.localScale = _originalScale * scale;
                yield return null;
            }

            elapsedTime = 0f;

            // Scale back down
            while (elapsedTime < _updateAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / _updateAnimationDuration;
                float scale = Mathf.Lerp(_scaleAmount, 1f, progress);

                _canCountText.transform.localScale = _originalScale * scale;
                yield return null;
            }

            _canCountText.transform.localScale = _originalScale;
        }
    }
}
