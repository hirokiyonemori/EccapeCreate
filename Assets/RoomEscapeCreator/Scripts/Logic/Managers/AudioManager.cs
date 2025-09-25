using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance = null;
        public List<AudioClip> clipList = null;
        private Dictionary<string, AudioClip> clipDictionary = new Dictionary<string, AudioClip>();
        private bool isMute = false;
        private float globalVolume = 1;
        private bool isDestroyed = false;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            for (int i = 0; i < clipList.Count; i++)
            {
                var clip = clipList[i];
                clipDictionary.Add(clip.name, clip);
            }

            if (PlayerPrefs.HasKey("SoundMute"))
                isMute = PlayerPrefs.GetInt("SoundMute") > 0;
            if (PlayerPrefs.HasKey("GlobalVolume"))
                globalVolume = PlayerPrefs.GetFloat("GlobalVolume");
        }
        private void OnDestroy()
        {
            isDestroyed = true;
        }

        public void SetMute(bool mute)
        {
            isMute = mute;
            PlayerPrefs.SetInt("SoundMute", mute ? 1 : 0);

            var audios = GetComponentsInChildren<AudioSource>();
            for (int i = 0; i < audios.Length; i++)
            {
                audios[i].mute = isMute;
            }
        }

        public bool IsMute()
        {
            return isMute;
        }

        public void ChangeGlobalVolume(float volume)
        {
            globalVolume = volume;
            PlayerPrefs.SetFloat("GlobalVolume", volume);

            var audios = GetComponentsInChildren<AudioSource>();
            for (int i = 0; i < audios.Length; i++)
            {
                audios[i].volume = volume;
            }
        }

        public float GetGlobalVolume()
        {
            return globalVolume;
        }

        public AudioSource PlaySound(AudioClip clip, float delay = 0, bool loop = false)
        {
            GameObject obj = new GameObject(clip.name);
            obj.transform.parent = transform;
            var source = obj.AddComponent<AudioSource>();
            source.clip = clip;
            source.mute = isMute;
            source.volume = globalVolume;
            source.loop = loop;
            if (delay <= 0)
                source.Play();
            else
                source.PlayDelayed(delay);
            if (!loop)
                DestroyAudio(source, delay + clip.length);
            return source;
        }

        public AudioSource PlaySound(string id, float delay = 0, bool loop = false)
        {
            if (clipDictionary.TryGetValue(id, out AudioClip clip))
            {
                return PlaySound(clip, delay, loop);
            }
            return null;
        }

        public void PlayMusic(string id)
        {
            var source = PlaySound(id, loop: true);
        }

        public void StopMusic(string id)
        {
            var audios = GetComponentsInChildren<AudioSource>();
            for (int i = 0; i < audios.Length; i++)
            {
                if (audios[i].gameObject.name == id)
                {
                    audios[i].Stop();
                    Destroy(audios[i].gameObject);
                    return;
                }
            }
        }

        public bool IsPlaying(string id)
        {
            var audios = GetComponentsInChildren<AudioSource>();
            for (int i = 0; i < audios.Length; i++)
            {
                if (audios[i].gameObject.name == id)
                {
                    return audios[i].isPlaying;
                }
            }
            return false;
        }

        private async void DestroyAudio(AudioSource source, float delay)
        {
            await Task.Delay((int)(delay * 1000));
            if (isDestroyed)
                return;
            source.Stop();
            Destroy(source.gameObject);
        }
    }
}