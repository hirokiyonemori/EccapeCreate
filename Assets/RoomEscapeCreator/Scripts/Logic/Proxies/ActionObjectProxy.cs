using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class ActionObjectProxy : RoomObjectProxy
    {
        private ActionObject actionObject = null;
        public bool Active
        {
            get
            {
                return actionObject.isActive;
            }
            set
            {
                actionObject.isActive = value;
            }
        }
        public ActionObjectProxy(Script script, ActionObject obj) : base(script, obj)
        {
            this.actionObject = obj;
        }

        public void DoAction()
        {
            actionObject.DoAction();
        }
        public void OnAction(string function, params DynValue[] args)
        {
            actionObject.OnAction += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = actionObject.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }
    }
}