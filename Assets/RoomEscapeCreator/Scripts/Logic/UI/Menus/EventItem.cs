using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class EventItem : MonoBehaviour
    {
        public Image levelImage = null;
        public RTLTMPro.RTLTextMeshPro levelText = null;
        public RTLTMPro.RTLTextMeshPro timeText = null;
        public GameObject LoadingContainer = null;
        public RTLTMPro.RTLTextMeshPro loadProgressText = null;
        public GameObject contentContainer = null;
        public GameObject networkProblemContainer = null;
        internal EventsWindow window = null;

        private bool _IsLoading = false;
        private bool IsLoading
        {
            get
            {
                return _IsLoading;
            }
            set
            {
                if (_IsLoading != value)
                {
                    _IsLoading = value;
                    LoadingContainer.SetActive(value);
                }
            }
        }
        private bool isLoaded = false;
        private EventsManager.EventInfo eventInfo = null;
        private int errorCount = 0;
        private bool isDestroyed = false;

        void Start()
        {
        }
        private void OnDestroy()
        {
            isDestroyed = true;
        }

        public async void SetData(EventsManager.EventInfo eventInfo)
        {
            this.eventInfo = eventInfo;
            Load();
        }

        private async void Load()
        {
            if (isLoaded)
                return;
            if (IsLoading)
                return;

            IsLoading = true;
            networkProblemContainer.gameObject.SetActive(false);
            contentContainer.gameObject.SetActive(false);

            loadProgressText.text = "0%";

            Sprite banner = await eventInfo.LoadBanner();
            if (isDestroyed)
                return;
            if (banner != null)
            {
                contentContainer.gameObject.SetActive(true);
                levelImage.sprite = banner;
                levelText.text = LocalizationManager.GetTranslation(eventInfo.info.Title);
                StopAllCoroutines();
                if (eventInfo.info.Status == (int)GameApiManager.EventInfo.EventStatus.Finished)
                {
                    timeText.text = LocalizationManager.GetTranslation("Ended");
                }
                else
                {
                    StartCoroutine(ShowTimer());
                }
                isLoaded = true;
            }
            else
            {
                networkProblemContainer.gameObject.SetActive(true);
            }
            IsLoading = false;
            if (networkProblemContainer.activeSelf)
            {
                errorCount++;
                if (errorCount <= 3)
                {
                    await Task.Delay(5000);
                    if (isDestroyed)
                        return;
                    Load();
                }
            }
        }

        public void ForceLoad()
        {
            errorCount = 0;
            Load();
        }

        public void Play()
        {
            if (!isLoaded)
                return;
            var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
            window.eventInfo = eventInfo;
        }

        IEnumerator ShowTimer()
        {
            var startTime = eventInfo.info.StartDate.UnixTimeStampToDateTime();
            var endTime = eventInfo.info.EndDate.UnixTimeStampToDateTime();

            var serverTime = NetworkManager.Instance.ServerTime;

            if (startTime > serverTime)
            {
                while (startTime > serverTime)
                {
                    int refreshRate;
                    timeText.text = LocalizationManager.GetTranslation("Starts In") + BeautifulDiff((startTime - serverTime) / 1000, out refreshRate);
                    yield return new WaitForSeconds(refreshRate);
                    serverTime = NetworkManager.Instance.ServerTime;
                }
            }
            else if (serverTime > startTime && serverTime < endTime)
            {
                while (endTime > serverTime)
                {
                    int refreshRate;
                    timeText.text = LocalizationManager.GetTranslation("Ends In") + BeautifulDiff((endTime - serverTime) / 1000, out refreshRate);
                    yield return new WaitForSeconds(refreshRate);
                    serverTime = NetworkManager.Instance.ServerTime;
                }
            }
            else
            {
                timeText.text = LocalizationManager.GetTranslation("Ended");
            }
        }

        public static string BeautifulDiff(long diff, out int RefreshRate)
        {
            string result = "";
            var sec = diff % 60;
            diff = diff / 60;
            if (diff < 1)
            {
                result = string.Format(" {0}{1}", sec, "s");
                RefreshRate = 1;
                return result;
            }
            var min = diff % 60;
            diff = diff / 60;
            if (diff < 1)
            {
                result = string.Format(" {0}{1}", min, "m");
                if (sec != 0)
                    result += string.Format(" {0}{1}", sec, "s");
                RefreshRate = 1;
                return result;
            }
            var hour = diff % 24;
            diff = diff / 24;
            if (diff < 1)
            {
                result = string.Format(" {0}{1}", hour, "h");
                if (min != 0)
                    result += string.Format(" {0}{1}", min, "m");
                if (sec != 0)
                    result += string.Format(" {0}{1}", sec, "s");
                RefreshRate = 1;
                return result;
            }
            var day = diff % 30;
            diff = diff / 30;
            if (diff < 1)
            {
                result = string.Format(" {0}{1}", day, "d");
                if (hour != 0)
                    result += string.Format(" {0}{1}", hour, "h");
                if (min != 0)
                    result += string.Format(" {0}{1}", min, "m");
                RefreshRate = 30;
                return result;
            }
            var month = diff % 12;
            diff = diff / 12;
            if (diff < 1)
            {
                result = string.Format(" {0}{1}", month, "m");
                if (day != 0)
                    result += string.Format(" {0}{1}", day, "d");
                if (hour != 0)
                    result += string.Format(" {0}{1}", hour, "h");
                RefreshRate = 1800;
                return result;
            }
            var year = diff;
            result = string.Format(" {0}{1}", year, "y");
            if (month != 0)
                result += string.Format(" {0}{1}", month, "m");
            if (day != 0)
                result += string.Format(" {0}{1}", day, "d");
            RefreshRate = 43200;
            return result;
        }
    }
}