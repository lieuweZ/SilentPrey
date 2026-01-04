using UnityEngine;
using BossFight.Managers;
using UnityEngine.SceneManagement;
using BossFight.UI.Menus;
using UnityEngine.UI;

namespace BossFight.Menus
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField]
        private GameObject _mainMenuPanel;

        [SerializeField]
        private GameObject _helpPanel;

        [SerializeField]
        private Button _helpButton;

        [SerializeField]
        private BackButton _backButtonComponent;

        private void OnEnable()
        {
            _helpButton.onClick.AddListener(HelpButtonClicked);
            _backButtonComponent.OnBackButtonPressed += BackButtonClicked;
        }

        private void OnDisable()
        {
            _helpButton.onClick.RemoveListener(HelpButtonClicked);
            _backButtonComponent.OnBackButtonPressed -= BackButtonClicked;
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
        }
        public void StartGame()
        {
            GameManager.Instance.LoadScene("Map");
            Debug.Log("Play game");
        }

        public void QuitGame()
        {
            Application.Quit();
            Debug.Log("Quit game");
        }

        private void HelpButtonClicked()
        {
            _helpPanel.SetActive(true);
            _mainMenuPanel.SetActive(false);
        }

        private void BackButtonClicked()
        {
            _helpPanel.SetActive(false);
            _mainMenuPanel.SetActive(true);
        }
    }
}
