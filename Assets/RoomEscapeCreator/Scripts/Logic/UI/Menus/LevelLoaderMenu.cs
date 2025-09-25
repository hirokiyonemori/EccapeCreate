using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class LevelLoaderMenu : Window
    {
        private bool isDestroyed = false;

        public override void Start()
        {
            base.Start();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }
    }
}