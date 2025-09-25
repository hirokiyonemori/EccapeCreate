using UnityEngine;

namespace TweenLib {
    public class ColorPlugin : TweenPlugin<Color, Color> {
        public override void SetValues(Tweener<Color, Color> tweener) 
        {
            tweener.startValue = tweener.getter();
            tweener.changeValue = tweener.endValue - tweener.startValue;
        }
        public override void EvaluateAndApply(Tweener<Color, Color> tweener, DOSetter<Color> setter, float elapsed, float duration, Color startValue, Color changeValue) 
        {
            float easeVal = EaseManager.Evaluate(tweener.easeType, elapsed, duration);
            setter(startValue + changeValue * easeVal);
        }
    }
}