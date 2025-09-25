using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class CombinableObjectProxy : RoomObjectProxy
    {
        private CombinableObject combinableObject = null;
        private bool isPlayingAnimation = false;

        public CombinableObjectProxy(Script script, CombinableObject obj) : base(script, obj)
        {
            this.combinableObject = obj;
        }

        public void OnCombining(string function, params DynValue[] args)
        {
            combinableObject.Combining += async () =>
            {
                DynValue func = script.Globals.Get(function);
                script.Call(func, args);
                await Task.Delay(10);
                while (isPlayingAnimation)
                    await Task.Delay(10);
            };
        }

        public void StartAnimation()
        {
            isPlayingAnimation = true;
        }
        public void EndAnimation()
        {
            isPlayingAnimation = false;
        }
    }
}