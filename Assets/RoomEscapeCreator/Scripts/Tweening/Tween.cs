using UnityEngine;

namespace TweenLib {
    public abstract class Tween
    {
        public GameObject gameObject = null;
        public bool active { get; internal set; }
        internal abstract void Update(float dt);
    }
}