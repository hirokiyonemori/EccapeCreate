using System;
using UnityEngine;

namespace TweenLib {
    public class FloatPlugin : TweenPlugin<float, float> 
    {
        public override void SetValues(Tweener<float, float> tweener) 
        {
            tweener.startValue = tweener.getter();
            tweener.changeValue = tweener.endValue - tweener.startValue;
        }
        public override void EvaluateAndApply(Tweener<float, float> tweener, DOSetter<float> setter, float elapsed, float duration, float startValue, float changeValue)
        {
            try
            {
                float easeVal = EaseManager.Evaluate(tweener.easeType, elapsed, duration);
                setter(startValue + changeValue * easeVal);
            }
            catch(Exception e)
            {

            }
        }
    }
}