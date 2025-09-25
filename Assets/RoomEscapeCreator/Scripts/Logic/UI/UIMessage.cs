using TweenLib;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class UIMessage : MonoBehaviour
    {
        public CanvasGroup canvasGroup = null;
        public RTLTMPro.RTLTextMeshPro text = null;
        private Tweener<float, float> tweener = null;
        void Start()
        {
            canvasGroup.alpha = 0;
        }

        public async void ShowMessage(string message, float duration = 2)
        {
            text.text = message;
            if (tweener != null)
                tweener.Kill();
            canvasGroup.alpha = 1;
            await Task.Delay((int)(duration * 1000));
            tweener = DoTween.To(() => canvasGroup.alpha, (float alpha) => canvasGroup.alpha = alpha, 0, 0.1f).OnComplete(() =>
            {
                tweener = null;
            });
        }
    }
}