using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Scrmizu;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class LeaderboardScrollItem : MonoBehaviour, IInfiniteScrollItem
    {
        public Image NormalBG = null;
        public Image OwnBG = null;
        public RTLTMPro.RTLTextMeshPro RankText = null;
        public RTLTMPro.RTLTextMeshPro DisplayNameText = null;
        public RTLTMPro.RTLTextMeshPro PointText = null;
        public RTLTMPro.RTLTextMeshPro LevelNameText = null;
        public AvatarDisplayer Avatar = null;
        private Leaderboard.LazyItem itemData = null;
        private bool isDestroyed = false;
        private bool isReloading = false;

        void OnDestroy()
        {
            isDestroyed = true;
        }
        public void UpdateItemData(object data)
        {
            gameObject.SetActive(true);

            itemData = data as Leaderboard.LazyItem;
            Load();
        }

        private async void Load()
        {
            if (itemData != null)
            {
                if (itemData.item == null)
                    await itemData.Load();
                if (isDestroyed)
                    return;

                if (itemData.item != null)
                {
                    NormalBG.gameObject.SetActive(itemData.item.UserId != GameManager.Instance.CurrentPlayer.Id);
                    OwnBG.gameObject.SetActive(itemData.item.UserId == GameManager.Instance.CurrentPlayer.Id);
                    RankText.text = itemData.item.Rank.ToString();
                    PointText.text = itemData.item.Point.ToString();
                    DisplayNameText.text = string.IsNullOrWhiteSpace(itemData.item.DisplayName) ? "GuestUser" : itemData.item.DisplayName;
                    if (!string.IsNullOrWhiteSpace(itemData.item.Metadata))
                    {
                        var MetadataObj = JsonConvert.DeserializeObject<JObject>(itemData.item.Metadata);
                        if (MetadataObj != null)
                        {
                            Avatar.Load(MetadataObj.Value<string>("Avatar"));
                        }
                    }
                    if (itemData.group.EventId == 1)
                    {
                        var index = LevelManager.Instance.GetLevelIndex(itemData.item.MaxLevelId);
                        var level = LevelManager.Instance.GetLevelByIndex(index + 1);
                        if (level != null)
                            LevelNameText.text = LocalizationManager.GetTranslation(level.Title);
                        else
                            LevelNameText.text = "";
                    }
                    else
                    {
                        LevelNameText.text = "";
                        var ev = EventsManager.Instance.GetEvent(itemData.group.EventId);
                        if (ev != null)
                        {
                            var index = ev.levels.FindIndex(l => l.info.LevelId == itemData.item.MaxLevelId) + 1;
                            if (index > -1 && ev.levels.Count > index)
                            {
                                var level = ev.levels[index];
                                LevelNameText.text = LocalizationManager.GetTranslation(level.info.Title);
                            }
                        }
                    }
                    Reload();
                }
            }
        }

        private async void Reload()
        {
            if (isReloading)
                return;
            isReloading = true;
            await Task.Delay(Leaderboard.cacheDuration);
            isReloading = false;
            if (isDestroyed)
                return;
            if (itemData != null)
                itemData.item = null;
            Load();

        }
        /// <summary>
        /// Hide ScrollItem because it has left the display area.
        /// </summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}