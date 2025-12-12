using UnityEngine;
using BossFight.Managers;
using UnityEngine.SceneManagement;

namespace BossFight.Menus
{
    public class MainMenuUI : MonoBehaviour
    {
        public void StartGame()
        {
            GameManager.Instance.LoadScene("FOVBossAI");
            Debug.Log("Play game");
        }

        public void QuitGame()
        {
            Application.Quit();
            Debug.Log("Quit game");
        }
    }
}
