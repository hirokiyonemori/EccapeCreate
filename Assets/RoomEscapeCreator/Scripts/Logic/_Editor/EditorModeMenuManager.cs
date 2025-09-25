using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class EditorModeMenuManager : MonoBehaviour
    {
        public static EditorModeMenuManager Instance = null;
        public Canvas canvas = null;
        public EditorModeMenu MenuPrefab = null;
        public GameObject Clickable = null;

#if EditMode
        private List<EditorModeMenu> menus = new List<EditorModeMenu>();
        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            canvas.enabled = false;
        }

        void Start()
        {

        }

        public EditorModeMenu ShowMenu(Vector2 pos, List<string> items, Action<string, string> onItemSelected, bool popup = true, string title = null)
        {
            return ShowMenu(pos, new List<Tuple<string, List<string>>>() { new Tuple<string, List<string>>("All", items) }, onItemSelected, popup, title);
        }
        public EditorModeMenu ShowMenu(Vector2 pos, List<Tuple<string, List<string>>> items, Action<string, string> onItemSelected, bool popup = true, string title = null)
        {
            var menu = Instantiate(MenuPrefab, transform);
            menu.ShowItems(title, items);
            menu.onItemSelected += onItemSelected;
            menu.IsPopup = popup;
            menu.onClosed += () =>
            {
                menus.Remove(menu);
                canvas.enabled = menus.Count > 0;
                Destroy(menu.gameObject);
            };
            menus.Add(menu);
            canvas.enabled = true;
            var rectTransform = menu.GetComponent<RectTransform>();
            rectTransform.position = pos;
            if (rectTransform.localPosition.y < canvas.GetComponent<RectTransform>().sizeDelta.y / 4)
                rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, canvas.GetComponent<RectTransform>().sizeDelta.y / 4, rectTransform.localPosition.z);
            if (rectTransform.anchoredPosition.x > canvas.GetComponent<RectTransform>().sizeDelta.x - rectTransform.sizeDelta.x)
                rectTransform.anchoredPosition = new Vector2(canvas.GetComponent<RectTransform>().sizeDelta.x - rectTransform.sizeDelta.x, rectTransform.anchoredPosition.y);

            if (popup)
                Clickable.SetActive(true);
            return menu;
        }

        public void OnClicked()
        {
            for (int i = menus.Count - 1; i >= 0; i--)
            {
                var menu = menus[i];
                if (menu.IsPopup)
                {
                    menu.Close();
                    Clickable.SetActive(menus.Exists(m => m.IsPopup));
                    return;
                }
            }
        }

#endif
    }
}