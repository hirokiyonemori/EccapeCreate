using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace RoomScape
{
    public class ShopItem : MonoBehaviour
    {
        public SpriteAtlas spriteatlas = null;
        public Image iconImage = null;
        public GameObject iconLoading = null;
        public RTLTMPro.RTLTextMeshPro ItemNameText = null;
        public RTLTMPro.RTLTextMeshPro ButtonText = null;
        public GameObject button = null;
        public GameObject buttonLoading = null;
        private long itemId = 0;

        void Start()
        {

        }

        public async void SetData(GameApiManager.ShopItem itemData)
        {
            itemId = itemData.Id;
            ItemNameText.text = LocalizationManager.GetTranslation(itemData.Title);
            ButtonText.text = itemData.Price.ToString("#.####") + "$";
            var icon = spriteatlas.GetSprite(itemData.Icon);
            if (icon != null)
            {
                iconImage.sprite = icon;
            }
            else if (itemData.Icon.StartsWith("http"))
            {
                iconImage.gameObject.SetActive(false);
                iconLoading.SetActive(true);
                var iconSprite = await ShopManager.Instance.LoadImage(itemData.Icon);
                iconLoading.SetActive(false);
                iconImage.gameObject.SetActive(true);
                iconImage.sprite = iconSprite;
            }
        }

        public void Buy()
        {
            ShopManager.Instance.Buy(itemId);
        }
    }
}