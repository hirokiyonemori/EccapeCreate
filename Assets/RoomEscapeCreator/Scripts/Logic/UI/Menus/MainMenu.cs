using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class MainMenu : Window
    {
        public override void Start()
        {
            base.Start();
            if (GameManager.Instance.IsLoggedIn)
            {

            }
            if (!AudioManager.Instance.IsPlaying("MenuMusic"))
                AudioManager.Instance.PlayMusic("MenuMusic");
        }

        public void Play()
        {
            WindowManager.Instance.ShowWindow("Levels");
        }
        public void ShowEvents()
        {
            WindowManager.Instance.ShowWindow("Events");
        }

        public void ShowShop()
        {
            WindowManager.Instance.ShowWindow("Shop");
        }

        public void ShowSettings()
        {
            WindowManager.Instance.ShowWindow("Settings");
        }

        public override void OnActivate()
        {
            base.OnActivate();
            if (AudioManager.Instance.IsPlaying("InGameMusic"))
                AudioManager.Instance.StopMusic("InGameMusic");

            if (!AudioManager.Instance.IsPlaying("MenuMusic"))
                AudioManager.Instance.PlayMusic("MenuMusic");
        }
        public override void OnDeactivate()
        {
            base.OnDeactivate();
        }
    }
}