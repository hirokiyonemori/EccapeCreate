using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TweenLib;
using System;

namespace RoomScape
{
    public class Animation_Fade : Animation
    {
        private float from;
        private float to;
        private float duration;
        private TweenEasing ease;
        private float delay;
        public Animation_Fade(RoomObject obj, float fromValue, float toValue, float duration, float delay, TweenEasing ease) : base(obj)
        {
            from = fromValue;
            to = toValue;
            this.duration = duration;
            this.ease = ease;
            this.delay = delay;
        }

        protected override void OnStart()
        {
            base.OnStart();
            roomObject.contentCanvasGroup.alpha = from;
            roomObject.contentCanvasGroup.DOFade(to, duration).SetEase(ease).SetDelay(delay).OnComplete(OnComplete);
        }

    }
}