using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance = null;
        private List<GameApiManager.ShopItem> shopItems = null;
        private bool isInited = false;

        public enum ShopStatus
        {
            NotInited = 0,
            NeedsInternet = 1,
            NeedsToLogin = 2,
            Loading = 3,
            Ready = 4,
            ErrorHappened = 5,
        }
        private ShopStatus status = ShopStatus.NotInited;
        public ShopStatus Status { get { return status; } }
        public event Action OnStatusChanged = null;

        private int tryToLoadCount = 0;

        private Dictionary<string, Sprite> images = new Dictionary<string, Sprite>();
        private Dictionary<string, string> loadingImages = new Dictionary<string, string>();

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            GameManager.Instance.OnLogin += () =>
            {
                if (GameManager.Instance.CurrentPlayer != null)
                {
                    TryToLoad();
                }
            };
            if (GameManager.Instance.CurrentPlayer != null)
            {
                TryToLoad();
            }
            else
            {
                status = ShopStatus.NeedsToLogin;
            }

            IAPManager.Instance.OnProductBuySuccess += OnProductBuySuccess;
            IAPManager.Instance.OnProductBuyFail += OnProductBuyFail;
        }

        private async void TryToLoad()
        {
            if (status == ShopStatus.Loading || status == ShopStatus.Ready)
                return;
            status = ShopStatus.Loading;
            tryToLoadCount++;
            if (tryToLoadCount >= 20)
            {
                status = ShopStatus.ErrorHappened;
                return;
            }
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                var items = await GameApiManager.Instance.GetShopItems();
                if (items != null)
                {
                    shopItems = items;
                    status = ShopStatus.Ready;
                }
                else
                {
                    status = ShopStatus.ErrorHappened;
                    isInited = false;
                    await Task.Delay(30000);
                }
            }
            else
            {
                status = ShopStatus.NeedsInternet;
                isInited = false;
                await Task.Delay(5000);
            }
            if (status != ShopStatus.Ready && status != ShopStatus.NeedsToLogin)
                Invoke("TryToLoad", 0.1f);
        }

        public List<GameApiManager.ShopItem> GetItems()
        {
            return shopItems;
        }

        public async Task<Sprite> LoadImage(string url, Action<Sprite> OnLoaded = null)
        {
            while (loadingImages.ContainsKey(url))
                await Task.Delay(30);
            if (images.TryGetValue(url, out var sprite))
            {
                OnLoaded?.Invoke(sprite);
                return sprite;
            }
            loadingImages.Add(url, url);
            var texture = await EventsManager.GetRemoteTexture(url);
            loadingImages.Remove(url);
            if (texture != null)
            {
                Sprite sp = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(texture.width / 2, texture.height / 2));
                if (sp != null)
                {
                    images.Add(url, sp);
                    OnLoaded?.Invoke(sp);
                    return sp;
                }
            }
            OnLoaded?.Invoke(null);
            return null;
        }

        public void Buy(long itemId)
        {
            if (GameManager.Instance.CurrentPlayer != null)
            {
                var index = shopItems.FindIndex(s => s.Id == itemId);
                if (index >= 0)
                {
                    var item = shopItems[index];
                    IAPManager.Instance.BuyProductID(item.Sku);
                }
            }
        }

        private async void OnProductBuySuccess(string id, string receipt)
        {
            if (GameManager.Instance.CurrentPlayer != null)
            {
                var index = shopItems.FindIndex(s => s.Sku == id);
                if (index >= 0)
                {
                    var item = shopItems[index];
                    var sources = await GameApiManager.Instance.ClaimBuy(item.Id, receipt);
                    if (sources != null)
                    {
                        IAPManager.Instance.ConsumeProduct(item.Sku);
                        BuyConfirmationWindow window = WindowManager.Instance.ShowWindow("BuyConfirmation") as BuyConfirmationWindow;
                        window.Show(item);
                        GameManager.Instance.CurrentPlayer.ChangeSources(sources.Select(s => new GameManager.PlayerInfo.PlayerSourceInfo(s.Name, s.Value)).ToList());
                    }
                }
            }
        }

        private void OnProductBuyFail(string id)
        {
        }
    }
}