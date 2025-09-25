using UnityEngine;
using System;

namespace TweenLib {
    public static class EaseManager {
        public static float Evaluate(TweenEasing easeType, float elapsed, float duration) {
            return TweenEasingHandler.Apply(easeType, elapsed, 0, 1, duration);
        }
    }
}