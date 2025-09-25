using MoonSharp.Interpreter;
using System;
using System.Collections;
using System.Collections.Generic;
using TweenLib;
using UnityEngine;

namespace RoomScape
{
    public class RoomObjectProxy
    {
        protected Script script = null;
        protected RoomObject obj = null;

        public float x
        {
            get
            {
                return obj.transform.localPosition.x;
            }
            set
            {
                var pos = obj.transform.localPosition;
                obj.transform.localPosition = new Vector3(value, pos.y, pos.z);
            }
        }
        public float y
        {
            get
            {
                return obj.transform.localPosition.y;
            }
            set
            {
                var pos = obj.transform.localPosition;
                obj.transform.localPosition = new Vector3(pos.x, value, pos.z);
            }
        }
        public float alpha
        {
            get
            {
                return obj.contentCanvasGroup.alpha;
            }
            set
            {
                obj.contentCanvasGroup.alpha = value;
            }
        }
        public bool visible
        {
            get
            {
                return obj.IsVisible();
            }
            set
            {
                if (obj.IsVisible() != value)
                {
                    obj.SetVisible(value);
                }
            }
        }
        public float rotationX
        {
            get
            {
                return obj.transform.localEulerAngles.x;
            }
            set
            {
                var pos = obj.transform.localEulerAngles;
                obj.transform.localEulerAngles = new Vector3(value, pos.y, pos.z);
            }
        }
        public float rotationY
        {
            get
            {
                return obj.transform.localEulerAngles.y;
            }
            set
            {
                var pos = obj.transform.localEulerAngles;
                obj.transform.localEulerAngles = new Vector3(pos.x, value, pos.z);
            }
        }
        public virtual float rotationZ
        {
            get
            {
                return obj.transform.localEulerAngles.z;
            }
            set
            {
                var pos = obj.transform.localEulerAngles;
                obj.transform.localEulerAngles = new Vector3(pos.x, pos.y, value);
            }
        }
        public float scale
        {
            get
            {
                return obj.transform.localScale.x;
            }
            set
            {
                obj.transform.localScale = new Vector3(value, value, value);
            }
        }
        public int siblingIndex
        {
            get
            {
                return obj.transform.GetSiblingIndex();
            }
            set
            {
                obj.transform.SetSiblingIndex(value);
            }
        }
        public virtual float pivotX
        {
            get
            {
                return obj.GetComponent<RectTransform>().pivot.x;
            }
            set
            {
                var rectT = obj.GetComponent<RectTransform>();
                rectT.pivot = new Vector2(value, rectT.pivot.y);
            }
        }
        public virtual float pivotY
        {
            get
            {
                return obj.GetComponent<RectTransform>().pivot.y;
            }
            set
            {
                var rectT = obj.GetComponent<RectTransform>();
                rectT.pivot = new Vector2(rectT.pivot.x, value);
            }
        }
        public RoomObjectProxy(Script script, RoomObject obj)
        {
            this.script = script;
            this.obj = obj;
        }
        public void Remove()
        {
            GameObject.Destroy(obj.gameObject);
        }
        public void OnVisibleChanged(string function, params DynValue[] args)
        {
            obj.onVisibleChanged += () =>
            {
                DynValue func = script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public string GetStringData(string property)
        {
            return obj.GetData().Data.Value<string>(property);
        }
        public int GetIntData(string property)
        {
            return obj.GetData().Data.Value<int>(property);
        }
        public float GetFloatData(string property)
        {
            return obj.GetData().Data.Value<float>(property);
        }
        public bool GetBoolData(string property)
        {
            return obj.GetData().Data.Value<bool>(property);
        }
        public Vector2 GetVector2Data(string property)
        {
            return obj.GetData().Data.Value<Vector2>(property);
        }
        public Vector3 GetVector3Data(string property)
        {
            return obj.GetData().Data.Value<Vector3>(property);
        }

        public void SetData(string property, object value)
        {
            obj.SetDataProperty(property, value);
        }

        public Vector3 GetPosition()
        {
            return obj.transform.localPosition;
        }
        public void SetPosition(float x, float y, float z)
        {
            obj.transform.localPosition = new Vector3(x, y, z);
        }
        public Vector3 GetRotation()
        {
            return obj.transform.localEulerAngles;
        }
        public void SetRotation(float x, float y, float z)
        {
            obj.transform.localEulerAngles = new Vector3(x, y, z);
        }
        public DynValue FadeTo(float value, float duration, float delay, int easing)
        {
            Animation_Fade animation = new Animation_Fade(obj, obj.contentCanvasGroup.alpha, value, duration, delay, (TweenEasing)easing);
            animation.Play();

            DynValue pObj = UserData.Create(new AnimationProxy(script, animation));
            return pObj;
        }
        public DynValue MoveTo(float x, float y, float duration, float delay, int easing)
        {
            Animation_Move animation = new Animation_Move(obj, obj.transform.localPosition, new Vector3(x, y, 0), duration, delay, (TweenEasing)easing);
            animation.Play();

            DynValue pObj = UserData.Create(new AnimationProxy(script, animation));
            return pObj;
        }
        public DynValue MoveToRelative(float x, float y, float duration, float delay, int easing)
        {
            var pos = obj.transform.localPosition;
            Animation_Move animation = new Animation_Move(obj, pos, new Vector3(pos.x + x, pos.y + y, 0), duration, delay, (TweenEasing)easing);
            animation.Play();

            DynValue pObj = UserData.Create(new AnimationProxy(script, animation));
            return pObj;
        }
        public DynValue ScaleTo(float s, float duration, float delay, int easing)
        {
            Animation_Scale animation = new Animation_Scale(obj, obj.transform.localScale.x, s, duration, delay, (TweenEasing)easing);
            animation.Play();

            DynValue pObj = UserData.Create(new AnimationProxy(script, animation));
            return pObj;
        }
        public DynValue RotationTo(float x, float y, float z, float duration, float delay, int easing)
        {
            Animation_Rotation animation = new Animation_Rotation(obj, obj.transform.localEulerAngles, new Vector3(x, y, z), duration, delay, (TweenEasing)easing);
            animation.Play();

            DynValue pObj = UserData.Create(new AnimationProxy(script, animation));
            return pObj;
        }

        public void SwapPosition(RoomObjectProxy target, float animationDuration = 0)
        {
            var pos1 = obj.transform.localPosition;
            var pos2 = target.GetPosition();
            obj.GetData().Position = pos2;
            target.obj.GetData().Position = pos1;
            if (animationDuration <= 0)
            {
                obj.transform.localPosition = pos2;
                target.SetPosition(pos1.x, pos1.y, pos1.z);
            }
            else
            {
                MoveTo(pos2.x, pos2.y, animationDuration, 0, 1);
                target.MoveTo(pos1.x, pos1.y, animationDuration, 0, 1);
            }
        }

        public void BringToTop()
        {
            obj.transform.SetAsLastSibling();
        }
        public void SendToBack()
        {
            obj.transform.SetAsFirstSibling();
        }
    }
}