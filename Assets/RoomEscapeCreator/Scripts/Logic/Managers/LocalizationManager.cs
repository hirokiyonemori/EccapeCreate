using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance = null;

        public static string GetTranslation(string key)
        {
            return key;
        }
    }
}