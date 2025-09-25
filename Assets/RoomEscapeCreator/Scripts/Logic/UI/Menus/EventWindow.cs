using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace RoomScape
{
    public class EventWindow : Window
    {
        public EventLevelsItem levelPrefab = null;
        public Transform levelsContainer = null;
        public EventsManager.EventInfo eventInfo = null;
        public VerticalScrollSnap verticalScrollSnap = null;
        public Leaderboard leaderboard = null;
        public LevelsProgress levelsProgress = null;
        public RectTransform levelsProgressTransform = null;
        public RectTransform levelProgressContainer = null;
        private EventLevelsItem lastLevelItem = null;
        public GameObject loadingObject = null;
        public RTLTMPro.RTLTextMeshPro loadProgressText = null;
        public GameObject contentContainer = null;
        public GameObject finishedContentContainer = null;
        public GameObject networkProblemContainer = null;
        public RTLTMPro.RTLTextMeshPro winnerNameText = null;
        public Image banner = null;
        public AvatarDisplayer winnerAvatar = null;
        private bool isDestroyed = false;

        public override void Start()
        {
            base.Start();
            Load();
        }
        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }
        public override Task Closing()
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("Events");
            return base.Closing();
        }
        private async void Load()
        {
            loadingObject.SetActive(true);
            contentContainer.SetActive(false);
            finishedContentContainer.SetActive(false);
            if (await eventInfo.LoadLevels())
            {
                var count = eventInfo.levels.Count;
                var paths = new List<string>();
                for (int i = 0; i < count; i++)
                {
                    var path = GameApiManager.Instance.GetAssetBundleDownloadPath(eventInfo.levels[i].info.AssetBundle);
                    paths.Add(path);
                }
                bool loaded = await AssetsManager.Instance.PreLoadResources(paths, 1, (progress) =>
                {
                    loadProgressText.text = (int)(progress * 100) + "%";
                });

                if (isDestroyed)
                    return;
                if (loaded)
                {
                    if (eventInfo.info.Status != (int)GameApiManager.EventInfo.EventStatus.Finished)
                    {
                        if (eventInfo.levels.Count > 0)
                        {
                            loadingObject.SetActive(false);
                            contentContainer.SetActive(true);

                            leaderboard.EventId = eventInfo.info.Id;
                            bool leaderboardLoaed, eventFinished;
                            (leaderboardLoaed, eventFinished) = await leaderboard.Load();
                            if (leaderboardLoaed)
                            {
                                List<int> checkPoints = new List<int>();
                                int lastReachedLevel = 0;
                                var clevels = await GameApiManager.Instance.GetEventCompletedLevels(eventInfo.info.Id);
                                if (clevels != null)
                                {
                                    var levels = eventInfo.levels;
                                    var maxLevel = levels.Where(l => clevels.Contains(l.info.LevelId)).LastOrDefault();
                                    int maxLevelIndex = 0;
                                    if (maxLevel == null)
                                        maxLevel = eventInfo.levels[0];
                                    else
                                        maxLevelIndex = levels.IndexOf(maxLevel) + 1;

                                    if (levels != null)
                                    {
                                        for (int i = 0; i < eventInfo.levels.Count; i++)
                                        {
                                            var levelInfo = levels[i];
                                            var level = Instantiate(levelPrefab, levelsContainer);
                                            lastLevelItem = level;
                                            level.eventInfo = eventInfo;
                                            level.levelInfo = levelInfo;
                                            level.LevelId = levelInfo.info.LevelId;
                                            level.levelText.text = LocalizationManager.GetTranslation(levelInfo.info.Title);
                                            level.IsLocked = i > maxLevelIndex;
                                            level.IsVerified = LevelManager.Instance.IsLevelCompletedAndVerified(levelInfo.info.LevelId);
                                            level.Portrait = levelInfo.info.Portrait;
                                            level.LoadLevelImage();

                                            if (levelInfo.info.IsCheckPoint)
                                                checkPoints.Add(i + 1);
                                            if (i <= maxLevelIndex)
                                                lastReachedLevel = i;
                                        }
                                    }

                                    levelsProgress.SetData(eventInfo.levels.Count, checkPoints, lastReachedLevel);

                                    verticalScrollSnap.StartingScreen = lastReachedLevel;
                                    verticalScrollSnap.GoToScreen(lastReachedLevel);
                                    verticalScrollSnap.enabled = true;
                                    verticalScrollSnap.UpdateLayout();
                                }
                                else
                                {
                                    loadingObject.SetActive(false);
                                    contentContainer.SetActive(false);
                                    networkProblemContainer.gameObject.SetActive(true);
                                }
                            }
                            else if (!eventFinished)
                            {
                                loadingObject.SetActive(false);
                                contentContainer.SetActive(false);
                                networkProblemContainer.gameObject.SetActive(true);
                            }
                            else //event is finished
                            {
                                loadingObject.SetActive(true);
                                contentContainer.SetActive(false);
                                var ev = await EventsManager.Instance.FetchEvent(eventInfo.info.Id);
                                if (ev != null)
                                {
                                    LoadFinishedEvent(ev);
                                }
                                else
                                {
                                    loadingObject.SetActive(false);
                                    networkProblemContainer.gameObject.SetActive(true);
                                }
                            }
                        }
                        else
                        {
                            loadingObject.SetActive(false);
                            networkProblemContainer.gameObject.SetActive(true);
                        }
                    }
                    else // if finished
                    {
                        LoadFinishedEvent(eventInfo);
                    }
                }
                else
                {
                    loadingObject.SetActive(false);
                    networkProblemContainer.gameObject.SetActive(true);
                }
            }
            else
            {
                loadingObject.SetActive(false);
                networkProblemContainer.gameObject.SetActive(true);
            }

        }

        private async void LoadFinishedEvent(EventsManager.EventInfo eventInfo)
        {
            banner.sprite = await eventInfo.LoadBanner();
            if (eventInfo.info.Winners != null && eventInfo.info.Winners.Count > 0)
            {
                var winner = eventInfo.info.Winners[0];
                winnerNameText.text = string.IsNullOrWhiteSpace(winner.DisplayName) ? "GuestUser" : winner.DisplayName;
                if (!string.IsNullOrWhiteSpace(winner.Metadata))
                {
                    var MetadataObj = JsonConvert.DeserializeObject<JObject>(winner.Metadata);
                    if (MetadataObj != null)
                    {
                        winnerAvatar.Load(MetadataObj.Value<string>("Avatar"));
                    }
                }
            }

            loadingObject.SetActive(false);
            finishedContentContainer.SetActive(true);
        }
        private void Update()
        {
            if (lastLevelItem != null)
            {
                var pos = levelProgressContainer.position;
                levelProgressContainer.sizeDelta = levelsProgressTransform.sizeDelta;
                levelProgressContainer.position = new Vector3(pos.x, lastLevelItem.transform.position.y, pos.z);
                pos = levelProgressContainer.localPosition;
                levelProgressContainer.localPosition = new Vector3(pos.x, pos.y + lastLevelItem.thisTransform.sizeDelta.y / 2, pos.z);
            }
        }
    }
}