using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class PickableObject : InventoryObject
    {
        [HideInInspector] public string CombineRoom = "";
        public Image image = null;
        public EmptyEventTrigger clickable = null;
        protected override void Start()
        {
            base.Start();
            image.transform.localPosition = Vector3.zero;
            string path = objectData.Data.Value<string>("path");
            image.sprite = AssetsManager.Instance.GetSprite(building.resource, path);
            image.enabled = image.sprite != null;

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

            if (objectData.Data["combineRoom"] != null)
            {
                CombineRoom = objectData.Data.Value<string>("combineRoom");
            }

            clickable.OnClicked += () =>
            {
#if EditMode
                if (EditMode)
                    return;
#endif
                if (HasAnimation())
                    return;

                if (!isActive)
                    return;

                Pick();

                DoAction();
            };

#if EditMode && UNITY_EDITOR
            clickable.OnRightClicked += () =>
            {
                if (EditMode)
                    BuildingBuilder.Instance.SelectObject(this);
            };
#endif

            RefreshBG(image);
        }
        public override async Task OnPicking(InventorySlot slot)
        {
            await base.OnPicking(slot);/*
        var animation = new Animation_Move(this, transform.position, slot.transform.position, 1, DG.Tweening.Ease.Linear);
        AddAnimation(animation);
        while (!animation.done)
            await Task.Delay(10);*/
        }

        protected override void OnVisibleChanged(bool value)
        {
            base.OnVisibleChanged(value);
        }
    }
}