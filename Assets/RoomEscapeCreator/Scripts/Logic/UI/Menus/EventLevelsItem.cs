using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class EventLevelsItem : LevelsItem
    {
        public RectTransform thisTransform = null;
        public RectTransform containerTransform = null;
        public EventsManager.EventInfo eventInfo = null;
        public EventsManager.EventLevelInfo levelInfo = null;
        public GameObject imageLoading = null;
        private RectTransform parent = null;
        private RectTransform parentOfParent = null;
        private bool isDestroyed = false;

        public override void Start()
        {
            Clickable.onClick.AddListener(() =>
            {
                if (IsLocked)
                    return;
                Leaderboard.ClearCache(eventInfo.info.Id);
                LevelManager.Instance.LoadLevel(eventInfo.info.Id, levelInfo.info.LevelId, levelInfo.info.AssetBundle, false, levelInfo.info.Portrait);
            });
            parent = transform.parent.GetComponent<RectTransform>();
            parentOfParent = transform.parent.parent.GetComponent<RectTransform>();
        }
        private void OnDestroy()
        {
            isDestroyed = true;
        }
        public async void LoadLevelImage()
        {
            if (imageLoading.activeSelf)
                return;
            imageLoading.SetActive(true);
            var sprite = await levelInfo.LoadBanner();
            if (isDestroyed)
                return;
            levelImage.sprite = sprite;
            imageLoading.SetActive(false);
        }

        private void Update()
        {
            var pos = parentOfParent.InverseTransformPoint(thisTransform.position);
            var scale = 1.0f - Mathf.Clamp01(Mathf.Abs(Mathf.Abs(pos.y + thisTransform.sizeDelta.y / 2) / thisTransform.sizeDelta.y));
            scale = scale * 0.2f + 0.8f;
            containerTransform.localScale = new Vector3(scale, scale, scale);
        }
    }
}