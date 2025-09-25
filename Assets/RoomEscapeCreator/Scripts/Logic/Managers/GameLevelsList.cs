using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    [CreateAssetMenu(fileName = "GameLevels", menuName = "ScriptableObjects/GameLevels", order = 1)]
    public class GameLevelsList : ScriptableObject
    {
        [Serializable]
        public class LevelInfo
        {
            public long Id;
            public string Title;
            public string ResourceName;
            public Sprite Banner;
            public bool Portrait;
        }
        public List<LevelInfo> Levels = new List<LevelInfo>();
    }
}