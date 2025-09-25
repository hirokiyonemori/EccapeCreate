using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace RoomScape
{
    public class EventsManager : MonoBehaviour
    {
        public static EventsManager Instance = null;
        public const long eventsCacheDuration = 5 * 60 * 1000;//5 min
        public long lastCacheTime = 0;
        private bool gettingEvents = false;

        public class EventLevelInfo
        {
            public GameApiManager.EventLevelInfo info = null;
            private Sprite banner = null;
            private bool isLoading = false;
            public async Task<Sprite> LoadBanner()
            {
                if (banner != null)
                    return banner;
                while (isLoading)
                    await Task.Delay(30);
                isLoading = true;
                banner = await Instance.LoadBanner(GameApiManager.Instance.GetImageDownloadPath(info.Banner));
                isLoading = false;
                return banner;
            }
        }
        public class EventInfo
        {
            public GameApiManager.EventInfo info = null;
            private Sprite banner = null;
            private bool isLoading = false;
            public List<EventLevelInfo> levels = null;
            public async Task<Sprite> LoadBanner()
            {
                if (banner != null)
                    return banner;
                while (isLoading)
                    await Task.Delay(30);
                isLoading = true;
                banner = await Instance.LoadBanner(GameApiManager.Instance.GetImageDownloadPath(info.Banner));
                isLoading = false;
                return banner;
            }
            public async Task<bool> LoadLevels()
            {
                if (levels != null)
                    return true;
                var levelsInfo = await GameApiManager.Instance.GetEventLevels(info.Id);
                if (levelsInfo != null)
                    levels = levelsInfo.Select(l => new EventLevelInfo() { info = l }).ToList();
                return levels != null;
            }
        }
        private List<EventInfo> events = null;

        private Dictionary<string, Sprite> banners = new Dictionary<string, Sprite>();
        private Dictionary<string, string> loadingBanners = new Dictionary<string, string>();

        public event Action<bool> OnEventsUpdated = null;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            _ = UpdateEvents();
        }

        public bool IsLoading()
        {
            return gettingEvents;
        }

        public EventInfo GetEvent(long id, bool forceGet = false)
        {
            if (events == null)
                return null;
            return events.FirstOrDefault(e => e.info.Id == id);
        }
        public async Task<EventInfo> FetchEvent(long id)
        {
            if (events == null)
                return null;
            var eventInfo = events.FirstOrDefault(e => e.info.Id == id);
            var newInfo = await GameApiManager.Instance.GetEvent(id);
            if (eventInfo == null)
            {
                var info = new EventInfo()
                {
                    info = newInfo
                };
                events.Add(info);
                _ = info.LoadBanner();
            }
            else
            {
                eventInfo.info = newInfo;
            }
            return eventInfo;
        }
        public void SetEventInfo(GameApiManager.EventInfo evInfo)
        {
            if (events == null)
                return;
            var eventInfo = events.FirstOrDefault(e => e.info.Id == evInfo.Id);
            if (eventInfo == null)
            {
                var info = new EventInfo()
                {
                    info = evInfo
                };
                events.Add(info);
                _ = info.LoadBanner();
            }
            else
            {
                eventInfo.info = evInfo;
            }
        }

        public async Task<List<EventInfo>> GetEvents()
        {
            if (events == null || Building.GetCurrentUnixTimestampMillis() - lastCacheTime >= eventsCacheDuration)
            {
                await UpdateEvents();
                if (events != null)
                    lastCacheTime = Building.GetCurrentUnixTimestampMillis();
            }
            while (gettingEvents)
                await Task.Delay(30);
            return events;
        }

        public async Task UpdateEvents()
        {
            if (events != null || Building.GetCurrentUnixTimestampMillis() - lastCacheTime < eventsCacheDuration)
                return;
            if (gettingEvents)
                return;
            gettingEvents = true;
            var eventsList = await GameApiManager.Instance.GetEvents();
            if (eventsList != null)
            {
                events = new List<EventInfo>();
                for (int i = 0; i < eventsList.Count; i++)
                {
                    var ev = eventsList[i];
                    var info = new EventInfo()
                    {
                        info = ev
                    };
                    events.Add(info);
                    _ = info.LoadBanner();
                }
            }
            gettingEvents = false;
            await Task.Delay(100);
            OnEventsUpdated?.Invoke(eventsList != null);
        }


        public async Task<Sprite> LoadBanner(string url, Action<Sprite> OnLoaded = null)
        {
            while (loadingBanners.ContainsKey(url))
                await Task.Delay(30);
            if (banners.TryGetValue(url, out var sprite))
            {
                OnLoaded?.Invoke(sprite);
                return sprite;
            }
            loadingBanners.Add(url, url);
            var texture = await GetRemoteTexture(url);
            loadingBanners.Remove(url);
            if (texture != null)
            {
                Sprite sp = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(texture.width / 2, texture.height / 2));
                if (sp != null)
                {
                    banners.Add(url, sp);
                    OnLoaded?.Invoke(sp);
                    return sp;
                }
            }
            OnLoaded?.Invoke(null);
            return null;
        }

        public static async Task<Texture2D> GetRemoteTexture(string url)
        {
            using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(url))
            {
                // begin request:
                var asyncOp = www.SendWebRequest();

                // await until it's done: 
                while (asyncOp.isDone == false)
                    await Task.Delay(1000 / 30);//30 hertz

                // read results:
                if (www.isNetworkError || www.isHttpError)
                // if( www.result!=UnityWebRequest.Result.Success )// for Unity >= 2020.1
                {
                    // log error:
#if DEBUG
                    Debug.Log($"{www.error}, URL:{www.url}");
#endif

                    // nothing to return on error:
                    return null;
                }
                else
                {
                    // return valid results:
                    return DownloadHandlerTexture.GetContent(www);
                }
            }
        }

#if UNITY_EDITOR
        /*public float DesignWidth = 1280.0f;
        public float DesignHeight = 720.0f;
        private void OnGUI()
        {
            if (!WindowManager.Instance.IsWindowOnTop("MainMenu"))
                return;
            //Calculate change aspects
            float resX = (float)(Screen.width) / DesignWidth;
            float resY = (float)(Screen.height) / DesignHeight;
            //Set matrix
            GUI.matrix = Matrix4x4.TRS(new Vector3(0, 0, 0), Quaternion.identity, new Vector3(resX, resY, 1));

            GUIStyle myButtonStyle = new GUIStyle(GUI.skin.button);
            myButtonStyle.fontSize = 30;

            if (GUI.Button(new Rect(310, 10, 300, 60), new GUIContent("Export Asset Bundle"), myButtonStyle))
            {
                ExportAssetBundleWindow.ShowWindow();
            }
        }*/
#endif
    }
}