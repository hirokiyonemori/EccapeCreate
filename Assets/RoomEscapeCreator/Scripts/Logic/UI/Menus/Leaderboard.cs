using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Scrmizu;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace RoomScape
{
    public class Leaderboard : MonoBehaviour
    {
        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public static long GetCurrentUnixTimestampMillis()
        {
            return (long)(DateTime.UtcNow - UnixEpoch).TotalMilliseconds;
        }

        public InfiniteScrollRect scrollRect = null;
        public long EventId = -1;
        private const int CountToFetch = 20;
        private int countFetched = 0;

        private class LeaderboardCacheInfo
        {
            public GameApiManager.EventPointItems items = null;
            public long cacheTime = 0;
        }
        private static Dictionary<string, LeaderboardCacheInfo> eventPointsCache = new Dictionary<string, LeaderboardCacheInfo>();
        public const int cacheDuration = 30000;

        public class LazyGroup
        {
            public long EventId = -1;
            public int skip = 0;
            public int take = 0;
            private bool isLoading = false;
            public async Task<GameApiManager.EventPointItems> Load()
            {
                while (isLoading)
                    await Task.Delay(30);
                var cacheKey = EventId + "_" + skip + "_" + take;
                if (eventPointsCache.ContainsKey(cacheKey))
                {
                    var info = eventPointsCache[cacheKey];
                    if (info != null)
                    {
                        if (GetCurrentUnixTimestampMillis() - info.cacheTime <= cacheDuration)
                            return info.items;
                    }
                    eventPointsCache.Remove(cacheKey);
                }
                isLoading = true;
                var response = await GameApiManager.Instance.GetEventPoints(EventId, skip, take);
                if (response != null)
                {
                    eventPointsCache.Add(cacheKey, new LeaderboardCacheInfo()
                    {
                        items = response,
                        cacheTime = GetCurrentUnixTimestampMillis(),
                    });
                    isLoading = false;
                    return response;
                }
                isLoading = false;
                return null;
            }
        }
        public class LazyItem
        {
            public int index = 0;
            public GameApiManager.EventPointItem item = null;
            public LazyGroup group = null;

            public async Task<bool> Load()
            {
                var response = await group.Load();
                if (response != null)
                {
                    item = response.items[index - group.skip];
                    return true;
                }
                return false;
            }
        }
        private void Start()
        {
        }

        public async Task<(bool, bool)> Load()
        {
            var response = await GameApiManager.Instance.GetEventPoints(EventId, countFetched, CountToFetch);
            if (response != null)
            {
                countFetched += CountToFetch;

                var group = new LazyGroup()
                {
                    EventId = EventId,
                    skip = 0,
                    take = CountToFetch,
                };
                var index = 0;
                var items = new List<LazyItem>();
                foreach (var item in response.items)
                {
                    items.Add(new LazyItem()
                    {
                        item = item,
                        group = group,
                        index = index,
                    });
                }

                var groupIndex = 0;
                for (int i = 0; i < response.itemCount - items.Count; i++)
                {
                    if (index == 20)
                    {
                        groupIndex++;
                        index = 0;
                        group = new LazyGroup()
                        {
                            EventId = EventId,
                            skip = groupIndex * CountToFetch,
                            take = CountToFetch,
                        };
                    }
                    else
                    {
                        index++;
                    }
                    items.Add(new LazyItem()
                    {
                        item = null,
                        group = group,
                        index = index,
                    });
                }

                scrollRect.SetItemData(items);

                if (response.eventStatus == (int)GameApiManager.EventInfo.EventStatus.Finished)
                {
                    return (true, true);
                }
                return (true, false);
            }
            else
            {
                return (false, false);
            }
        }

        public static void ClearCache(long EventId)
        {
            var keys = eventPointsCache.Keys.Where(k => k.StartsWith(EventId + "_")).ToList();
            foreach (var key in keys)
                eventPointsCache.Remove(key);
        }
    }
}