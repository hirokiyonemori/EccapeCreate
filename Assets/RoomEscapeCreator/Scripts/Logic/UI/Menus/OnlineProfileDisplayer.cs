using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class OnlineProfileDisplayer : MonoBehaviour
    {
        public RTLTMPro.RTLTextMeshPro UsernameText = null;
        public RTLTMPro.RTLTextMeshPro CreditText = null;
        public AvatarDisplayer Avatar = null;
        public EmptyEventTrigger Clickable = null;

        void Start()
        {
            GameManager.Instance.OnLogin += Refresh;
            if (GameManager.Instance.CurrentPlayer != null)
                GameManager.Instance.CurrentPlayer.OnUpdated += Refresh;
            Refresh();
            Clickable.OnClicked += () =>
            {
                WindowManager.Instance.ShowWindow("ProfileMenu");
            };
        }
        private void OnDestroy()
        {
            GameManager.Instance.OnLogin -= Refresh;
            if (GameManager.Instance.CurrentPlayer != null)
                GameManager.Instance.CurrentPlayer.OnUpdated -= Refresh;
        }

        private void Refresh()
        {
            if (GameManager.Instance.IsLoggedIn)
            {
                gameObject.SetActive(true);
                UsernameText.text = GameManager.Instance.CurrentPlayer.DisplayName;
                Avatar.Load(GameManager.Instance.CurrentPlayer.GetMetadataProperty<string>("Avatar"));
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}