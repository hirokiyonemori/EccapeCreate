using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class ProfileMenu : Window
    {
        public RTLTMPro.RTLTextMeshPro UsernameText = null;
        public AvatarDisplayer Avatar = null;
        private bool isDestroyed = false;

        public override void Start()
        {
            base.Start();
            Refresh();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            isDestroyed = true;
        }
        private void Refresh()
        {
            if (GameManager.Instance.IsLoggedIn)
            {
                UsernameText.text = GameManager.Instance.CurrentPlayer.DisplayName;
                Avatar.Load(GameManager.Instance.CurrentPlayer.GetMetadataProperty<string>("Avatar"));
            }
            else
            {
                Close();
            }
        }
    }
}