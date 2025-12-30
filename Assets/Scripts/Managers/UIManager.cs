using BossFight.Camera;
using UnityEngine;
using BossFight.HealthMap;

namespace BossFight.Managers
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject gameOverPanel;
        public GameObject pausePanel;
        public GameObject winPanel;

        [Header("Health references")]
        [SerializeField]
        private Health _playerHealth;
        [SerializeField]
        private Health _bossHealth;
        [Header("Cursor")]
        public CursorLocker cursorLocker;

        // Bool to check if the game is paused already
        private bool _isPaused = false;

        public static UIManager Instance;

        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        void Start()
        {
            // Set every panel to false beforehand
            gameOverPanel.SetActive(false);
            winPanel.SetActive(false);
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }
        private void OnEnable()
        {
            // Subscribe to death events
            if (_playerHealth != null)
                _playerHealth.OnDeath += OnPlayerDeath;

            if (_bossHealth != null)
                _bossHealth.OnDeath += OnBossDeath;
        }

        private void OnDisable()
        {
            // Unsubscribe
            if (_playerHealth != null)
                _playerHealth.OnDeath -= OnPlayerDeath;

            if (_bossHealth != null)
                _bossHealth.OnDeath -= OnBossDeath;
        }

        private void OnPlayerDeath()
        {
            ShowGameOver();
            Debug.Log("Player died!");
        }

        private void OnBossDeath()
        {
            ShowWin();
            Debug.Log("Boss died!");
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CanTogglePause();
            }
        }

        public void CanTogglePause()
        {
            // Prevent pausing when the game has ended
            if (winPanel.activeSelf || gameOverPanel.activeSelf)
                return;

            // Toggle check for pause status
            if (!_isPaused)
                PauseGame();
            else
                ResumeGame();
        }

        public void PauseGame()
        {
            _isPaused = true;
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
            cursorLocker.SetCursorSwitch(true);
            Debug.Log("The game is Paused");
        }

        public void ResumeGame()
        {
            _isPaused = false;
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
            cursorLocker.SetCursorSwitch(false);
            Debug.Log("The game is running");
        }
        /*Activate win or Loss screen*/
        public void ShowWin()
        {
            _isPaused = true;
            pausePanel.SetActive(false);
            winPanel.SetActive(true);
            Time.timeScale = 0f;
            cursorLocker.SetCursorSwitch(true);
        }

        public void ShowGameOver()
        {
            _isPaused = true;
            pausePanel.SetActive(false);
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
            cursorLocker.SetCursorSwitch(true);
        }
        /*Buttons for loss- and winscreen*/
        public void RestartGame()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            cursorLocker.SetCursorSwitch(false);
            GameManager.Instance.LoadScene("Map");
            Debug.Log("Restart game");
        }

        public void GoToMenu()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            cursorLocker.SetCursorSwitch(false);
            GameManager.Instance.LoadScene("MainMenu");
            Debug.Log("Go to menu");
        }
    }
}
