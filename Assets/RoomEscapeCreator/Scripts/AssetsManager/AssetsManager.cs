using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class AssetsManager : MonoBehaviour
    {
        public static AssetsManager Instance = null;
        private Dictionary<string, GameResource> loadedResources = new Dictionary<string, GameResource>();
        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        public async Task<bool> PreLoadResources(List<string> paths, uint version, Action<float> progress = null)
        {
            if (paths == null)
                return false;
            List<string> pathsToLoad = paths.Where(p => !loadedResources.ContainsKey(p)).ToList();
            Dictionary<GameResourceLoader, float> progressList = new Dictionary<GameResourceLoader, float>();
            int failCount = 0;
            Action<GameResourceLoader, float> progressFunc = (loader, p) =>
            {
                if (progress != null)
                {
                    if (progressList.ContainsKey(loader))
                        progressList[loader] = p;
                    var sum = progressList.Sum(p => p.Value);
                    progress.Invoke(sum / pathsToLoad.Count);
                }
            };
            List<Task<bool>> tasks = new List<Task<bool>>();
            for (int i = 0; i < pathsToLoad.Count; i++)
            {
                var path = pathsToLoad[i];
                GameResourceLoader resourceLoader = new GameResourceLoader(path);
                tasks.Add(resourceLoader.PreLoad(version, progressFunc));
                progressList.Add(resourceLoader, 0);
            }
            await Task.WhenAll(tasks);
            /*for (int i = 0; i < tasks.Count; i++)
            {
                var resource = tasks[i].Result;
                if (resource == null)
                    failCount++;
                if (resource != null && resource.assetBundle != null)
                    resource.assetBundle.Unload(true);
            }*/
            return failCount <= 0;
        }

        public async Task<bool> LoadResource(string path, uint version, Action<float> progress = null)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;
            if (!loadedResources.ContainsKey(path))
            {
                GameResourceLoader resourceLoader = new GameResourceLoader(path);
                var resource = await resourceLoader.Load(version, (loader, p) => { progress?.Invoke(p); });
                if (resource != null)
                {
                    loadedResources.Add(path, resource);
                    return true;
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        public void UnloadResource(string path)
        {
            if (loadedResources.TryGetValue(path, out var resource))
            {
                if (resource.assetBundle != null)
                    resource.assetBundle.Unload(true);
            }
            loadedResources.Remove(path);
        }

        public GameResource GetResourceFromPath(string path)
        {
            if (loadedResources.TryGetValue(path, out var resource))
            {
                return resource;
            }
            return null;
        }

        public GameResource GetResourceFromPath(string path, out string relativePath)
        {
            relativePath = "";
            if (string.IsNullOrEmpty(path))
                return null;
            if (!path.StartsWith("http:"))
            {
                var parts = path.Split(new char[] { ':' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 1)
                {
                    relativePath = parts[1];
                    return GetResourceFromPath(parts[0]);
                }
            }
            return GetResourceFromPath(path);
        }

        public Sprite GetSprite(GameResource resource, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;
            if (resource != null && !path.Contains(":"))
                return resource.GetSprite(path);

            resource = AssetsManager.Instance.GetResourceFromPath(path, out var relativePath);
            if (resource != null)
            {
                return resource.GetSprite(relativePath);
            }
            return null;
        }
        public TextAsset GetScript(GameResource resource, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;
            if (resource != null && !path.Contains(":"))
                return resource.GetScript(path);

            resource = AssetsManager.Instance.GetResourceFromPath(path, out var relativePath);
            if (resource != null)
                return resource.GetScript(relativePath);
            return null;
        }
    }
}