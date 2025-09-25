using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class Door : RoomObject
    {
        public bool isOpen = false;
        public void Open()
        {
            isOpen = true;
        }

#if UNITY_EDITOR
        public bool EditMode = false;
        private void OnGUI()
        {
            GUIStyle myButtonStyle = new GUIStyle(GUI.skin.button);
            myButtonStyle.fontSize = 30;

            if (!EditMode)
            {
                if (GUI.Button(new Rect(200, 10, 100, 60), new GUIContent("Edit"), myButtonStyle))
                {
                    EditMode = true;
                }
            }
        }
#endif
    }
}