using BossFight.Camera;
using UnityEngine;

namespace BossFight.Managers
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject gameOverPanel;
        public GameObject pausePanel;
        public GameObject winPanel;

        //Bool to check if the game is paused already
        private bool _isPaused = false;
        public CursorLocker cursorLocker;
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

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CanTogglePause();
            }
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

        public void CanTogglePause()
        {
            if (winPanel.activeSelf == true || gameOverPanel.activeSelf == true)
            {
                return;
            }

            if (!_isPaused)
            {
                PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }

        public void ShowWin()
        {
            pausePanel.SetActive(false);
            winPanel.SetActive(true);
            Time.timeScale = 0f;
            cursorLocker.SetCursorSwitch(true);
        }

        public void ShowGameOver()
        {
            pausePanel.SetActive(false);
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
            cursorLocker.SetCursorSwitch(true);
        }

        public void RestartGame()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            cursorLocker.SetCursorSwitch(false);
            GameManager.Instance.LoadScene("FOVBossAI");
            Debug.Log("Restart game");
        }
        public void GoToMenu()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            cursorLocker.SetCursorSwitch(false);
            GameManager.Instance.LoadScene("MainMenu");
            Debug.Log("go to menu");
        }
    }
}
