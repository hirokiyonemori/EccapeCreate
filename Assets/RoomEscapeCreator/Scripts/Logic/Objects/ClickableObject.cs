using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class ClickableObject : ActionObject
    {
        public Image image = null;
        public EmptyEventTrigger clickable = null;
        public event Action OnClicked = null;
        public event Action OnRightClicked = null;
        public event Action OnPressed = null;
        public event Action OnReleased = null;
        public event Action OnEnter = null;
        public event Action OnExit = null;
        public event Action<Vector2> OnBeginDrag = null;
        public event Action<Vector2> OnDrag = null;
        public event Action<Vector2> OnEndDrag = null;
        public bool draggable = false;
        private Vector2 pressPos = Vector3.zero;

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

            if (objectData.Data["draggable"] != null)
                draggable = objectData.Data.Value<bool>("draggable");

            if (clickable != null)
            {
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

                    AudioManager.Instance.PlaySound("Click");
                    OnClicked?.Invoke();
                    DoAction();
                };


                clickable.OnRightClicked += () =>
                {
#if EditMode && UNITY_EDITOR
                    if (EditMode)
                        BuildingBuilder.Instance.SelectObject(this);
#endif
                    OnReleased?.Invoke();
                };

                clickable.OnPressed += () => OnPressed?.Invoke();
                clickable.OnReleased += () => OnPressed?.Invoke();
                clickable.OnEnter += () => OnEnter?.Invoke();
                clickable.OnExit += () => OnExit?.Invoke();
                clickable.BeginDrag += (pointer) =>
                {
                    pressPos = transform.localPosition;
                    OnBeginDrag?.Invoke(pointer.position);
                };
                clickable.Drag += (pointer) =>
                {
                    if (draggable)
                    {
                        Vector2 offset = PointerDataToRelativePos(pointer.position) - PointerDataToRelativePos(pointer.pressPosition);
                        transform.localPosition = pressPos + offset;
                    }
                    OnDrag?.Invoke(pointer.position);
                };
                clickable.EndDrag += (pointer) => OnEndDrag?.Invoke(pointer.position);
            }
            RefreshBG(image);
        }
        protected override void OnVisibleChanged(bool value)
        {
            base.OnVisibleChanged(value);
        }
        private Vector2 PointerDataToRelativePos(Vector2 pos)
        {
            Vector2 result;
            Vector2 clickPosition = pos;
            RectTransform thisRect = room.container.GetComponent<RectTransform>();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(thisRect, clickPosition, Camera.main, out result);
            result += thisRect.sizeDelta / 2;

            return result;
        }

    }
}