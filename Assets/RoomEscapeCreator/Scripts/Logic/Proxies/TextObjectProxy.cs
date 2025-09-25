using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class TextObjectProxy : RoomObjectProxy
    {
        private TextObject obj = null;

        public string text
        {
            get
            {
                return obj.text.text;
            }
            set
            {
                obj.text.text = value;
            }
        }
        public Color color
        {
            get
            {
                return obj.text.color;
            }
            set
            {
                obj.text.color = value;
            }
        }
        public TextObjectProxy(Script script, TextObject obj) : base(script, obj)
        {
            this.obj = obj;
        }

        public void SetText(string text)
        {
            obj.text.text = text;
        }
    }
}