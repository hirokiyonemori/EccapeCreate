using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace RoomScape
{
    public class GameButton : MonoBehaviour
    {
        public EmptyEventTrigger clickable = null;
        public Action OnClicked = null;
        public UnityEvent Clicked = null;
        public virtual void Start()
        {
            clickable.OnClicked += () =>
            {
                OnClicked?.Invoke();
                Clicked?.Invoke();
            };
        }

        public virtual void OnDestroy()
        {

        }
    }
}