using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BossFight.UI.Menus
{
    [RequireComponent(typeof(UIDocument))]
    public class BackButton : MonoBehaviour
    {
        public Action OnBackButtonPressed;

        private UIDocument _UIDocument;
        private Button _backButton;

        private void Awake()
        {
            _UIDocument = GetComponent<UIDocument>();
        }

        private void OnEnable()
        {
            _backButton = _UIDocument.rootVisualElement.Q<Button>("BackButton");
            _backButton.clicked += OnBackButtonClicked;
        }

        private void OnDisable()
        {
            _backButton.clicked -= OnBackButtonClicked;
        }

        private void OnBackButtonClicked()
        {
            OnBackButtonPressed?.Invoke();
        }
    }
}