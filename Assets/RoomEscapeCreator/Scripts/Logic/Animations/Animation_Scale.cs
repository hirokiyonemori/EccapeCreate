using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TweenLib;
using System;

namespace RoomScape
{
    public class Animation_Scale : Animation
    {
        private float from;
        private float to;
        private float duration;
        private TweenEasing ease;
        private float delay;
        public Animation_Scale(RoomObject obj, float fromScale, float toScale, float duration, float delay, TweenEasing ease) : base(obj)
        {
            from = fromScale;
            to = toScale;
            this.duration = duration;
            this.ease = ease;
            this.delay = delay;
        }

        protected override void OnStart()
        {
            base.OnStart();
            roomObject.transform.localScale = new Vector3(from, from, from);
            roomObject.transform.DOScale(to, duration).SetEase(ease).SetDelay(delay).OnComplete(OnComplete);
        }

    }
}