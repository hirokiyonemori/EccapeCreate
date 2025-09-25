using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class Minigame : ActionObject
    {
        public bool isDone = false;
        public event Action OnDone = null;
        public Image image = null;

        protected override void Start()
        {
            base.Start();

            if (objectData.Data["tipOrder"] != null)
            {
                TipOrder = objectData.Data.Value<int>("tipOrder");
            }

        }


#if EditMode
        private void Update()
        {
            if (EditMode)
                image.gameObject.SetActive(true);
        }
#endif

        public void Done()
        {
            if (!isDone)
            {
                isDone = true;
                DoAction();
                OnDone?.Invoke();
            }
        }

        public bool IsDone()
        {
            return isDone;
        }
    }
}