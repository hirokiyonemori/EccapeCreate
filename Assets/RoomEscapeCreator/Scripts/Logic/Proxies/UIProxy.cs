using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class UIProxy
    {
        private Script script = null;
        public UIProxy(Script script)
        {
            this.script = script;
        }

        public void ShowMessage(string msg)
        {
            UIManager.Instance.ShowMessage(msg);
        }
    }
}