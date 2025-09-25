using System;

namespace TweenLib
{
    public class Tweener<TweenT, ValueT> : Tween
    {
        internal bool start;

        public DOGetter<TweenT> getter = null;
        public DOSetter<TweenT> setter = null;
        internal TweenPlugin<TweenT, ValueT> tweenPlugin;
        public event Action OnCompleted = null;

        public ValueT startValue;
        public ValueT endValue;
        public ValueT changeValue;

        public float elapsed;
        public float duration;
        public float delay;

        internal TweenEasing easeType;

        internal Tweener()
        {
        }

        internal bool Setup(DOGetter<TweenT> getter, DOSetter<TweenT> setter, ValueT endValue, float duration)
        {
            this.start = false;
            this.getter = getter;
            this.setter = setter;
            if (tweenPlugin == null)
                tweenPlugin = PluginsManager.GetDefaultPlugin<TweenT, ValueT>();
            this.endValue = endValue;
            this.elapsed = 0;
            this.duration = duration;
            this.delay = 0;
            this.easeType = DoTween.DefaultEaseType;
            return true;
        }

        internal override void Update(float deltaTime)
        {
            if (!active)
                return;
            if (!start)
            {
                if (delay > 0)
                {
                    elapsed += deltaTime;
                    if (elapsed >= delay)
                    {
                        elapsed -= delay;
                        tweenPlugin.SetValues(this);
                        start = true;
                    }
                }
                else
                {
                    tweenPlugin.SetValues(this);
                    start = true;
                }
            }
            elapsed = Math.Min(elapsed + deltaTime, duration);
            if (elapsed == duration)
                active = false;
            tweenPlugin.EvaluateAndApply(this, setter, elapsed, duration, startValue, changeValue);
            if (!active)
                OnCompleted?.Invoke();
        }

        public void Kill()
        {
            active = false;
        }

        public bool IsPlaying()
        {
            return active;
        }
    }
}