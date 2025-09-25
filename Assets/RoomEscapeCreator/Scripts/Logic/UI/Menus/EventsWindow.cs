using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class EventsWindow : Window
    {
        public EventItem eventPrefab = null;
        public Transform eventsContainer = null;
        public GameObject loadingContainer = null;
        public GameObject networkProblemContainer = null;
        private bool isDestroyed = false;
        public override void Start()
        {
            base.Start();
            ShowEvents();
            EventsManager.Instance.OnEventsUpdated += OnEventsUpdated;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            EventsManager.Instance.OnEventsUpdated -= OnEventsUpdated;
            isDestroyed = true;
        }
        public override Task Closing()
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("MainMenu");
            return base.Closing();
        }

        private void OnEventsUpdated(bool loaded)
        {
        }

        private async void ShowEvents()
        {
            loadingContainer.gameObject.SetActive(true);
            eventsContainer.gameObject.SetActive(false);
            var events = await EventsManager.Instance.GetEvents();
            if (isDestroyed)
                return;
            if (events != null)
            {
                foreach (Transform child in eventsContainer)
                    Destroy(child.gameObject);
                loadingContainer.gameObject.SetActive(false);
                eventsContainer.gameObject.SetActive(true);
                for (int i = 0; i < events.Count; i++)
                {
                    var eventInfo = events[i];
                    var item = Instantiate(eventPrefab, eventsContainer);
                    item.window = this;
                    item.SetData(eventInfo);
                }
            }
            else
            {
                loadingContainer.gameObject.SetActive(false);
                networkProblemContainer.gameObject.SetActive(true);
            }
        }

        public void Back()
        {
            Destroy(gameObject);
            WindowManager.Instance.ShowWindow("MainMenu");
        }

    }
}