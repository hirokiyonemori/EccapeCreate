using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class SettingsMenu : Window
    {
        public Slider VolumeSlider = null;
        public Toggle MuteToggle = null;
        public GameObject AcceptButton = null;
        public GameObject DeclineButton = null;

        public override void Start()
        {
            base.Start();
            VolumeSlider.value = AudioManager.Instance.GetGlobalVolume();
            MuteToggle.isOn = !AudioManager.Instance.IsMute();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
        }
        public void Accept()
        {
            if (AudioManager.Instance.GetGlobalVolume() != VolumeSlider.value)
                AudioManager.Instance.ChangeGlobalVolume(VolumeSlider.value);

            if (AudioManager.Instance.IsMute() != !MuteToggle.isOn)
                AudioManager.Instance.SetMute(!MuteToggle.isOn);

            Close();
        }
        public void Decline()
        {
            Close();
        }
    }
}