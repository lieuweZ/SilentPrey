using UnityEngine;
using BossFight.Managers;
using UnityEngine.SceneManagement;

namespace BossFight.Menus
{
    public class MainMenuUI : MonoBehaviour
    {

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
    }
}
