using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace RoomEscapeCreator
{
    public class Loader : MonoBehaviour
    {
        public static Loader Instance { get; private set; }

        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private GameObject titleScreen;
        [SerializeField] private GameObject continueScreen;
        [SerializeField] private string mainSceneName = "Main";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // 直接Mainシーンに遷移
            LoadMainScene();
        }

        public void LoadMainScene()
        {
            loadingScreen.SetActive(true);
            titleScreen.SetActive(false);
            continueScreen.SetActive(false);

            SceneManager.LoadSceneAsync(mainSceneName);
        }

        public void StartNewGame()
        {
            // Clear any saved game data
            PlayerPrefs.DeleteKey("LastScene");
            PlayerPrefs.Save();

            // Load the main scene to start a new game
            LoadMainScene();
        }

        public void ContinueGame()
        {
            string lastScene = PlayerPrefs.GetString("LastScene", mainSceneName);

            loadingScreen.SetActive(true);
            titleScreen.SetActive(false);
            continueScreen.SetActive(false);

            SceneManager.LoadSceneAsync(lastScene);
        }

        public void SaveCurrentScene()
        {
            PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);
            PlayerPrefs.Save();
        }
    }
}