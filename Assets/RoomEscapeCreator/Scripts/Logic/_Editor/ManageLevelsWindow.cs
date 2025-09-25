#if UNITY_EDITOR
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace RoomScape
{
    public class ManageLevelsWindow : EditorWindow
    {
        private Vector2 scrollPosition;
        private GameLevelsList levelsList = null;
        private GUIStyle bgGuiStyle;
        bool isDestroyed = false;
        [MenuItem("Tools/Manage Levels")]
        public static void ShowWindow()
        {
            var window = GetWindow<ManageLevelsWindow>(false, "Level Management", true);
            window.Init();
        }
        void Init()
        {
            minSize = new Vector2(500, 300);
            levelsList = Resources.Load<GameLevelsList>("GameLevels");
            bgGuiStyle = new GUIStyle();
            bgGuiStyle.normal = new GUIStyleState();
            bgGuiStyle.normal.textColor = Color.black;
            bgGuiStyle.normal.background = Texture2D.blackTexture;
        }

        private void OnDisable()
        {
            isDestroyed = true;
        }

        async void CheckLoop()
        {
            while (levelsList == null && !isDestroyed)
            {
                await Task.Delay(1000);
                if (!isDestroyed)
                    Init();
            }
        }

        private void OnEnable()
        {
            isDestroyed = false;
            if (levelsList == null)
                Init();
            if (levelsList == null)
                CheckLoop();
        }

        public static readonly string[] Symbols = new string[] {
         "EditMode"
    };
        static void AddEditModeDefineSymbol()
        {
            string definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            List<string> allDefines = definesString.Split(';').ToList();
            allDefines.AddRange(Symbols.Except(allDefines));
            PlayerSettings.SetScriptingDefineSymbolsForGroup(
                EditorUserBuildSettings.selectedBuildTargetGroup,
                string.Join(";", allDefines.ToArray()));
        }
        static void RemoveEditModeDefineSymbol()
        {
            string definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            List<string> allDefines = definesString.Split(';').ToList();
            allDefines.Remove("EditMode");
            PlayerSettings.SetScriptingDefineSymbolsForGroup(
                EditorUserBuildSettings.selectedBuildTargetGroup,
                string.Join(";", allDefines.ToArray()));
        }

        void OnGUI()
        {
            GUILayout.Space(10);
            string definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            List<string> allDefines = definesString.Split(';').ToList();
            if (!allDefines.Contains("EditMode"))
            {
                if (GUILayout.Button("Enable Edit Mode"))
                {
                    AddEditModeDefineSymbol();
                }
            }
            else
            {
                if (GUILayout.Button("Disable Edit Mode"))
                {
                    RemoveEditModeDefineSymbol();
                }
            }
            if (GUILayout.Button("Create new level"))
            {
                CreateLevelWindow.CreateNewLevelWindow();
            }
            GUILayout.Space(10);

            if (levelsList == null)
                return;

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Width(position.width), GUILayout.Height(position.height - 30));
            GUILayout.BeginVertical(GUILayout.Height(levelsList.Levels.Count * 110));
            for (int i = 0; i < levelsList.Levels.Count; i++)
            {
                var level = levelsList.Levels[i];
                EditorGUI.DrawRect(new Rect(0, i * 110, position.width, 105), new Color(0.2f, 0.2f, 0.2f, 1));
                if (level.Banner != null)
                    DrawTexturePreview(new Rect(5, i * 110 + 5, 100, 90), level.Banner);
                if (allDefines.Contains("EditMode"))
                {
                    if (GUI.Button(new Rect(position.width - 60, i * 110, 50, 35), "Edit"))
                    {
                        EditLevel(level.Id, level.Portrait);
                        Close();
                    }
                }
                var color = GUI.color;
                GUI.color = Color.red;
                if (GUI.Button(new Rect(position.width - 60, i * 110 + 37, 50, 30), "X"))
                {
                    if (EditorUtility.DisplayDialog("Delete?", "Are you sure you want to delete this level?", "Yes", "No"))
                    {
                        var path = "Assets/RoomEscapeCreator/Resources/Data/" + level.ResourceName;
                        if (Directory.Exists(path))
                            Directory.Delete(path, true);
                        levelsList.Levels.RemoveAt(i);
                        UnityEditor.AssetDatabase.SaveAssets();
                        UnityEditor.AssetDatabase.Refresh();
                    }
                }
                GUI.color = color;
                if (GUI.Button(new Rect(position.width - 60, i * 110 + 70, 50, 35), "Export"))
                {
                    ExportAssetBundleWindow.ShowWindow(level.ResourceName);
                }
                EditorGUILayout.BeginVertical();
                GUILayout.BeginArea(new Rect(115, i * 110 + 5, position.width - 180, 100));
                EditorGUILayout.LabelField("Level: " + level.Id);
                level.Title = EditorGUILayout.TextField("Title: ", level.Title);
                level.ResourceName = EditorGUILayout.TextField("Name: ", level.ResourceName);
                level.Portrait = EditorGUILayout.Toggle("Portrait: ", level.Portrait);
                var spriteRect = new Rect(60, 30, 60, 60);
                level.Banner = (Sprite)EditorGUILayout.ObjectField(level.Banner, typeof(Sprite), false);
                if (GUILayout.Button(new GUIContent("Properties")))
                {
                    var path = "Data/" + level.ResourceName + "/" + level.ResourceName;
                    GameResource resource = Resources.Load<GameResource>(path);
                    Selection.activeObject = resource;
                }
                EditorGUILayout.EndVertical();
                GUILayout.EndArea();
                if (GUI.changed)
                {
                    EditorUtility.SetDirty(levelsList);
                    UnityEditor.AssetDatabase.SaveAssets();
                    UnityEditor.AssetDatabase.Refresh();
                }
            }
            GUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
        }

        private void EditLevel(long id, bool isLevelPortrait = false)
        {
            if (!Application.isPlaying)
            {
                UnityEditor.EditorPrefs.SetFloat("EditLevelEvent", 1);
                UnityEditor.EditorPrefs.SetFloat("EditLevel", id);
                UnityEditor.EditorPrefs.SetBool("EditPortrait", isLevelPortrait);
                EditorApplication.EnterPlaymode();
                return;
            }
            else
            {
                LevelManager.Instance.LoadLevel(1, id, "", true, isLevelPortrait: isLevelPortrait);
            }
        }

        private void DrawTexturePreview(Rect position, Sprite sprite)
        {
            Vector2 fullSize = new Vector2(sprite.texture.width, sprite.texture.height);
            Vector2 size = new Vector2(sprite.textureRect.width, sprite.textureRect.height);

            Rect coords = sprite.textureRect;
            coords.x /= fullSize.x;
            coords.width /= fullSize.x;
            coords.y /= fullSize.y;
            coords.height /= fullSize.y;

            Vector2 ratio;
            ratio.x = position.width / size.x;
            ratio.y = position.height / size.y;
            float minRatio = Mathf.Min(ratio.x, ratio.y);

            Vector2 center = position.center;
            position.width = size.x * minRatio;
            position.height = size.y * minRatio;
            position.center = center;

            GUI.DrawTextureWithTexCoords(position, sprite.texture, coords);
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
        private const string loaderScenePath = "Assets/RoomEscapeCreator/Scenes/Loader.unity";
        private const string mainScenePath = "Assets/RoomEscapeCreator/Scenes/Main.unity";
        [UnityEditor.Callbacks.DidReloadScripts]
        private static void OnScriptsReloaded()
        {
            bool foundLoader = false;
            bool foundMain = false;
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.path.Contains(loaderScenePath) && scene.enabled)
                    foundLoader = true;
                if (scene.path.Contains(mainScenePath) && scene.enabled)
                    foundMain = true;
            }

            if (!foundLoader || !foundMain)
            {
                var scenes = EditorBuildSettings.scenes.ToList();
                if (scenes.Exists(s => s.path.Contains(loaderScenePath)))
                    scenes.Find(s => s.path.Contains(loaderScenePath)).enabled = true;
                else
                    scenes.Insert(0, new EditorBuildSettingsScene { path = loaderScenePath, enabled = true });

                if (scenes.Exists(s => s.path.Contains(mainScenePath)))
                    scenes.Find(s => s.path.Contains(mainScenePath)).enabled = true;
                else
                    scenes.Insert(1, new EditorBuildSettingsScene { path = mainScenePath, enabled = true });

                int index = scenes.FindIndex(s => s.path.Contains(loaderScenePath));
                if (index != 0)
                {
                    var scene = scenes[index];
                    scenes.RemoveAt(index);
                    scenes.Insert(0, scene);
                }
                index = scenes.FindIndex(s => s.path.Contains(mainScenePath));
                if (index != 1)
                {
                    var scene = scenes[index];
                    scenes.RemoveAt(index);
                    scenes.Insert(1, scene);
                }
                EditorBuildSettings.scenes = scenes.ToArray();
                ManageLevelsWindow.ShowWindow();
            }
        }
    }

    /*if (string.IsNullOrEmpty(EditState))
    {
    #if UNITY_STANDALONE_WIN
        myButtonStyle.fontSize = 30;
        if (GUI.Button(new Rect(590, 10, 100, 60), new GUIContent("Import"), myButtonStyle))
        {
            WindowsApi.OpenDialog("json", (path) =>
            {
                var building = GetComponentInChildren<Building>();
                var data = JsonConvert.DeserializeObject<Building.BuildingData>(File.ReadAllText(path));

            });
        }

        if (GUI.Button(new Rect(710, 10, 200, 60), new GUIContent("Load AssetBundle"), myButtonStyle))
        {
            WindowsApi.OpenDialog("*", (path) =>
            {
                AssetsManager.Instance.LoadResource(path, 1);
            });
        }
    #endif
        if (GUI.Button(new Rect(930, 10, 200, 60), new GUIContent("Exit"), myButtonStyle))
        {
            Camera.main.clearFlags = CameraClearFlags.Nothing;
            EditMode = false;
            WindowManager.Instance.ShowWindow("MainMenu");
        }

    }*/
}
#endif