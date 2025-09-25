using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;

namespace RoomScape
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance = null;
        public class PlayerLevelInfo
        {
            public long eventId;
            public long levelId;
            public bool passed = false;
            public List<Building.OperationLog> Operations = null;
            public long duration = 0;
            public bool verified = false;
        }
        private Dictionary<long, PlayerLevelInfo> playerLevels = new Dictionary<long, PlayerLevelInfo>();
        private const string PlayerLevelsPrefsName = "PlayerLevels";

        public event Action<long, long, List<Building.OperationLog>, long> OnLevelSuccess = null;
        public event Action<long, long> OnLevelFail = null;

        public GameLevelsList levels = null;
        private int lastPlayedLevelIndex = -1;
        private bool isDestroyed = false;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            DontDestroyOnLoad(gameObject);
            if (PlayerPrefs.HasKey(PlayerLevelsPrefsName))
                playerLevels = JsonConvert.DeserializeObject<Dictionary<long, PlayerLevelInfo>>(PlayerPrefs.GetString(PlayerLevelsPrefsName));

            lastPlayedLevelIndex = -1;
            for (int i = levels.Levels.Count - 1; i >= 0; i--)
            {
                var level = levels.Levels[i];
                if (playerLevels.ContainsKey(level.Id))
                {
                    lastPlayedLevelIndex = i;
                    break;
                }
            }

            GameManager.Instance.OnLogin += OnLogin;
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnLogin -= OnLogin;
            isDestroyed = true;
        }

        private void OnLogin()
        {
            CheckCompletedEvents();
        }

        public async void CheckCompletedEvents()
        {
            var building = FindObjectOfType<Building>();
            if (building == null) //if not in game
            {
                var eventsList = await GameApiManager.Instance.GetCompletedEvents();
                if (isDestroyed)
                    return;
                if (eventsList != null && eventsList.Count > 0)
                {
                    CheckCompletedEvent(eventsList[0]);
                }
            }
        }

        private async void CheckCompletedEvent(GameApiManager.CompletedEvent completedEventInfo)
        {
            var events = await EventsManager.Instance.GetEvents();
            //var eventInfo = await EventsManager.Instance.FetchEvent(completedEventInfo.EventId);
            //if (eventInfo == null)
            //    return;
            if (isDestroyed)
                return;
            var building = FindObjectOfType<Building>();
            if (building == null) //if not in game
            {
                //if (eventInfo.info.Winners != null && eventInfo.info.Winners.Count > 0)
                //{
                var eventInfo = EventsManager.Instance.GetEvent(completedEventInfo.EventId);
                if (eventInfo != null)
                {
                    var windowName = WindowManager.Instance.GetWindowOnTop().name;
                    WindowManager.Instance.CloseAll();
                    var window = WindowManager.Instance.ShowWindow("EventPrize") as EventPrizeWindow;
                    window.Show(eventInfo);
                    window.OnClosed += () =>
                    {
                        WindowManager.Instance.ShowWindow(windowName);
                    };
                }
            }
        }

        public void ClearHistory()
        {
            PlayerPrefs.DeleteAll();
        }

        public bool VerifyLevel(long levelId)
        {
            if (playerLevels.TryGetValue(levelId, out var level))
            {
                level.verified = true;
                PlayerPrefs.SetString(PlayerLevelsPrefsName, JsonConvert.SerializeObject(playerLevels));
                return true;
            }
            else
            {
                playerLevels.Add(levelId, new PlayerLevelInfo()
                {
                    levelId = levelId,
                    duration = 0,
                    eventId = 1,
                    Operations = null,
                    passed = true,
                    verified = true
                });
            }
            return false;
        }

        public async void LoadLevel(long eventId, long levelId, string assetBundle = "", bool editMode = false, bool isLevelPortrait = false)
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("LevelLoaderMenu");
            try
            {
                var resourcePath = "";
                var index = levels.Levels.FindIndex(l => l.Id.Equals(levelId));
                if (index >= 0)
                    resourcePath = levels.Levels[index].ResourceName;
                else
                    resourcePath = GameApiManager.Instance.GetAssetBundleDownloadPath(assetBundle);

                await AssetsManager.Instance.LoadResource(resourcePath, 1);
                bool networkRequestDone = false;
                if (GameManager.Instance.IsLoggedIn && !editMode)
                    networkRequestDone = await GameApiManager.Instance.StartEventLevel(eventId, levelId);
                if (eventId > 1 && !networkRequestDone)
                {
                    WindowManager.Instance.CloseAll();
                    var msgBox = WindowManager.Instance.ShowWindow("MessageBox") as MessageBoxMenu;
                    msgBox.Show(LocalizationManager.GetTranslation("NetworkProblem"));
                    msgBox.OnAccepted += () =>
                    {
                        var eventInfo = EventsManager.Instance.GetEvent(eventId);
                        var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
                        window.eventInfo = eventInfo;
                    };
                    return;
                }

                bool isPortrait = Screen.width < Screen.height;
                var resource = AssetsManager.Instance.GetResourceFromPath(resourcePath, out var relativePath);
                Building.BuildingData buildingData = resource.GetBuilding();
                if (buildingData != null)
                {
                    if (isPortrait == isLevelPortrait)
                    {
                        BuildingBuilder.Instance.CreateBuilding(eventId, levelId, resourcePath, editMode, isLevelPortrait);
                        WindowManager.Instance.CloseAll();
                        AudioManager.Instance.StopMusic("MenuMusic");
                        AudioManager.Instance.PlayMusic("InGameMusic");
                        return;
                    }
                    else
                    {
                        var eventInfo = EventsManager.Instance.GetEvent(eventId);
                        if (eventInfo != null)
                        {
                            var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
                            window.eventInfo = eventInfo;
                        }
                        else
                        {
                            WindowManager.Instance.ShowWindow("Levels");
                        }

                        UIManager.Instance.ShowMessage("Level is " + (isLevelPortrait ? "portrait" : "landscape"));
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
                Debug.LogError(ex.StackTrace);
                WindowManager.Instance.CloseAll();
                var eventInfo = EventsManager.Instance.GetEvent(eventId);
                if (eventInfo != null)
                {
                    var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
                    window.eventInfo = eventInfo;
                }
                else
                {
                    WindowManager.Instance.ShowWindow("Levels");
                }
                return;
            }
            WindowManager.Instance.CloseAll();
        }

        public async void LevelSuccess(long eventId, long levelId, bool passed, List<Building.OperationLog> operations, long duration, bool portrait = false)
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("LevelLoaderMenu");

            SaveLevelProgress(eventId, levelId, passed, operations, duration);
            OnLevelSuccess?.Invoke(eventId, levelId, operations, duration);

            var ev = EventsManager.Instance.GetEvent(eventId);
            if (ev != null)
            {
                var levelInfo = ev.levels.FirstOrDefault(l => l.info.LevelId == levelId);
                if (levelInfo != null)
                {
                    var path = GameApiManager.Instance.GetAssetBundleDownloadPath(levelInfo.info.AssetBundle);
                    AssetsManager.Instance.UnloadResource(path);
                }
            }

            Resources.UnloadUnusedAssets();

            if (GameManager.Instance.IsLoggedIn && eventId != 1)
            {
                TryToSendEventLevelResult(eventId, levelId, passed, operations, duration, portrait);
                return;
            }
            else
            {
                var result = await GameApiManager.Instance.CompleteEventLevel(eventId, levelId, duration, JsonConvert.SerializeObject(operations));
                if (result.Item1)
                {
                    VerifyLevel(levelId);
                }
            }
            WindowManager.Instance.CloseAll();
            var window = WindowManager.Instance.ShowWindow(nameof(LevelCompleteMenu)) as LevelCompleteMenu;
            window.ShowInfo(true, 3, duration, eventId, levelId, portrait);
        }
        public async void LevelFailed(long eventId, long levelId, long duration, bool portrait)
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("LevelLoaderMenu");

            OnLevelFail?.Invoke(eventId, levelId);

            var ev = EventsManager.Instance.GetEvent(eventId);
            if (ev != null)
            {
                var levelInfo = ev.levels.FirstOrDefault(l => l.info.LevelId == levelId);
                if (levelInfo != null)
                {
                    var path = GameApiManager.Instance.GetAssetBundleDownloadPath(levelInfo.info.AssetBundle);
                    AssetsManager.Instance.UnloadResource(path);
                }
            }

            Resources.UnloadUnusedAssets();

            if (GameManager.Instance.IsLoggedIn)
            {
                var result = await GameApiManager.Instance.FailEventLevel(eventId, levelId, 0, "");
                //if (!result)
                //    RestartGameForNetworkFailure();
            }
            WindowManager.Instance.CloseAll();
            var window = WindowManager.Instance.ShowWindow(nameof(LevelCompleteMenu)) as LevelCompleteMenu;
            window.ShowInfo(false, 0, duration, eventId, levelId, portrait);
        }

        private async void TryToSendEventLevelResult(long eventId, long levelId, bool passed, List<Building.OperationLog> operations, long duration, bool portrait)
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("LevelLoaderMenu");
            var result = await GameApiManager.Instance.CompleteEventLevel(eventId, levelId, duration, JsonConvert.SerializeObject(operations));
            if (result.Item1)
            {
                var eventInfo = result.Item2;
                if (eventInfo != null) //event is finished
                {
                    EventsManager.Instance.SetEventInfo(eventInfo);
                    var evInfo = EventsManager.Instance.GetEvent(eventInfo.Id);

                    var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
                    window.eventInfo = evInfo;
                }
                else
                {
                    WindowManager.Instance.CloseAll();
                    var window = WindowManager.Instance.ShowWindow(nameof(LevelCompleteMenu)) as LevelCompleteMenu;
                    window.ShowInfo(true, 3, duration, eventId, levelId, portrait);
                }
            }
            else
            {
                WindowManager.Instance.CloseAll();
                var msgBox = WindowManager.Instance.ShowWindow("MessageBox") as MessageBoxMenu;
                msgBox.Show(LocalizationManager.GetTranslation("LevelResultFailedToSend"), true);
                msgBox.OnAccepted += () =>
                {
                    TryToSendEventLevelResult(eventId, levelId, passed, operations, duration, portrait);
                };
                msgBox.OnDeclined += () =>
                {
                    var eventInfo = EventsManager.Instance.GetEvent(eventId);
                    var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
                    window.eventInfo = eventInfo;
                };
                return;
            }
        }
        private void SaveLevelProgress(long eventId, long levelId, bool passed, List<Building.OperationLog> operations, long duration)
        {
            PlayerLevelInfo levelInfo = new PlayerLevelInfo();
            if (playerLevels.ContainsKey(levelId))
                levelInfo = playerLevels[levelId];
            else
                playerLevels.Add(levelId, levelInfo);

            levelInfo.eventId = eventId;
            levelInfo.levelId = levelId;
            levelInfo.passed = passed;
            levelInfo.duration = duration;
            levelInfo.Operations = operations;

            PlayerPrefs.SetString(PlayerLevelsPrefsName, JsonConvert.SerializeObject(playerLevels));

            var index = levels.Levels.FindIndex(l => l.Id.Equals(levelId));
            lastPlayedLevelIndex = Math.Max(lastPlayedLevelIndex, index);
        }

        public int GetLevelIndex(long levelId)
        {
            return levels.Levels.FindIndex(l => l.Id == levelId);
        }

        public GameLevelsList.LevelInfo GetLevelByIndex(int index)
        {
            if (index > -1 && levels.Levels.Count > index)
                return levels.Levels[index];
            return null;
        }
        public List<GameLevelsList.LevelInfo> GetLevels()
        {
            return levels.Levels;
        }
        public Dictionary<long, PlayerLevelInfo> GetPlayerLevels()
        {
            return playerLevels;
        }

        public bool IsLevelCompleted(long levelId)
        {
            var index = levels.Levels.FindIndex(l => l.Id.Equals(levelId));
            if (index >= 0 && index <= lastPlayedLevelIndex + 1)
                return true;
            return false;
        }
        public bool IsLevelCompletedAndVerified(long levelId)
        {
            var index = levels.Levels.FindIndex(l => l.Id.Equals(levelId));
            if (index >= 0 && index <= lastPlayedLevelIndex + 1)
            {
                if (playerLevels.TryGetValue(levelId, out var level))
                    return level.verified;
            }
            return false;
        }
    }
}