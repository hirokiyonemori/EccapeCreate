using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace RoomScape
{
    public class BuyConfirmationWindow : Window
    {
        public SpriteAtlas spriteatlas = null;
        public Image IconImage = null;
        public RTLTMPro.RTLTextMeshPro NameText = null;
        public GameObject OkButton = null;
        public GameObject iconLoading = null;
        private bool isDestroyed = false;

        public override void Start()
        {
            base.Start();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }

        public async void Show(GameApiManager.ShopItem itemData)
        {
            NameText.text = LocalizationManager.GetTranslation(itemData.Title);
            var icon = spriteatlas.GetSprite(itemData.Icon);
            if (icon != null)
            {
                IconImage.sprite = icon;
            }
            else if (itemData.Icon.StartsWith("http"))
            {
                IconImage.gameObject.SetActive(false);
                iconLoading.SetActive(true);
                var iconSprite = await ShopManager.Instance.LoadImage(itemData.Icon);
                iconLoading.SetActive(false);
                IconImage.gameObject.SetActive(true);
                IconImage.sprite = iconSprite;
            }
        }
    }
}