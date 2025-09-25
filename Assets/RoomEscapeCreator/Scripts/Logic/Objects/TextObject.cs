using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RoomScape
{
    public class TextObject : RoomObject
    {
        public RTLTMPro.RTLTextMeshPro text = null;

        protected override void Awake()
        {
            base.Awake();
        }
    }
}