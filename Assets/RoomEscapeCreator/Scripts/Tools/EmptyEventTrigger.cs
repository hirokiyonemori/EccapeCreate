using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RoomScape
{
    public class EmptyEventTrigger : Graphic, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action OnClicked = null;
        public event Action OnRightClicked = null;
        public event Action OnPressed = null;
        public event Action OnReleased = null;
        public event Action OnEnter = null;
        public event Action OnExit = null;
        public event Action<PointerEventData> BeginDrag = null;
        public event Action<PointerEventData> Drag = null;
        public event Action<PointerEventData> EndDrag = null;

        [SerializeField] private UnityEvent _OnClicked = null;
        [SerializeField] private UnityEvent _OnPressed = null;
        [SerializeField] private UnityEvent _OnReleased = null;

        public override void SetMaterialDirty() { return; }
        public override void SetVerticesDirty() { return; }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            return;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
                OnRightClicked?.Invoke();
            else
                OnClicked?.Invoke();
            _OnClicked?.Invoke();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnPressed?.Invoke();
            _OnPressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            OnReleased?.Invoke();
            _OnReleased?.Invoke();
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            OnEnter?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnExit?.Invoke();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            BeginDrag?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            Drag?.Invoke(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            EndDrag?.Invoke(eventData);
        }
    }
}