using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class GameApiManager : MonoBehaviour
    {
        public static GameApiManager Instance = null;
        public class RegisterResponse
        {
            public long ResponseCode { get; set; }
            public bool Success;
        }
        public class LoginResponse
        {
            public long ResponseCode { get; set; }
            public string Id;
            public string DisplayName;
            public string Token;
            public string Metadata;
            public string FCM;
        }
        public class EventInfo
        {
            public enum EventStatus
            {
                NotStarted = 0,
                Started = 1,
                Processing = 2,
                Finished = 3,
            }
            public long Id { get; set; }
            public string Title { get; set; }
            public string Banner { get; set; }
            public string Metadata { get; set; }
            public int Status { get; set; }
            public double Prize { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public class EventWinnerInfo
            {
                public long UserId { get; set; }
                public string DisplayName { get; set; }
                public string Metadata { get; set; }
                public double Prize { get; set; }
                public int Rank { get; set; }
            }
            public List<EventWinnerInfo> Winners { get; set; }
        }
        public class EventLevelInfo
        {
            public long Id { get; set; }
            public long EventId { get; set; }
            public long LevelId { get; set; }
            public string Title { get; set; }
            public string Metadata { get; set; }
            public int Points { get; set; }
            public bool IsCheckPoint { get; set; }
            public string AssetBundle { get; set; }
            public string Banner { get; set; }
            public bool Portrait { get; set; }
        }
        public class EventPointItem
        {
            public string UserId { get; set; }
            public string DisplayName { get; set; }
            public string Metadata { get; set; }
            public int Point { get; set; }
            public int Rank { get; set; }
            public long MaxLevelId { get; set; }
        }
        public class SourceInfo
        {
            public string Name { get; set; }
            public float Value { get; set; }
        }

        public class EventPointItems
        {
            public List<EventPointItem> items;
            public int itemCount;
            public int eventStatus;
        }
        public class ShopItem
        {
            public long Id { get; set; }
            public string Title { get; set; }
            public float Price { get; set; }
            public string Icon { get; set; }
            public string Sku { get; set; }
        }
        public class Transaction
        {
            public long Id { get; set; }
            public string UserId { get; set; }
            public long ItemId { get; set; }
            public string Address { get; set; }
            public int Status { get; set; }
            public bool IsNew { get; set; }
            public bool Confirmed { get; set; }
            public DateTime CreatedDate { get; set; }

        }
        public class CompletedEvent
        {
            public long Id { get; set; }
            public long EventId { get; set; }
            public string UserId { get; set; }
            public int Rank { get; set; }
            public int Status { get; set; }
        }

        [NonSerialized]
        public string Token = string.Empty;

        private Dictionary<long, long> PendingEventRequests = new Dictionary<long, long>();

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            if (PlayerPrefs.HasKey("Token"))
                Token = PlayerPrefs.GetString("Token");
        }

        public string GetAssetBundleDownloadPath(string key)
        {
            return NetworkManager.Instance.ServerAddress + "/AssetBundles/" + key;
        }
        public string GetImageDownloadPath(string key)
        {
            return NetworkManager.Instance.ServerAddress + "/Images/" + key;
        }


        public async Task<bool> Register(string deviceId)
        {
            var response = await NetworkManager.Instance.Post<RegisterResponse>("/api/User/Register",
                new Dictionary<string, object> { { "DeviceId", deviceId }, { "Password", deviceId } });
            if (response.Data == null)
                return false;
            return response.Data.Success;
        }
        public async Task<LoginResponse> Login(string deviceId)
        {
            var response = await NetworkManager.Instance.Post<LoginResponse>("/api/User/Login", new Dictionary<string, object> { { "DeviceId", deviceId }, { "Password", deviceId } });
            if (response.Data == null)
                return null;
            Token = response.Data.Token;
            PlayerPrefs.SetString("Token", Token);
            return response.Data;
        }
        public async Task<List<EventInfo>> GetEvents()
        {
            var response = await NetworkManager.Instance.Get<List<EventInfo>>("/api/Event/GetAll", null, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<EventInfo> GetEvent(long eventId)
        {
            var response = await NetworkManager.Instance.Get<EventInfo>("/api/Event/Get", new Dictionary<string, string> { { "EventId", eventId.ToString() } }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<List<EventLevelInfo>> GetEventLevels(long eventId)
        {
            var response = await NetworkManager.Instance.Get<List<EventLevelInfo>>("/api/Event/GetLevels", new Dictionary<string, string> { { "EventId", eventId.ToString() } }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<bool> StartEventLevel(long eventId, long levelId)
        {
            var response = await NetworkManager.Instance.Post<LoginResponse>("/api/Event/StartLevel", new Dictionary<string, object> {
            { "EventId", eventId },
            { "LevelId", levelId },
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            return response.ResponseCode == 200;
        }
        public async Task<Tuple<bool, EventInfo>> CompleteEventLevel(long eventId, long levelId, long duration, string logs)
        {
            while (PendingEventRequests.ContainsKey(eventId))
                await Task.Delay(100);
            PendingEventRequests.Add(eventId, eventId);
            var response = await NetworkManager.Instance.Post<EventInfo>("/api/Event/CompleteLevel", new Dictionary<string, object> {
            { "EventId", eventId },
            { "LevelId", levelId },
            { "Logs", logs },
            { "Duration", duration },
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            PendingEventRequests.Remove(eventId);
            return new Tuple<bool, EventInfo>(response.ResponseCode == 200, response.Data);
        }
        public async Task<bool> FailEventLevel(long eventId, long levelId, int duration, string logs)
        {
            while (PendingEventRequests.ContainsKey(eventId))
                await Task.Delay(100);
            PendingEventRequests.Add(eventId, eventId);
            var response = await NetworkManager.Instance.Post<LoginResponse>("/api/Event/FailLevel", new Dictionary<string, object> {
            { "EventId", eventId },
            { "LevelId", levelId },
            { "Logs", logs },
            { "Duration", duration },
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            PendingEventRequests.Remove(eventId);
            return response.ResponseCode == 200;
        }
        public async Task<List<long>> GetEventCompletedLevels(long eventId)
        {
            while (PendingEventRequests.ContainsKey(eventId))
                await Task.Delay(100);
            var response = await NetworkManager.Instance.Get<List<long>>("/api/Event/CompletedLevels", new Dictionary<string, string> {
            { "eventId", eventId.ToString() },
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<EventPointItems> GetEventPoints(long eventId, int skip = 0, int take = 20)
        {
            while (PendingEventRequests.ContainsKey(eventId))
                await Task.Delay(100);
            var response = await NetworkManager.Instance.Get<EventPointItems>("/api/Event/GetPoints",
                new Dictionary<string, string> { { "eventId", eventId.ToString() }, { "skip", skip.ToString() }, { "take", take.ToString() } },
                new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<List<CompletedEvent>> GetCompletedEvents()
        {
            var response = await NetworkManager.Instance.Get<List<CompletedEvent>>("/api/Event/CompletedEvents", new Dictionary<string, string> { },
                new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<bool> CollectEventPrize(long eventId)
        {
            var response = await NetworkManager.Instance.Post<List<CompletedEvent>>("/api/Event/CollectEventPrize", new Dictionary<string, object> {
            { "EventId", eventId }
        },
                new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            return response.ResponseCode == 200;
        }
        public async Task<List<SourceInfo>> GetSources()
        {
            var response = await NetworkManager.Instance.Get<List<SourceInfo>>("/api/User/GetSources", null, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<bool> UseSource(string sourceName, float amount)
        {
            var response = await NetworkManager.Instance.Post<object>("/api/User/UseSource", new Dictionary<string, object> {
            { "SourceName", sourceName },
            { "Amount", amount },
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            return response.ResponseCode == 200;
        }

        public async Task<List<ShopItem>> GetShopItems()
        {
            var response = await NetworkManager.Instance.Get<List<ShopItem>>("/api/Settings/GetShopItems", null, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }
        public async Task<List<SourceInfo>> ClaimBuy(long itemId, string receipt)
        {
            var response = await NetworkManager.Instance.Post<List<SourceInfo>>("/api/Shop/Claim", new Dictionary<string, object> {
            { "itemId", itemId },
            { "receipt", receipt }
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.Data == null)
                return null;
            return response.Data;
        }

        public async Task<bool> SetFCMToken(string token)
        {
            var response = await NetworkManager.Instance.Post<bool>("/api/User/SetFCM", new Dictionary<string, object> {
            { "token", token },
        }, new Dictionary<string, string> { { "Authorization", $"Bearer {Token}" } });
            if (response.ResponseCode == 200)
            {
                return response.Data;
            }
            return false;
        }

    }
}