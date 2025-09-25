using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class TipButton : GameButton
    {
        public RTLTMPro.RTLTextMeshPro CountText = null;
        private bool isActive = false;
        private bool isDestroyed = false;

        public override void Start()
        {
            base.Start();
            if (!GameManager.Instance.IsLoggedIn)
                GameManager.Instance.OnLogin += OnLogin;
            else
                OnLogin();
        }
        public override void OnDestroy()
        {
            base.OnDestroy();
            GameManager.Instance.OnLogin -= OnLogin;
            isDestroyed = true;
        }

        private void OnLogin()
        {
            GameManager.Instance.OnLogin -= OnLogin;

            if (GameManager.Instance.CurrentPlayer != null)
            {
                var source = GameManager.Instance.CurrentPlayer.GetSource("Tip");
                if (source != null)
                {
                    isActive = source.Value > 0;
                    CountText.text = source.Value.ToString();
                }
                else
                {
                    isActive = false;
                }
            }
            else
            {
                isActive = false;
            }
        }

        public async void Use()
        {
            if (!isActive)
                return;

            isActive = false;
            var building = FindObjectOfType<Building>();
            if (building != null)
            {
                await building.ShowTip();
                if (GameManager.Instance.CurrentPlayer != null)
                {
                    var source = GameManager.Instance.CurrentPlayer.GetSource("Tip");
                    if (source != null)
                    {
                        isActive = source.Value > 0;
                        CountText.text = source.Value.ToString();
                    }
                    else
                    {
                        isActive = false;
                    }
                }
                else
                {
                    isActive = false;
                }
            }
            isActive = true;
        }
    }
}