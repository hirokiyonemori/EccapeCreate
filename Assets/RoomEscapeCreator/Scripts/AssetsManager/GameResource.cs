using MoonSharp.Interpreter;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace RoomScape
{
    [CreateAssetMenu(fileName = "Resource", menuName = "ScriptableObjects/GameResource", order = 1)]
    public class GameResource : ScriptableObject
    {
        public TextAsset building = null;
        public List<TextAsset> scripts;
        public List<SpriteAtlas> atlases;
        public List<AudioClip> sounds;
        private Dictionary<string, TextAsset> scriptsDic = null;
        private Dictionary<string, SpriteAtlas> atlasesDic = null;
        private Dictionary<string, AudioClip> soundsDic = null;
        public bool IsCheckPoint = false;
        [HideInInspector] public AssetBundle assetBundle = null;
        protected virtual void Init()
        {
            if (atlasesDic == null || atlasesDic == null || scriptsDic == null || soundsDic == null)
            {
                atlasesDic = new Dictionary<string, SpriteAtlas>();
                scriptsDic = new Dictionary<string, TextAsset>();
                soundsDic = new Dictionary<string, AudioClip>();
                if (atlases != null)
                {
                    for (int i = 0; i < atlases.Count; i++)
                    {
                        atlasesDic.Add(atlases[i].name, atlases[i]);
                    }
                }
                for (int i = 0; i < scripts.Count; i++)
                {
                    scriptsDic.Add(scripts[i].name, scripts[i]);
                }
                for (int i = 0; i < sounds.Count; i++)
                {
                    soundsDic.Add(sounds[i].name, sounds[i]);
                }
            }
        }

        public Building.BuildingData GetBuilding()
        {
            Init();
            return JsonConvert.DeserializeObject<Building.BuildingData>(building.text);
        }
#if UNITY_EDITOR
        public TextAsset GetBuildingTextAsset()
        {
            Init();
            return building;
        }
#endif
        public Sprite GetSprite(string path)
        {
            Init();
            if (path != null)
            {
                var parts = path.Split(new char[] { '/' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    string atlasName = parts[0];
                    string spriteName = parts[1];
                    if (atlasesDic.TryGetValue(atlasName, out SpriteAtlas atlas))
                    {
                        return atlas.GetSprite(spriteName);
                    }
                }
            }
            return null;
        }
        public TextAsset GetScript(string path)
        {
            Init();
            if (path != null)
            {
                var parts = path.Split(new char[] { '/' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1)
                {
                    string scriptName = parts[0];
                    if (scriptsDic.TryGetValue(scriptName, out TextAsset script))
                    {
                        return script;
                    }
                }
            }
            return null;
        }
        public AudioClip GetSound(string path)
        {
            Init();
            if (path != null)
            {
                if (soundsDic.TryGetValue(path, out AudioClip clip))
                {
                    return clip;
                }
            }
            return null;
        }
    }
}