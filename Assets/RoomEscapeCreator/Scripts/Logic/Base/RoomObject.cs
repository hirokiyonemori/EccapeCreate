using TweenLib;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class RoomObject : MonoBehaviour
    {
#if EditMode
        public bool EditMode => building.EditMode;
#endif
        public string Id;
        public string Type;
        protected RoomObjectData objectData = null;
        protected bool isVisible = true;
        public int TipOrder = 0;
        private Room _room;
        private List<Animation> animations = new List<Animation>();
        public CanvasGroup canvasGroup = null;
        public CanvasGroup contentCanvasGroup = null;
        public class RoomObjectData
        {
            public string Type;
            public string Id;
            public Vector2 Position;
            public Vector3 Rotation = new Vector2(0, 0);
            public Vector2 Size = new Vector2(0, 0);
            public bool Visible = true;
            public JObject Data;
            public string Parent;
            public int TipOrder = 0;
            public float Opacity = 1;
        }

        public Building building { get { return _room.building; } }
        public Inventory inventory { get { return building.inventory; } }
        public Room room { get { return _room; } }

        public event Action Destroyed = null;
        public event Action onVisibleChanged = null;

#if EditMode
        [HideInInspector] public ObjectEditor editor = null;
#endif

        protected virtual void Awake()
        {
            _room = GetComponentInParent<Room>();
            _room.AddObject(this);
        }
        protected virtual void Start()
        {
        }
        protected virtual void OnDestroy()
        {
            try
            {
                if (_room != null)
                    _room.RemoveObject(this);
            }
            catch
            {
            }
            Destroyed?.Invoke();
        }
        public virtual void Init(RoomObjectData data)
        {
            objectData = data;
            Id = data.Id;
            name = Id;
            if (!data.Visible)
                SetVisible(false);
            TipOrder = data.TipOrder;
            canvasGroup.alpha = data.Visible ? 1 : 0;
            contentCanvasGroup.alpha = data.Opacity;
        }
        public virtual void OnLoaded()
        {
            if (!string.IsNullOrWhiteSpace(objectData.Parent))
            {
                var parent = room.GetObject(objectData.Parent);
                if (parent != null)
                    transform.parent = parent.contentCanvasGroup.transform;
                else
                    transform.parent = room.container;
            }
            transform.localScale = new Vector3(1, 1, 1);
            transform.localPosition = objectData.Position;
            transform.localEulerAngles = objectData.Rotation;
            if (objectData.Size.x > 0 || objectData.Size.y > 0)
            {
                var rectTransform = GetComponent<RectTransform>();
                rectTransform.sizeDelta = objectData.Size;
            }
        }
        public virtual bool UseOn(RoomObject roomObject)
        {
            return false;
        }

        public void Destroy()
        {
            Destroy(gameObject);
        }

        public bool IsVisible()
        {
            return isVisible;
        }
        public void SetVisible(bool value)
        {
            isVisible = value;
            OnVisibleChanged(value);
        }

        protected virtual void OnVisibleChanged(bool value)
        {
#if EditMode
            if (!EditMode)
#endif
                FadeTo(value ? 1 : 0);
#if EditMode
            else
                canvasGroup.alpha = value ? 1 : 0;
#endif
            canvasGroup.interactable = value;
            canvasGroup.blocksRaycasts = value;
            onVisibleChanged?.Invoke();
        }

        public void AddAnimation(Animation animation)
        {
            if (!animations.Contains(animation))
                animations.Add(animation);
        }

        public void RemoveAnimation(Animation animation)
        {
            animations.Remove(animation);
        }

        public bool HasAnimation()
        {
            return animations.Count > 0;
        }

        public RoomObject GetObjectOver()
        {
            var thisTransform = GetComponent<RectTransform>();
            var objList = room.GetObjects().Where(o => o is Picture || o is ClickableObject).ToList();
            for (int i = 0; i < objList.Count; i++)
            {
                var obj = objList[i];
                if (obj != this)
                {
                    var rectTransform = obj.GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        if (rectTransform.RectOverlaps(thisTransform))
                        {
                            return obj;
                        }
                    }
                }
            }
            return null;
        }

        internal void FadeTo(float alpha, float from = -1, float duration = 0.3f)
        {
            if (canvasGroup != null)
            {
                if (from != -1)
                    canvasGroup.alpha = from;
                canvasGroup.DOFade(alpha, duration);
            }
        }

        private void Update()
        {
            for (int i = 0; i < animations.Count; i++)
            {
                var animation = animations[i];
                animation.Process();
            }
#if EditMode
            if (building.EditMode)
            {
                OnVisibleChanged(isVisible);
            }
#endif
        }
#if EditMode && UNITY_EDITOR
        private void LateUpdate()
        {
            if (building.EditMode)
            {
                bool visible = isVisible;
                if (visible)
                {
                    RoomObject parent = this;
                    while (parent != null && !string.IsNullOrWhiteSpace(parent.objectData.Parent))
                    {
                        parent = room.GetObject(parent.objectData.Parent);
                        if (parent != null)
                            visible &= parent.isVisible;
                    }
                }
                if (!visible && BuildingBuilder.Instance.SelectedObject == this)
                {
                    canvasGroup.alpha = 1;
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;

                    RoomObject parent = this;
                    while (parent != null && !string.IsNullOrWhiteSpace(parent.objectData.Parent))
                    {
                        parent = room.GetObject(parent.objectData.Parent);
                        if (parent != null)
                        {
                            parent.canvasGroup.alpha = 1;
                            parent.canvasGroup.interactable = true;
                            parent.canvasGroup.blocksRaycasts = true;
                        }
                    }
                }
            }
        }
#endif

        public RoomObjectData GetData()
        {
            return objectData;
        }
        public void SetDataProperty(string property, object value)
        {
            if (value == null)
                objectData.Data[property] = null;
            else
                objectData.Data[property] = JToken.FromObject(value);
        }
        public T GetDataProperty<T>(string property)
        {
            if (objectData.Data[property] == null)
                return default(T);
            try
            {
                return objectData.Data.Value<T>(property);
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }

        public void RefreshBG(Image image)
        {
            if (objectData.Data["absoluteBG"] != null)
            {
                if (objectData.Data.Value<bool>("absoluteBG"))
                {
                    image.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    image.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    if (image.sprite != null)
                    {
                        var roomSize = room.GetComponent<RectTransform>().sizeDelta;
                        var roomBGScale = room.image.sprite.rect.size;
                        var scale = roomSize.y / roomBGScale.y;

                        image.rectTransform.sizeDelta = image.sprite.rect.size * scale;
                    }
                    return;
                }
            }
#if EditMode
            image.rectTransform.anchorMin = new Vector2(0, 0);
            image.rectTransform.anchorMax = new Vector2(1, 1);
            image.rectTransform.localPosition = new Vector2(0, 0);
#endif
        }
    }
}