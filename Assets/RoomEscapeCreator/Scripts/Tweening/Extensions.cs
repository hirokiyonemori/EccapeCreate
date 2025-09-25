using System;
using UnityEngine;

namespace TweenLib {
    public static class Extensions {

        public static Tweener<Vector3, Vector3> DOMove(this Transform target, Vector3 endValue, float duration) 
        {
            var tween = DoTween.To(() => target.position, p => target.position = p, endValue, duration);
            tween.gameObject = target.gameObject;
            return tween;
        }
        public static Tweener<Vector3, Vector3> DOLocalMove(this Transform target, Vector3 endValue, float duration)
        {
            var tween = DoTween.To(() => target.localPosition, p => target.localPosition = p, endValue, duration);
            tween.gameObject = target.gameObject;
            return tween;
        }
        public static Tweener<Vector3, Vector3> DOLocalRotate(this Transform target, Vector3 endValue, float duration)
        {
            var tween = DoTween.To(() => target.localEulerAngles, p => target.localEulerAngles = p, endValue, duration);
            tween.gameObject = target.gameObject;
            return tween;
        }
        public static Tweener<float, float> DOFade(this CanvasGroup target, float endValue, float duration)
        {
            var tween = DoTween.To(() => target.alpha, p => target.alpha = p, endValue, duration);
            tween.gameObject = target.gameObject;
            return tween;
        }

        public static Tweener<float, float> DOScale(this Transform target, float endValue, float duration)
        {
            var tween = DoTween.To(() => target.localScale.x, s => target.localScale = new Vector3(s,s,s), endValue, duration);
            tween.gameObject = target.gameObject;
            return tween;
        }

        public static Tweener<Color, Color> DOColor(this Material target, Color endValue, float duration) 
        {
            return DoTween.To(() => target.color, c => target.color = c, endValue, duration);
        }

        public static Tweener<TweenVT, StoreVT> SetDelay<TweenVT, StoreVT>(this Tweener<TweenVT, StoreVT> tweener, float delay)
        {
            if (tweener != null && tweener.active)
            {
                tweener.delay = delay;
            }
            return tweener;
        }
        public static Tweener<TweenVT, StoreVT> SetEase<TweenVT, StoreVT>(this Tweener<TweenVT, StoreVT> tweener, TweenEasing ease) 
        {
            if (tweener != null && tweener.active) {
                tweener.easeType = ease;
            }
            return tweener;
        }
        public static Tweener<TweenVT, StoreVT> OnComplete<TweenVT, StoreVT>(this Tweener<TweenVT, StoreVT> tweener, Action action)
        {
            if (tweener != null && tweener.active)
            {
                tweener.OnCompleted += action;
            }
            return tweener;
        }

        public static void DOKill(this Transform tweener)
        {
            TweenManager.GetObjectTweens(tweener.gameObject).ForEach(t => { t.active = false; });
        }
        public static void DOKill(this Component tweener)
        {
            TweenManager.GetObjectTweens(tweener.gameObject).ForEach(t => { t.active = false; });
        }
    }
}