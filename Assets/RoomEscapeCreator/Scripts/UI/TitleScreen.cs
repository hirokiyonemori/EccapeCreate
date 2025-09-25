using UnityEngine;
using UnityEngine.UI;

namespace RoomEscapeCreator
{
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] private Button startNewGameButton;
        [SerializeField] private Button continueButton;

        private void Start()
        {
            if (startNewGameButton != null)
            {
                startNewGameButton.onClick.AddListener(OnStartNewGameClicked);
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
                continueButton.interactable = PlayerPrefs.HasKey("LastScene");
            }
        }

        private void OnStartNewGameClicked()
        {
            if (Loader.Instance != null)
            {
                Loader.Instance.StartNewGame();
            }
            else
            {
                // Fallback: directly load the main scene
                Debug.LogWarning("Loader instance not found, loading main scene directly");
                PlayerPrefs.DeleteKey("LastScene");
                PlayerPrefs.Save();
                UnityEngine.SceneManagement.SceneManager.LoadScene("Main");
            }
        }

        private void OnContinueClicked()
        {
            if (Loader.Instance != null)
            {
                Loader.Instance.ContinueGame();
            }
            else
            {
                // Fallback: directly load the last scene or main scene
                Debug.LogWarning("Loader instance not found, loading last scene directly");
                string lastScene = PlayerPrefs.GetString("LastScene", "Main");
                UnityEngine.SceneManagement.SceneManager.LoadScene(lastScene);
            }
        }
    }
}