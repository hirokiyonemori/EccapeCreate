using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TweenLib;
using System;

namespace RoomScape
{
    public class Animation_Rotation : Animation
    {
        private Vector3 from;
        private Vector3 to;
        private float duration;
        private TweenEasing ease;
        private float delay;
        public Animation_Rotation(RoomObject obj, Vector3 fromPos, Vector3 toPos, float duration, float delay, TweenEasing ease) : base(obj)
        {
            from = fromPos;
            to = toPos;
            this.duration = duration;
            this.ease = ease;
            this.delay = delay;
        }

        protected override void OnStart()
        {
            base.OnStart();
            roomObject.transform.localEulerAngles = from;
            roomObject.transform.DOLocalRotate(to, duration).SetEase(ease).SetDelay(delay).OnComplete(OnComplete);
        }

    }
}