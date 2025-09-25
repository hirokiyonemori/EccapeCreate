using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class EditorModeMenuItem : MonoBehaviour
    {
        public RTLTMPro.RTLTextMeshPro Text = null;
        [HideInInspector] public EditorModeMenu menu = null;
        public string group = null;
#if EditMode
        void Start()
        {
        }

        public void OnClicked()
        {
            menu.OnItemClicked(this);
        }
#endif
    }
}