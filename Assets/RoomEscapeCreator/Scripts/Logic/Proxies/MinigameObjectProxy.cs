using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class MinigameObjectProxy : RoomObjectProxy
    {
        private Minigame minigame = null;
        public bool IsDone
        {
            get
            {
                return minigame.isDone;
            }
        }
        public MinigameObjectProxy(Script script, Minigame obj) : base(script, obj)
        {
            this.minigame = obj;
        }

        public void OnDone(string function, params DynValue[] args)
        {
            minigame.OnDone += () =>
            {
                DynValue func = script.Globals.Get(function);
                if (func == null || func.IsNil())
                    func = minigame.building.script.Globals.Get(function);
                script.Call(func, args);
            };
        }

        public void Done()
        {
            minigame.Done();
        }
    }
}