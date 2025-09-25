#if EditMode
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RoomScape
{
    public class ObjectResizeHandler : Graphic, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private Rect objectRect;
        public RectTransform objectTransform = null;
        public enum HandlerPosition
        {
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight,
        }
        public HandlerPosition handlerPosition = HandlerPosition.TopLeft;

        private Room room = null;

        public bool Locked = false;

        protected override void Start()
        {
            base.Start();
            room = GetComponentInParent<Room>();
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

        public void OnBeginDrag(PointerEventData eventData)
        {
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Locked)
                return;
            Vector2 offset = PointerDataToRelativePos(eventData.position) - PointerDataToRelativePos(eventData.pressPosition);
            Rect rect = objectRect;
            switch (handlerPosition)
            {
                case HandlerPosition.TopLeft:
                    rect.position += offset / 2;
                    rect.size = new Vector2(rect.size.x - offset.x, rect.size.y + offset.y);
                    break;
                case HandlerPosition.TopRight:
                    rect.position = new Vector2(rect.position.x + offset.x / 2, rect.position.y + offset.y / 2);
                    rect.size = new Vector2(rect.size.x + offset.x, rect.size.y + offset.y);
                    break;
                case HandlerPosition.BottomLeft:
                    rect.position = new Vector2(rect.position.x + offset.x / 2, rect.position.y + offset.y / 2);
                    rect.size = new Vector2(rect.size.x - offset.x, rect.size.y - offset.y);
                    break;
                case HandlerPosition.BottomRight:
                    rect.position = new Vector2(rect.position.x + offset.x / 2, rect.position.y + offset.y / 2);
                    rect.size = new Vector2(rect.size.x + offset.x, rect.size.y - offset.y);
                    break;
            }
            objectTransform.localPosition = rect.position;
            objectTransform.sizeDelta = rect.size;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            objectRect = new Rect(objectTransform.localPosition, objectTransform.sizeDelta);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
        }
        public void OnPointerExit(PointerEventData eventData)
        {
        }

        void Update()
        {
        }

        public void OnPointerUp(PointerEventData eventData)
        {
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            objectRect = new Rect(objectTransform.anchoredPosition, objectTransform.sizeDelta);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
        }
        public override void SetMaterialDirty() { return; }
        public override void SetVerticesDirty() { return; }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            return;
        }

    }
}
#endif