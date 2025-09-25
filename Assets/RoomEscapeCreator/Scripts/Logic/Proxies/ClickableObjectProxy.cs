using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class ClickableObjectProxy : ActionObjectProxy
    {
        private ClickableObject clickableObject = null;
        public Color color
        {
            get
            {
                return clickableObject.image.color;
            }
            set
            {
                clickableObject.image.color = value;
            }
        }
        public virtual float anchorMinX
        {
            get
            {
                return clickableObject.clickable.GetComponent<RectTransform>().anchorMin.x;
            }
            set
            {
                var rectT = clickableObject.clickable.GetComponent<RectTransform>();
                rectT.anchorMin = new Vector2(value, rectT.anchorMin.y);
            }
        }
        public virtual float anchorMaxX
        {
            get
            {
                return clickableObject.clickable.GetComponent<RectTransform>().anchorMax.x;
            }
            set
            {
                var rectT = clickableObject.clickable.GetComponent<RectTransform>();
                rectT.anchorMax = new Vector2(value, rectT.anchorMax.y);
            }
        }
        public virtual float anchorMinY
        {
            get
            {
                return clickableObject.clickable.GetComponent<RectTransform>().anchorMin.y;
            }
            set
            {
                var rectT = clickableObject.clickable.GetComponent<RectTransform>();
                rectT.anchorMin = new Vector2(rectT.anchorMin.x, value);
            }
        }
        public virtual float anchorMaxY
        {
            get
            {
                return clickableObject.clickable.GetComponent<RectTransform>().anchorMax.y;
            }
            set
            {
                var rectT = clickableObject.clickable.GetComponent<RectTransform>();
                rectT.anchorMax = new Vector2(rectT.anchorMax.x, value);
            }
        }


        public ClickableObjectProxy(Script script, ClickableObject obj) : base(script, obj)
        {
            this.clickableObject = obj;
        }

        public void SetPicture(string path)
        {
            clickableObject.image.sprite = AssetsManager.Instance.GetSprite(clickableObject.building.resource, path);
        }

        public void OnClick(string function, params DynValue[] args)
        {
            clickableObject.OnClicked += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public void OnRightClicked(string function, params DynValue[] args)
        {
            clickableObject.OnRightClicked += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public void OnPressed(string function, params DynValue[] args)
        {
            clickableObject.OnPressed += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public void OnReleased(string function, params DynValue[] args)
        {
            clickableObject.OnReleased += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public void OnEnter(string function, params DynValue[] args)
        {
            clickableObject.OnEnter += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public void OnExit(string function, params DynValue[] args)
        {
            clickableObject.OnExit += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
        public void OnBeginDrag(string function, params DynValue[] args)
        {
            clickableObject.OnBeginDrag += (pos) =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, pos, args);
            };
        }
        public void OnDrag(string function, params DynValue[] args)
        {
            clickableObject.OnDrag += (pos) =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, pos, args);
            };
        }
        public void OnEndDrag(string function, params DynValue[] args)
        {
            clickableObject.OnEndDrag += (pos) =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = clickableObject.building.script.Globals.Get(function);
                script.Call(func, pos, args);
            };
        }
    }
}