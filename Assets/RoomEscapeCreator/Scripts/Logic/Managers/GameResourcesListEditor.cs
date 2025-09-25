#if UNITY_EDITOR && false
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace RoomScape
{
    [CustomEditor(typeof(GameResourcesList))]
    public class GameResourcesListEditor : Editor
    {
        private string NewResourceName;
        void OnEnable()
        {
            //lookAtPoint = serializedObject.FindProperty("lookAtPoint");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            var gameResourcesList = (GameResourcesList)target;
            serializedObject.Update();
            if (GUILayout.Button("Auto Fill"))
            {
                var gameResources = GetAllInstances<GameResource>();
                foreach (var gameResource in gameResources)
                {
                    if (!gameResourcesList.Resources.Contains(gameResource))
                        gameResourcesList.Resources.Add(gameResource);
                }
            }
            GUILayout.Label("New Resource Name:");
            NewResourceName = GUILayout.TextField(NewResourceName);
            if (GUILayout.Button("Create New"))
            {
                var path = Application.dataPath + "/RoomEscapeCreator/Resources/Data/" + NewResourceName;
                if (!Directory.Exists(path) || !Directory.EnumerateFileSystemEntries(path).Any())
                {
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);
                    var resource = ScriptableObject.CreateInstance<GameResource>();
                    resource.Name = NewResourceName;
                    resource.ResourceName = NewResourceName;
                    File.WriteAllText(path + "/" + NewResourceName + ".txt", "{\"Rooms\":[{\"Id\":\"Room1\",\"Objects\":[],\"Data\":{}}],\"Script\":\"Script\"}");
                    File.WriteAllText(path + "/Script.txt", "function Loaded()\nend");
                    UnityEditor.AssetDatabase.Refresh();
                    var buildingAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RoomEscapeCreator/Resources/Data/" + NewResourceName + "/" + NewResourceName + ".txt");
                    var scriptAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RoomEscapeCreator/Resources/Data/" + NewResourceName + "/Script.txt");
                    resource.building = buildingAsset;
                    resource.scripts = new List<TextAsset>() { scriptAsset };
                    AssetDatabase.CreateAsset(resource, "Assets/RoomEscapeCreator/Resources/Data/" + NewResourceName + "/" + NewResourceName + ".asset");
                    gameResourcesList.Resources.Add(resource);
                    EditorUtility.SetDirty(gameResourcesList);
                    UnityEditor.AssetDatabase.SaveAssets();
                    LevelManager.Instance.Refresh();
                }
                else
                {
                    EditorUtility.DisplayDialog("Duplicate", "A resource with this name already exists.", "Ok");
                }
            }
            EditorUtility.SetDirty(this);
            serializedObject.ApplyModifiedProperties();
        }

        public static List<T> GetAllInstances<T>() where T : ScriptableObject
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);  //FindAssets uses tags check documentation for more info
            List<T> list = new List<T>();
            for (int i = 0; i < guids.Length; i++)         //probably could get optimized 
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var asset = AssetDatabase.LoadAssetAtPath<T>(path);

                var bundle = AssetDatabase.GetImplicitAssetBundleName(path);
                if (bundle != "event")
                {
                    list.Add(asset);
                }
            }

            return list;

        }
    }
}
#endif