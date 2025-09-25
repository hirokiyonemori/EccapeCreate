using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class AnimationProxy
    {
        private Script script = null;
        private Animation animation = null;
        private string onCompletedFunction = "";
        public AnimationProxy(Script script, Animation animation)
        {
            this.script = script;
            this.animation = animation;
        }

        public void OnComplete(string function, params DynValue[] args)
        {
            onCompletedFunction = function;
            animation.OnFinished += () =>
            {
                DynValue function = script.Globals.Get(onCompletedFunction);
                script.Call(function, args);
            };
        }
    }
}