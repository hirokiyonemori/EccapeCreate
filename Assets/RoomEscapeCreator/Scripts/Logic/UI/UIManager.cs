using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance = null;
        public Transform messageContainer = null;
        public UIMessage message = null;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            bool usePortrait = Screen.width < Screen.height;
            if (usePortrait)
            {
                messageContainer.GetComponent<RectTransform>().anchorMin = new Vector2(messageContainer.GetComponent<RectTransform>().anchorMin.x, 0.2f);
                messageContainer.GetComponent<RectTransform>().anchorMax = new Vector2(messageContainer.GetComponent<RectTransform>().anchorMax.x, 0.2f);
            }
            else
            {
                messageContainer.GetComponent<RectTransform>().anchorMin = new Vector2(messageContainer.GetComponent<RectTransform>().anchorMin.x, 0.1f);
                messageContainer.GetComponent<RectTransform>().anchorMax = new Vector2(messageContainer.GetComponent<RectTransform>().anchorMax.x, 0.1f);
            }
        }

        public void ShowMessage(string msg)
        {
            message.ShowMessage(msg);
        }
    }
}