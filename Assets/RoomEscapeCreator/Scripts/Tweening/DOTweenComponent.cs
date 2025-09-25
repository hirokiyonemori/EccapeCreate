using UnityEngine;

namespace TweenLib {
    public class DOTweenComponent : MonoBehaviour {
        internal static void Create() {
            if (DoTween.instance == null) {
                GameObject main = new GameObject("[DOTween]");
                DontDestroyOnLoad(main);
                DoTween.instance = main.AddComponent<DOTweenComponent>();
            }
        }

        internal static void DestroyInstance() {
            if (DoTween.instance != null) {
                Destroy(DoTween.instance.gameObject);
            }
            DoTween.instance = null;
        }

        // main loop
        private void Update() {
            if (TweenManager.hasActiveTweens()) {
                TweenManager.Update(Time.deltaTime);
            }
        }
    }
}