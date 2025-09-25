using TweenLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using GameToolkit.Analytics;

namespace RoomScape
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance = null;
        private bool isLoggedIn = false;
        public UIProgressBar loadingProgress = null;
        public bool IsLoggedIn { get { return isLoggedIn; } }

        public event Action OnLogin = null;

        public class PlayerInfo
        {
            public string Id;
            public string DisplayName;
            public string Metadata;
            public string FCM;
            public event Action OnUpdated = null;
            public T GetMetadataProperty<T>(string property)
            {
                if (!string.IsNullOrWhiteSpace(Metadata))
                {
                    var MetadataObj = JsonConvert.DeserializeObject<JObject>(Metadata);
                    if (MetadataObj != null)
                    {
                        return MetadataObj.Value<T>(property);
                    }
                }
                return default(T);
            }
            public void ChangeMetadata(string metadata)
            {
                this.Metadata = metadata;
                OnUpdated?.Invoke();
            }
            public void ChangeSources(List<PlayerSourceInfo> Sources)
            {
                this.Sources = Sources;
                OnUpdated?.Invoke();
            }
            public class PlayerSourceInfo
            {
                private string name;
                public string Name { get { return name; } }
                private float value;
                public float Value { get { return value; } }
                public event Action OnChanged = null;

                public PlayerSourceInfo(string name, float value)
                {
                    this.name = name;
                    this.value = value;
                }

                public async Task<bool> Remove(float amount)
                {
                    var result = await GameApiManager.Instance.UseSource(Name, amount);
                    if (result)
                    {
                        value -= amount;
                        OnChanged?.Invoke();
                    }
                    return result;
                }
            }
            public List<PlayerSourceInfo> Sources = null;

            public PlayerSourceInfo GetSource(string name)
            {
                int index = Sources.FindIndex(s => s.Name == name);
                if (index >= 0)
                {
                    return Sources[index];
                }
                return null;
            }
        }

        public PlayerInfo CurrentPlayer = null;

        private bool isDestroyed = false;
        private bool tryingToVerifyPlayerLevels = false;

        public GameObject firebaseManager = null;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

#if UNITY_WEBGL || UNITY_ANDROID
        firebaseManager.gameObject.SetActive(true);
#endif
        }

        private void Start()
        {
            TryToLogin();
        }

        private void OnDestroy()
        {
            isDestroyed = true;
        }

        private async void TryToLogin()
        {
            float startTime = Time.time;
            loadingProgress.fillAmount = 0;
            var tweener = DoTween.To(() => loadingProgress.fillAmount, (value) => loadingProgress.fillAmount = value, 1, 5).SetDelay(0.5f);
            bool loggedIn = false;
            var response = await GameApiManager.Instance.Login(SystemInfo.deviceUniqueIdentifier);
            var value = loadingProgress.fillAmount;
            tweener.Kill();
            await Task.Delay((int)(Math.Max(0, 0.5f - (Time.time - startTime)) * 1000));
            tweener = DoTween.To(() => loadingProgress.fillAmount, (value) => loadingProgress.fillAmount = value, 1, 1f);
            if (response == null || string.IsNullOrEmpty(response.Token))
            {
            }
            else
            {
                var levels = await GameApiManager.Instance.GetEventCompletedLevels(1);
                if (levels != null)
                {
                    foreach (var level in levels)
                        LevelManager.Instance.VerifyLevel(level);
                    var sources = await GameApiManager.Instance.GetSources();
                    if (sources != null)
                    {
                        loggedIn = true;
                        CurrentPlayer = new PlayerInfo()
                        {
                            Id = response.Id,
                            DisplayName = string.IsNullOrWhiteSpace(response.DisplayName) ? "GuestUser" : response.DisplayName,
                            Metadata = response.Metadata,
                            FCM = response.FCM,
                            Sources = sources.Select(s => new PlayerInfo.PlayerSourceInfo(s.Name, s.Value)).ToList(),
                        };
#if USE_FIREBASE
                    SetFCM(FirebaseManager.Instance.FCMToken);
#endif
                    }
                }
            }
            while (tweener.IsPlaying())
                await Task.Delay(30);

            SceneManager.LoadScene("Main");
            while (LevelManager.Instance == null)
                await Task.Delay(30);

            LevelManager.Instance.OnLevelSuccess += async (eventKey, resourceName, operations, duration) =>
            {
            };
            LevelManager.Instance.OnLevelFail += async (eventKey, resourceName) =>
            {
            };
            if (loggedIn)
            {
                NetworkManager.Instance.ShowErrors = true;
                TryToVerifyPlayerLevels();

                isLoggedIn = true;
                OnLogin?.Invoke();
            }

#if EditMode && UNITY_EDITOR
            BuildingBuilder.CheckEditing();
#endif
        }

        private async void TryToVerifyPlayerLevels()
        {
            if (tryingToVerifyPlayerLevels)
                return;
            tryingToVerifyPlayerLevels = true;
            var playerLevels = LevelManager.Instance.GetPlayerLevels();
            if (playerLevels != null)
            {
                foreach (var level in playerLevels)
                {
                    var levelInfo = level.Value;
                    if (levelInfo.eventId == 1 && !levelInfo.verified)
                    {
                        await GameApiManager.Instance.StartEventLevel(levelInfo.eventId, levelInfo.levelId);
                        var result = await GameApiManager.Instance.CompleteEventLevel(levelInfo.eventId, levelInfo.levelId, levelInfo.duration, JsonConvert.SerializeObject(levelInfo.Operations));
                        if (isDestroyed)
                            return;
                        if (result.Item1 == false)
                        {
                            Invoke("TryToVerifyPlayerLevels", 30);
                            return;
                        }
                        else
                        {
                            LevelManager.Instance.VerifyLevel(levelInfo.levelId);
                        }
                    }
                }
            }
            tryingToVerifyPlayerLevels = false;
            Invoke("TryToVerifyPlayerLevels", 30);
        }

        private void RestartGameForNetworkFailure()
        {
            RestartGame();
        }

        public void RestartGame()
        {
            Debug.LogError("Not Implemented");
        }

        public void LogOut()
        {
            LevelManager.Instance.ClearHistory();
        }

        public async Task<bool> UseSource(string sourceName, int count)
        {
            if (CurrentPlayer != null)
            {
                if (CurrentPlayer.Sources != null)
                {
                    var source = CurrentPlayer.GetSource(sourceName);
                    if (source != null)
                    {
                        var result = await source.Remove(count);
                        return result;
                    }
                }
            }
            return false;
        }

        public async void SetFCM(string token)
        {
            if (Instance != null && Instance.CurrentPlayer != null && !string.IsNullOrEmpty(token))
            {
                if (Instance.CurrentPlayer.FCM != token)
                {
                    bool result = await GameApiManager.Instance.SetFCMToken(token);
                    if (result)
                        CurrentPlayer.FCM = token;
                }
            }
        }
        public async Task<bool> UseTip(int count)
        {
            return await UseSource("Tip", count);
        }
        /*#if UNITY_EDITOR
            private void OnGUI()
            {
                GUIStyle myStyle = new GUIStyle(GUI.skin.label);
                myStyle.fontSize = 30;

                GUI.skin.box.fontSize = 30;
                GUILayout.Label("ServerTime: " + NetworkManager.Instance.ServerTime, myStyle);
            }
        #endif*/
    }

}