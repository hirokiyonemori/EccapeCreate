using UnityEngine;

namespace RoomScape
{
    /// <summary>
    /// Manager classes initializer that ensures all required managers are present in the scene
    /// </summary>
    public class ManagerInitializer : MonoBehaviour
    {
        [Header("Required Managers")]
        [SerializeField] private GameObject gameManagerPrefab;
        [SerializeField] private GameObject levelManagerPrefab;
        [SerializeField] private GameObject assetsManagerPrefab;
        [SerializeField] private GameObject networkManagerPrefab;
        [SerializeField] private GameObject gameApiManagerPrefab;
        [SerializeField] private GameObject audioManagerPrefab;
        [SerializeField] private GameObject hintManagerPrefab;
        [SerializeField] private GameObject hintDataManagerPrefab;
        [SerializeField] private GameObject shopManagerPrefab;
        [SerializeField] private GameObject localizationManagerPrefab;
        [SerializeField] private GameObject eventsManagerPrefab;

        private void Awake()
        {
            InitializeManagers();
        }

        private void InitializeManagers()
        {
            // Initialize GameManager
            if (GameManager.Instance == null)
            {
                if (gameManagerPrefab != null)
                {
                    Instantiate(gameManagerPrefab);
                }
                else
                {
                    GameObject gameManagerObj = new GameObject("GameManager");
                    gameManagerObj.AddComponent<GameManager>();
                }
            }

            // Initialize LevelManager
            if (LevelManager.Instance == null)
            {
                if (levelManagerPrefab != null)
                {
                    Instantiate(levelManagerPrefab);
                }
                else
                {
                    GameObject levelManagerObj = new GameObject("LevelManager");
                    levelManagerObj.AddComponent<LevelManager>();
                }
            }

            // Initialize AssetsManager
            if (AssetsManager.Instance == null)
            {
                if (assetsManagerPrefab != null)
                {
                    Instantiate(assetsManagerPrefab);
                }
                else
                {
                    GameObject assetsManagerObj = new GameObject("AssetsManager");
                    assetsManagerObj.AddComponent<AssetsManager>();
                }
            }

            // Initialize NetworkManager
            if (NetworkManager.Instance == null)
            {
                if (networkManagerPrefab != null)
                {
                    Instantiate(networkManagerPrefab);
                }
                else
                {
                    GameObject networkManagerObj = new GameObject("NetworkManager");
                    networkManagerObj.AddComponent<NetworkManager>();
                }
            }

            // Initialize GameApiManager
            if (GameApiManager.Instance == null)
            {
                if (gameApiManagerPrefab != null)
                {
                    Instantiate(gameApiManagerPrefab);
                }
                else
                {
                    GameObject gameApiManagerObj = new GameObject("GameApiManager");
                    gameApiManagerObj.AddComponent<GameApiManager>();
                }
            }

            // Initialize AudioManager
            if (AudioManager.Instance == null)
            {
                if (audioManagerPrefab != null)
                {
                    Instantiate(audioManagerPrefab);
                }
                else
                {
                    GameObject audioManagerObj = new GameObject("AudioManager");
                    audioManagerObj.AddComponent<AudioManager>();
                }
            }

            // Initialize HintDataManager (CSV system)
            if (HintDataManager.Instance == null)
            {
                if (hintDataManagerPrefab != null)
                {
                    Instantiate(hintDataManagerPrefab);
                }
                else
                {
                    GameObject hintDataManagerObj = new GameObject("HintDataManager");
                    hintDataManagerObj.AddComponent<HintDataManager>();
                }
            }

            // Initialize HintManager
            if (HintManager.Instance == null)
            {
                if (hintManagerPrefab != null)
                {
                    Instantiate(hintManagerPrefab);
                }
                else
                {
                    GameObject hintManagerObj = new GameObject("HintManager");
                    hintManagerObj.AddComponent<HintManager>();
                }
            }

            // Initialize ShopManager
            if (ShopManager.Instance == null)
            {
                if (shopManagerPrefab != null)
                {
                    Instantiate(shopManagerPrefab);
                }
                else
                {
                    GameObject shopManagerObj = new GameObject("ShopManager");
                    shopManagerObj.AddComponent<ShopManager>();
                }
            }

            // Initialize LocalizationManager
            if (LocalizationManager.Instance == null)
            {
                if (localizationManagerPrefab != null)
                {
                    Instantiate(localizationManagerPrefab);
                }
                else
                {
                    GameObject localizationManagerObj = new GameObject("LocalizationManager");
                    localizationManagerObj.AddComponent<LocalizationManager>();
                }
            }

            // Initialize EventsManager
            if (EventsManager.Instance == null)
            {
                if (eventsManagerPrefab != null)
                {
                    Instantiate(eventsManagerPrefab);
                }
                else
                {
                    GameObject eventsManagerObj = new GameObject("EventsManager");
                    eventsManagerObj.AddComponent<EventsManager>();
                }
            }
        }

        /// <summary>
        /// Call this method to manually initialize all managers
        /// </summary>
        [ContextMenu("Initialize All Managers")]
        public void InitializeAllManagers()
        {
            InitializeManagers();
        }
    }
}
