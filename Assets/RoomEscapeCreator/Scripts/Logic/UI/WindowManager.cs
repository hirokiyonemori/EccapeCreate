using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RoomScape
{
    public class WindowManager : MonoBehaviour
    {
        public static WindowManager Instance = null;
        public List<Window> windowsPrefab = null;
        private Dictionary<string, Window> windowsPrefabDic = new Dictionary<string, Window>();

        private List<Window> windows = new List<Window>();

        public List<string> AutoCreateMenus = new List<string>();

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            for (int i = 0; i < windowsPrefab.Count; i++)
            {
                Window w = windowsPrefab[i];
                windowsPrefabDic.Add(w.name, w);
            }
        }

        void Start()
        {
            for (int i = 0; i < AutoCreateMenus.Count; i++)
            {
                ShowWindow(AutoCreateMenus[i]);
            }
        }

        public Window ShowWindow(string name)
        {
            if (windowsPrefabDic.TryGetValue(name, out Window w))
            {
                var window = Instantiate(w, transform);
                window.name = name;
                window.canvas.overrideSorting = true;
                window.canvas.sortingOrder = windows.Count > 0 ? windows.Max(w => w.canvas.sortingOrder) + 1 : 1;
                if (windows.Count > 0)
                    windows.Last().OnDeactivate();
                windows.Add(window);
                window.OnActivate();
                return window;
            }
            return null;
        }
        internal void WindowDestroyed(Window window)
        {
            if (windows.Remove(window))
            {
                if (windows.Count > 0)
                    windows.Last().OnActivate();
            }
        }

        public void CloseAll()
        {
            for (int i = windows.Count - 1; i >= 0; i--)
            {
                Destroy(windows[i].gameObject);
            }
        }

        public bool IsWindowOnTop(string name)
        {
            if (windows.Count > 0 && windows.Last().name.Equals(name))
                return true;
            return false;
        }
        public Window GetWindowOnTop()
        {
            if (windows.Count > 0)
                return windows.Last();
            return null;
        }
    }
}