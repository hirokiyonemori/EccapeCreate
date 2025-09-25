using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class PickableObjectProxy : RoomObjectProxy
    {
        private PickableObject pickable = null;

        public PickableObjectProxy(Script script, PickableObject obj) : base(script, obj)
        {
            this.pickable = obj;
        }

        public void OnPicked(string function, params DynValue[] args)
        {
            pickable.Picked += async () =>
            {
                DynValue func = script.Globals.Get(function);
                script.Call(func, args);
            };
        }

        public void Pick()
        {
            _ = pickable.Pick();
        }

    }
}