using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class MessageBoxMenu : Window
    {
        public RTLTMPro.RTLTextMeshPro ContentText = null;
        public GameObject AcceptButton = null;
        public GameObject DeclineButton = null;
        private bool isDestroyed = false;
        public event Action OnAccepted = null;
        public event Action OnDeclined = null;

        public override void Start()
        {
            base.Start();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }

        public void Show(string text, bool yesNoBox = false)
        {
            DeclineButton.SetActive(yesNoBox);
            ContentText.text = text;
        }

        public void Accept()
        {
            OnAccepted?.Invoke();
            Close();
        }
        public void Decline()
        {
            OnDeclined?.Invoke();
            Close();
        }
    }
}