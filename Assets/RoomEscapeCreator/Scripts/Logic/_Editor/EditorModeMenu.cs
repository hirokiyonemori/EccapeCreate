using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class EditorModeMenu : MonoBehaviour
    {
        public bool IsPopup = false;
#if EditMode
        public event Action onClosed = null;
        public event Action<string, string> onItemSelected;
        public RTLTMPro.RTLTextMeshPro TitleText = null;
        public Transform itemContainer = null;
        public RectTransform scrollRect = null;
        public EditorModeMenuItem GroupPrefab = null;
        public EditorModeMenuItem ItemPrefab = null;
        void Start()
        {

        }
        public void ShowItems(string title, List<Tuple<string, List<string>>> items)
        {
            TitleText.text = title;
            TitleText.gameObject.SetActive(!string.IsNullOrWhiteSpace(title));
            if (string.IsNullOrWhiteSpace(title))
            {
                scrollRect.anchoredPosition = Vector2.zero;
                scrollRect.sizeDelta = Vector2.zero;
            }

            for (int i = 0; i < items.Count; i++)
            {
                var group = items[i].Item1;
                if (items.Count > 1)
                {
                    var item = Instantiate(GroupPrefab, itemContainer);
                    item.Text.text = group;
                }
                var sumItems = items[i].Item2;
                for (int j = 0; j < sumItems.Count; j++)
                {
                    var item = Instantiate(ItemPrefab, itemContainer);
                    item.menu = this;
                    item.group = group;
                    item.Text.text = sumItems[j];
                }
            }
        }

        public void OnItemClicked(EditorModeMenuItem item)
        {
            onItemSelected(item.group, item.Text.text);
            if (IsPopup)
                onClosed();
        }

        public void Close()
        {
            onClosed();
        }
#endif
    }
}
