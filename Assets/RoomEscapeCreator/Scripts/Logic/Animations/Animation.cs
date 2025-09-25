using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class Animation
    {
        protected RoomObject roomObject;
        private bool started = false;
        protected float startTime = 0;
        private float lastTickTime = 0;
        public bool done = false;
        public event Action OnFinished = null;
        public Animation(RoomObject obj)
        {
            roomObject = obj;
        }
        public void Play()
        {
            roomObject.AddAnimation(this);
            started = true;
            startTime = Time.time;
            lastTickTime = Time.time;
            OnStart();
        }

        public void Process()
        {
            if (started)
            {
                float delta = Time.time - lastTickTime;
                bool finished = OnTick(delta);
                lastTickTime = Time.time;
                if (finished)
                    roomObject.RemoveAnimation(this);
            }
        }

        protected virtual void OnStart()
        {

        }
        protected virtual bool OnTick(float delta)
        {
            //returns true if animation is done
            return done;
        }

        protected void OnComplete()
        {
            done = true;
            if (OnFinished != null)
                OnFinished();
        }
    }
}