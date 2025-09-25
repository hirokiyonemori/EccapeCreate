using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class AvatarDisplayer : MonoBehaviour
    {
        public Image image = null;
        private void Start()
        {

        }

        public void Load(string url)
        {
            if (!string.IsNullOrEmpty(url))
                StartCoroutine(LoadFromUrl(url));
        }

        private IEnumerator LoadFromUrl(string url)
        {
            while (!Caching.ready)
                yield return null;

            using (var www = WWW.LoadFromCacheOrDownload(url, 5))
            {
                yield return www;
                if (!string.IsNullOrEmpty(www.error))
                {
                    Debug.Log(www.error);
                    yield return null;
                }
                var tex = www.texture;
                if (tex != null)
                    image.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            }
        }
    }
}