using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace RoomScape
{
    public class GameResourceLoader
    {
        private string path;

        private static bool isFirstTime = true;
        public GameResourceLoader(string path)
        {
#if UNITY_EDITOR
            if (isFirstTime)
                Caching.ClearCache();
            isFirstTime = false;
#endif
            this.path = path;
        }

        private string GetCachePath(string path)
        {
            var hash = Convert.ToBase64String(Encoding.UTF8.GetBytes(path));
            var p = GetAppDataPath() + "/" + hash;
            return p;
        }
        public async Task<bool> PreLoad(uint version, Action<GameResourceLoader, float> progress = null)
        {
            if (path.Contains("http") || path.Contains("https"))
            {
                UnityWebRequest www = UnityWebRequestAssetBundle.GetAssetBundle(path, version, 0);
                var response = www.SendWebRequest();

                float p = response.progress;
                while (!response.isDone)
                {
                    await Task.Delay(1);
                    if (p != response.progress)
                    {
                        p = response.progress;
                        progress?.Invoke(this, p * 0.8f);
                    }
                }
                progress?.Invoke(this, 0.8f);

                if (response.webRequest.result != UnityWebRequest.Result.Success)
                {
                    return false;
                }
                return true;
            }
            return true;
        }
        public async Task<GameResource> Load(uint version, Action<GameResourceLoader, float> progress = null)
        {
            if (path.Contains("http") || path.Contains("https"))
            {
                UnityWebRequest www = UnityWebRequestAssetBundle.GetAssetBundle(path, version, 0);
                var response = www.SendWebRequest();

                float p = response.progress;
                while (!response.isDone)
                {
                    await Task.Delay(1);
                    if (p != response.progress)
                    {
                        p = response.progress;
                        progress?.Invoke(this, p * 0.8f);
                    }
                }
                progress?.Invoke(this, 0.8f);

                if (response.webRequest.result != UnityWebRequest.Result.Success)
                {
                    Debug.Log(www.error);
                    return null;
                }
                else
                {
                    AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(www);
                    p = 0;
                    var request = bundle.LoadAllAssetsAsync<GameResource>();
                    while (!request.isDone)
                    {
                        await Task.Delay(1);
                        if (p != request.progress)
                        {
                            p = request.progress;
                            progress?.Invoke(this, 0.8f + (p * 0.2f));
                        }
                    }
                    if (request.allAssets != null)
                    {
                        var resource = request.allAssets.Select(a => a as GameResource).FirstOrDefault();
                        if (resource != null)
                            resource.assetBundle = bundle;
                        return resource;
                    }
                }
            }
            else
            {
                var resource = Resources.LoadAsync<GameResource>("Data/" + path + "/" + path);
                while (!resource.isDone)
                    await Task.Delay(1);
                if (resource.asset != null)
                {
                    return resource.asset as GameResource;
                }
                float p = 0;
                var request = AssetBundle.LoadFromFileAsync(path);
                while (!request.isDone)
                {
                    await Task.Delay(1);
                    if (p != request.progress)
                    {
                        p = request.progress;
                        progress?.Invoke(this, p);
                    }
                }
                if (request.assetBundle != null)
                {
                    AssetBundle bundle = request.assetBundle;

                    var req = bundle.LoadAllAssetsAsync<GameResource>();
                    while (!req.isDone)
                    {
                        await Task.Delay(1);
                        if (p != req.progress)
                        {
                            p = req.progress;
                            progress?.Invoke(this, 0.8f + (p * 0.2f));
                        }
                    }
                    if (req.allAssets != null)
                    {
                        var r = req.allAssets.Select(a => a as GameResource).FirstOrDefault();
                        if (r != null)
                            r.assetBundle = bundle;
                        return r;
                    }
                }
            }
            return null;
        }


        public static string GetAppDataPath()
        {
            string path = "";
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                IntPtr obj_context = AndroidJNI.FindClass("android/content/ContextWrapper");
                IntPtr method_getFilesDir = AndroidJNIHelper.GetMethodID(obj_context, "getFilesDir", "()Ljava/io/File;");

                using (AndroidJavaClass cls_UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    using (AndroidJavaObject obj_Activity = cls_UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                    {
                        IntPtr file = AndroidJNI.CallObjectMethod(obj_Activity.GetRawObject(), method_getFilesDir, new jvalue[0]);
                        IntPtr obj_file = AndroidJNI.FindClass("java/io/File");
                        IntPtr method_getAbsolutePath = AndroidJNIHelper.GetMethodID(obj_file, "getAbsolutePath", "()Ljava/lang/String;");

                        path = AndroidJNI.CallStringMethod(file, method_getAbsolutePath, new jvalue[0]);

                        if (path != null)
                        {
                            Debug.Log("Got internal path: " + path);
                        }
                        else
                        {
                            Debug.Log("Using fallback path");
                            path = Application.persistentDataPath;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.ToString());
            }
#else
            path = Application.persistentDataPath;
#endif
            return path;
        }
    }
}