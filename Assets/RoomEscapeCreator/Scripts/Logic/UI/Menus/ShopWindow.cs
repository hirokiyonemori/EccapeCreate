using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class ShopWindow : Window
    {
        public GameObject LoadingContainer = null;
        public GameObject ErrorContainer = null;
        public GameObject NeedsToLoginContainer = null;
        public GameObject ContentsContainer = null;
        public RTLTMPro.RTLTextMeshPro ErrorText = null;
        public Transform ShopItemsContainer = null;
        public ShopItem ShopItemPrefab = null;
        public RTLTMPro.RTLTextMeshPro TipCountText = null;

        public override void Start()
        {
            base.Start();
            ShopManager.Instance.OnStatusChanged += Refresh;
            Refresh();
        }
        public override void OnDestroy()
        {
            base.OnDestroy();
            if (ShopManager.Instance != null)
                ShopManager.Instance.OnStatusChanged -= Refresh;
        }

        public override void OnActivate()
        {
            base.OnActivate();
            if (GameManager.Instance.CurrentPlayer != null)
            {
                var source = GameManager.Instance.CurrentPlayer.GetSource("Tip");
                if (source != null)
                {
                    TipCountText.text = "Tips: " + source.Value;
                }
            }
        }

        private void Refresh()
        {
            LoadingContainer.SetActive(false);
            ErrorContainer.SetActive(false);
            NeedsToLoginContainer.SetActive(false);
            ContentsContainer.SetActive(false);
            switch (ShopManager.Instance.Status)
            {
                case ShopManager.ShopStatus.Loading:
                    LoadingContainer.SetActive(true);
                    break;
                case ShopManager.ShopStatus.NeedsInternet:
                    ErrorContainer.SetActive(true);
                    ErrorText.text = "You should connect to internet and try again";
                    break;
                case ShopManager.ShopStatus.ErrorHappened:
                    ErrorContainer.SetActive(true);
                    ErrorText.text = "Error happened";
                    break;
                case ShopManager.ShopStatus.NeedsToLogin:
                    NeedsToLoginContainer.SetActive(true);
                    break;
                case ShopManager.ShopStatus.Ready:
                    ContentsContainer.SetActive(true);
                    Load();
                    break;
            }
        }
        private void Load()
        {
            foreach (Transform child in ShopItemsContainer)
                Destroy(child.gameObject);
            var items = ShopManager.Instance.GetItems();
            foreach (var item in items)
            {
                var shopItem = Instantiate(ShopItemPrefab, ShopItemsContainer);
                shopItem.SetData(item);
            }
        }
    }
}