#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace RoomScape
{
    public class CreateLevelWindow : EditorWindow
    {
        public string editorWindowText = "Choose a level name: ";
        string newLevelName = "";

        void OnGUI()
        {
            GUILayout.Space(10);
            newLevelName = EditorGUILayout.TextField(editorWindowText, newLevelName);

            GUILayout.Space(10);
            if (GUILayout.Button("Create"))
            {
#if UNITY_EDITOR
                //ManageLevelsWindow.ShowWindow();

                var resourcesList = Resources.Load<GameLevelsList>("GameLevels");
                Selection.activeObject = resourcesList;

                if (EditorUtility.DisplayDialog("Create?", "Are you sure you want to create new level?", "Yes", "No"))
                {
                    if (string.IsNullOrWhiteSpace(newLevelName))
                        newLevelName = "Level_" + Time.time.ToString().Replace(".", "_");
                    var path = Application.dataPath + "/RoomEscapeCreator/Resources/Data/" + newLevelName;
                    if (!Directory.Exists(path) || !Directory.EnumerateFileSystemEntries(path).Any())
                    {
                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);
                        var resource = ScriptableObject.CreateInstance<GameResource>();
                        File.WriteAllText(path + "/" + newLevelName + ".txt", "{\"Rooms\":[{\"Id\":\"Room1\",\"Objects\":[],\"Data\":{}}],\"Script\":\"Script\"}");
                        File.WriteAllText(path + "/Script.txt", "function Loaded()\nend");
                        UnityEditor.AssetDatabase.Refresh();

                        SpriteAtlas bgAtlas = new SpriteAtlas();
                        SpriteAtlasExtensions.SetPackingSettings(bgAtlas, new SpriteAtlasPackingSettings()
                        {
                            enableRotation = false,
                            enableTightPacking = false,
                            padding = 8,
                        });
                        AssetDatabase.CreateAsset(bgAtlas, $"Assets/RoomEscapeCreator/Resources/Data/{newLevelName}/Backgrounds.spriteatlas");

                        SpriteAtlas objectsAtlas = new SpriteAtlas();
                        SpriteAtlasExtensions.SetPackingSettings(objectsAtlas, new SpriteAtlasPackingSettings()
                        {
                            enableRotation = false,
                            enableTightPacking = false,
                            padding = 8,
                        });
                        AssetDatabase.CreateAsset(objectsAtlas, $"Assets/RoomEscapeCreator/Resources/Data/{newLevelName}/Objects.spriteatlas");

                        long id = resourcesList.Levels.Count > 0 ? resourcesList.Levels.Max(l => l.Id) + 1 : 1;
                        resourcesList.Levels.Add(new GameLevelsList.LevelInfo()
                        {
                            Id = id,
                            ResourceName = newLevelName,
                            Title = newLevelName,
                            Banner = null,
                        });

                        UnityEditor.AssetDatabase.Refresh();
                        var buildingAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RoomEscapeCreator/Resources/Data/" + newLevelName + "/" + newLevelName + ".txt");
                        var scriptAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RoomEscapeCreator/Resources/Data/" + newLevelName + "/Script.txt");
                        resource.building = buildingAsset;
                        resource.scripts = new List<TextAsset>() { scriptAsset };
                        resource.atlases = new List<SpriteAtlas>() { bgAtlas, objectsAtlas };
                        AssetDatabase.CreateAsset(resource, "Assets/RoomEscapeCreator/Resources/Data/" + newLevelName + "/" + newLevelName + ".asset");
                        UnityEditor.AssetDatabase.SaveAssets();

                        Close();
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Duplicate", "A resource with this name already exists.", "Ok");
                    }
                }
#endif
            }

            if (GUILayout.Button("Abort"))
                Close();
        }

        public static void CreateNewLevelWindow()
        {
            CreateLevelWindow window = new CreateLevelWindow();
            window.minSize = new Vector2(500, 300);
            window.maxSize = new Vector2(500, 300);
            window.titleContent.text = "Create New Level";
            window.CenterOnMainWin();
            window.ShowModalUtility();
        }
    }
}
#endif