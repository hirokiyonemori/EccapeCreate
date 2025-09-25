#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RoomScape
{
    public static class EditorExtensions
    {
        public static void CenterOnMainWin(this EditorWindow window)
        {
            var position = window.position;
            position.center = EditorGUIUtility.GetMainWindowPosition().center;
            window.position = position;
        }
    }
}
#endif