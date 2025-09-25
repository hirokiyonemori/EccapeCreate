#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoomScape
{
    public class ExportAssetBundleWindow : EditorWindow
    {
        private GameResource gameResource = null;
        private Vector2 scrollPos;
        private int selectedIndex = -1;
        public static void ShowWindow(string resourceName)
        {
            var window = GetWindow<ExportAssetBundleWindow>(false, "Asset Bundle", true);
            window.minSize = new Vector2(500, 300);
            window.maxSize = new Vector2(500, 300);
            window.gameResource = (GameResource)AssetDatabase.LoadAssetAtPath("Assets/RoomEscapeCreator/Resources/Data/Event/Resource.asset", typeof(GameResource));

            string[] guids = AssetDatabase.FindAssets("t:" + typeof(GameResource).Name);
            var resourceList = new List<string>();
            for (int i = 0; i < guids.Length; i++)
            {
                string guid = guids[i];
                var path = AssetDatabase.GUIDToAssetPath(guid);
                path = Path.GetFileNameWithoutExtension(path);
                if (path == resourceName)
                    window.selectedIndex = i;
            }

        }
        void OnGUI()
        {
            EditorGUILayout.BeginVertical();
            //var spriteRect = new Rect(60,10,60,60);
            //EditorGUILayout.LabelField("Banner");
            //gameResource.banner = (Sprite)EditorGUI.ObjectField(spriteRect, gameResource.banner, typeof(Sprite), false);
            //GUILayout.Space(60);
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(GameResource).Name);
            var resourceList = new List<string>();
            foreach (string guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                path = Path.GetFileNameWithoutExtension(path);
                resourceList.Add(path);
            }

            EditorGUILayout.LabelField("Resource:");
            selectedIndex = EditorGUILayout.Popup(selectedIndex, resourceList.ToArray());

            EditorGUILayout.LabelField("Contents:");
            scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Width(500), GUILayout.Height(180));
            GUILayout.BeginVertical();
            if (selectedIndex > -1)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[selectedIndex]);
                //var bundle = AssetDatabase.GetImplicitAssetBundleName(path);

                var resource = (GameResource)AssetDatabase.LoadAssetAtPath(path, typeof(GameResource));
                if (resource.building != null)
                {
                    EditorGUILayout.LabelField("Building: " + AssetDatabase.GetAssetPath(resource.building));
                }
                if (resource.scripts != null)
                {
                    foreach (var s in resource.scripts)
                    {
                        EditorGUILayout.LabelField("Script: " + AssetDatabase.GetAssetPath(s));
                    }
                }
                if (resource.atlases != null)
                {
                    foreach (var s in resource.atlases)
                    {
                        EditorGUILayout.LabelField("Atlas: " + AssetDatabase.GetAssetPath(s));
                    }
                }
                if (resource.sounds != null)
                {
                    foreach (var s in resource.sounds)
                    {
                        EditorGUILayout.LabelField("Sound: " + AssetDatabase.GetAssetPath(s));
                    }
                }
            }
            GUILayout.EndVertical();
            GUILayout.EndScrollView();

            if (selectedIndex > -1)
            {
                if (GUILayout.Button("Export"))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guids[selectedIndex]);
                    GameResource resource = AssetDatabase.LoadAssetAtPath<GameResource>(path);
                    SetResourceAssetBundle(resource, resourceList[selectedIndex]);

                    string assetBundleDirectory = Application.dataPath + "/../Bundles";
                    Directory.CreateDirectory(assetBundleDirectory);
                    BuildPipeline.BuildAssetBundles(assetBundleDirectory, BuildAssetBundleOptions.None, EditorUserBuildSettings.activeBuildTarget);
                    EditorUtility.RevealInFinder(assetBundleDirectory + "/" + resourceList[selectedIndex]);

                    SetResourceAssetBundle(resource, "");
                }
            }
            EditorGUILayout.EndVertical();
        }

        private void SetResourceAssetBundle(GameResource resource, string bundle)
        {
            var path = AssetDatabase.GetAssetPath(resource);
            AssetImporter.GetAtPath(path).SetAssetBundleNameAndVariant(bundle, "");

            if (resource.building != null)
            {
                path = AssetDatabase.GetAssetPath(resource.building);
                AssetImporter.GetAtPath(path).SetAssetBundleNameAndVariant(bundle, "");
            }
            if (resource.scripts != null)
            {
                foreach (var s in resource.scripts)
                {
                    path = AssetDatabase.GetAssetPath(s);
                    AssetImporter.GetAtPath(path).SetAssetBundleNameAndVariant(bundle, "");
                }
            }
            if (resource.atlases != null)
            {
                foreach (var s in resource.atlases)
                {
                    path = AssetDatabase.GetAssetPath(s);
                    AssetImporter.GetAtPath(path).SetAssetBundleNameAndVariant(bundle, "");
                }
            }
            if (resource.sounds != null)
            {
                foreach (var s in resource.sounds)
                {
                    path = AssetDatabase.GetAssetPath(s);
                    AssetImporter.GetAtPath(path).SetAssetBundleNameAndVariant(bundle, "");
                }
            }
        }
    }
}
#endif