using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using RoomScape;

namespace TweenLib {
    internal static class TweenManager {
        internal static List<Tween> activeTweens = new List<Tween>();
        internal static List<Tween> tempTweens = new List<Tween>();

        internal static Tweener<TweenVT, StoreVT> GetTweener<TweenVT, StoreVT>() {
            Tweener<TweenVT, StoreVT> tweener = new Tweener<TweenVT, StoreVT>();
            AddActiveTween(tweener);
            return tweener;
        }
        internal static bool hasActiveTweens() {
            return activeTweens.Count > 0;
        }
        private static void AddActiveTween(Tween tween) {
            tween.active = true;
            activeTweens.Add(tween);
        }

        internal static void AddActiveTweenToSequence(Tween tween) {
            RemoveActiveTween(tween);
        }
        private static void RemoveActiveTween(Tween tween) {
            activeTweens.Remove(tween);
        }

        internal static List<Tween> GetObjectTweens(GameObject gameObject)
        {
            List<Tween> list = new List<Tween>();
            foreach(var tween in activeTweens)
            {
                if (tween.gameObject == gameObject)
                {
                    list.Add(tween);
                }
            }
            return list;
        }

        internal static void Update(float dt) {
            bool willKill = false;
            tempTweens.Clear();
            foreach (Tween tween in activeTweens)
                tempTweens.Add(tween);
            foreach (Tween tween in tempTweens) {
                if (!tween.active || (tween.gameObject?.IsDestroyed()??false)) {
                    willKill = true;
                }
                else {
                    tween.Update(dt);
                    if (!tween.active) {
                        willKill = true;
                    }
                }
            }
            if (willKill) {
                activeTweens.RemoveAll(t => !t.active);
            }
        }
    }
}