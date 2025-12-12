using UnityEngine;
using UnityEngine.SceneManagement;

namespace BossFight.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
