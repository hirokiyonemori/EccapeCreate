using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class Picture : RoomObject
    {
        public Image image = null;
        protected override void Start()
        {
            base.Start();
            image.transform.localPosition = Vector3.zero;
            string path = objectData.Data.Value<string>("path");
            if (!string.IsNullOrEmpty(path))
                image.sprite = AssetsManager.Instance.GetSprite(building.resource, path);

            var rectTransform = GetComponent<RectTransform>();
            rectTransform.localScale = new Vector3(1, 1, 1);

            if (objectData.Data["anchor"] != null)
            {
                Vector4 anchor = objectData.Data.Value<JObject>("anchor").ToObject<Vector4>();
                rectTransform.anchorMin = new Vector2(anchor.x, anchor.y);
                rectTransform.anchorMax = new Vector2(anchor.z, anchor.w);
            }

            if (objectData.Data["preserveAspect"] != null)
                image.preserveAspect = objectData.Data.Value<bool>("preserveAspect");

            RefreshBG(image);
        }
    }
}