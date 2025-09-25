using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class SelectableObjectProxy : ClickableObjectProxy
    {
        private SelectableObject selectableObject = null;
        public SelectableObjectProxy(Script script, SelectableObject obj) : base(script, obj)
        {
            this.selectableObject = obj;
        }
        public void Toggle()
        {
            selectableObject.Selected = !selectableObject.Selected;
        }
        public void SetSelected(bool value)
        {
            selectableObject.Selected = value;
        }
        public bool IsSelected()
        {
            return selectableObject.Selected;
        }
    }
}