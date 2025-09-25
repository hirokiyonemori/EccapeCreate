using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TweenLib;
using System.Threading.Tasks;

namespace RoomScape
{
    public class Window : MonoBehaviour
    {
        public Canvas canvas = null;
        public CanvasGroup canvasGroup = null;
        public event Action OnClosed = null;
        public virtual void Start()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0;
                canvasGroup.DOFade(1, 0.2f);
            }
        }
        public virtual void OnDestroy()
        {
            if (WindowManager.Instance != null)
                WindowManager.Instance.WindowDestroyed(this);
        }

        public virtual void OnActivate()
        {

        }
        public virtual void OnDeactivate()
        {

        }

        public async void Close()
        {
            if (WindowManager.Instance != null)
                WindowManager.Instance.WindowDestroyed(this);
            await Closing();
            OnClosed?.Invoke();
            if (canvasGroup != null)
            {
                canvasGroup.DOFade(0, 0.2f).OnComplete(() =>
                {
                    Destroy(gameObject);
                });
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public virtual async Task Closing()
        {

        }
    }
}