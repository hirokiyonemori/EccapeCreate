using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class EventPrizeWindow : Window
    {
        public RTLTMPro.RTLTextMeshPro TitleText = null;
        public RTLTMPro.RTLTextMeshPro WinnerNameText = null;
        public AvatarDisplayer WinnerAvatar = null;
        public Image BannerImage = null;
        public GameObject CollectButton = null;
        public GameObject loadingObject = null;
        public GameObject contentObject = null;
        private bool isDestroyed = false;
        private EventsManager.EventInfo eventInfo = null;

        public override void Start()
        {
            base.Start();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }

        public async void Show(EventsManager.EventInfo eventInfo)
        {
            loadingObject.SetActive(true);

            this.eventInfo = eventInfo;
            TitleText.text = LocalizationManager.GetTranslation(eventInfo.info.Title);

            Sprite banner = await eventInfo.LoadBanner();
            BannerImage.sprite = banner;

            var winner = GameManager.Instance.CurrentPlayer;

            WinnerNameText.text = string.IsNullOrWhiteSpace(winner.DisplayName) ? "GuestUser" : winner.DisplayName;
            if (!string.IsNullOrWhiteSpace(winner.Metadata))
            {
                var MetadataObj = JsonConvert.DeserializeObject<JObject>(winner.Metadata);
                if (MetadataObj != null)
                {
                    WinnerAvatar.Load(MetadataObj.Value<string>("Avatar"));
                }
            }
            loadingObject.SetActive(false);
            contentObject.SetActive(true);
            CollectButton.gameObject.SetActive(true);
        }

        public async void Collect()
        {
            loadingObject.SetActive(true);
            contentObject.SetActive(false);
            var result = await GameApiManager.Instance.CollectEventPrize(eventInfo.info.Id);
            loadingObject.SetActive(false);
            contentObject.SetActive(true);
            if (result)
                Close();
        }
    }
}