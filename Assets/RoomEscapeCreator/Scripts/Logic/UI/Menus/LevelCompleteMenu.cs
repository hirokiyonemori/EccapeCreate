using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class LevelCompleteMenu : Window
    {
        private bool isDestroyed = false;
        public RTLTMPro.RTLTextMeshPro titleText = null;
        public List<GameObject> stars = null;
        public RTLTMPro.RTLTextMeshPro timeText = null;
        private long eventId = -1;
        private long levelId = -1;
        private bool portrait = false;

        public override void Start()
        {
            base.Start();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }

        public void ShowInfo(bool isWinner, int starCount, long time, long eventId, long levelId, bool portrait)
        {
            this.eventId = eventId;
            this.levelId = levelId;
            this.portrait = portrait;
            timeText.text = LevelTimer.FormatRemainingTime(time);
            for (int i = 0; i < stars.Count; i++)
                stars[i].gameObject.SetActive(i < starCount);
            titleText.text = LocalizationManager.GetTranslation(isWinner ? "Complete" : "Fail");

            AudioManager.Instance.StopMusic("InGameMusic");
            AudioManager.Instance.PlayMusic("MenuMusic");
        }

        public void Restart()
        {
            LevelManager.Instance.LoadLevel(eventId, levelId, isLevelPortrait: portrait);
        }
        public async override Task Closing()
        {
            await base.Closing();
            var eventInfo = EventsManager.Instance.GetEvent(eventId);
            if (eventInfo != null)
            {
                var window = WindowManager.Instance.ShowWindow("EventMenu") as EventWindow;
                window.eventInfo = eventInfo;
            }
            else
            {
                WindowManager.Instance.ShowWindow("Levels");
            }
        }
    }
}