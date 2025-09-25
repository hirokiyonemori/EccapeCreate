using System.Collections.Generic;
using UnityEngine;

namespace TweenLib {
    public static class DoTween {
        public static DOTweenComponent instance;
        public static TweenEasing DefaultEaseType = TweenEasing.Linear;
        internal static bool initialized = false;
        public static void Init(TweenEasing? easeTypeByDefault = null) 
        {
            if (initialized) {
                return;
            }
            if (easeTypeByDefault != null) {
                DefaultEaseType = (TweenEasing)easeTypeByDefault;
            }
            DOTweenComponent.Create();
            initialized = true;
        }

        private static void AutoInit() 
        {
            Init(null);
        }

        private static void InitCheck() 
        {
            if (!initialized) 
                AutoInit();
        }

        private static Tweener<TweenT, ValueT> ApplyTo<TweenT, ValueT>(DOGetter<TweenT> getter, DOSetter<TweenT> setter, ValueT endValue, float duration) 
        {
            InitCheck();
            Tweener<TweenT, ValueT> tweener = TweenManager.GetTweener<TweenT, ValueT>();
            bool setupOk = tweener.Setup(getter, setter, endValue, duration);
            if (setupOk) {
                return tweener;
            }
            else {
                return null;
            }
        }
        public static Tweener<Vector3, Vector3> To(DOGetter<Vector3> getter, DOSetter<Vector3> setter, Vector3 endValue, float duration)
        {
            return ApplyTo(getter, setter, endValue, duration);
        }
        public static Tweener<Color, Color> To(DOGetter<Color> getter, DOSetter<Color> setter, Color endValue, float duration) 
        {
            return ApplyTo(getter, setter, endValue, duration);
        }
        public static Tweener<float, float> To(DOGetter<float> getter, DOSetter<float> setter, float endValue, float duration)
        {
            return ApplyTo(getter, setter, endValue, duration);
        }
    }
}