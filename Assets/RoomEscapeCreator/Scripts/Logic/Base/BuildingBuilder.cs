using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using System.IO;
using System.Threading.Tasks;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace RoomScape
{
    public class BuildingBuilder : MonoBehaviour
    {
        public static BuildingBuilder Instance = null;

        public Building BuildingPrefab_Landscape = null;
        public Building BuildingPrefab_Portrait = null;

        public RoomBuilder RoomBuilder = null;

        public ObjectEditor ObjectEditorPrefab = null;

        private bool reloadRequested = false;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
        }


        public Building CreateBuilding(long eventId, long levelId, string resourcePath, bool editMode = false, bool isLevelPortrait = false)
        {
            var building = FindObjectOfType<Building>();
            if (building != null)
            {
                Destroy(building.gameObject);
            }
            var resource = AssetsManager.Instance.GetResourceFromPath(resourcePath, out var relativePath);
            Building.BuildingData buildingData = resource.GetBuilding();
            if (buildingData == null)
                return null;

            var script = AssetsManager.Instance.GetScript(resource, buildingData.Script);
            if (script != null)
                buildingData.ScriptData = script.text;

            bool usePortrait = Screen.width < Screen.height;

            building = Instantiate(usePortrait ? BuildingPrefab_Portrait : BuildingPrefab_Landscape, transform);
#if EditMode
            building.EditMode = editMode;
#endif
            building.Init(eventId, levelId, buildingData, resource, isLevelPortrait);
            for (int j = 0; j < buildingData.Rooms.Count; j++)
            {
                var roomData = buildingData.Rooms[j];
                RoomBuilder.CreateRoom(building, roomData);
            }
            building.OnSuccess += (long eventId, long levelId) =>
            {
                Destroy(building.gameObject);
#if EditMode && UNITY_EDITOR
                EditState = "";
                roomEditMode = false;
                ClearEditMode();
#endif
            };
            building.OnFailed += (long eventId, long levelId) =>
            {
                Destroy(building.gameObject);
#if EditMode && UNITY_EDITOR
                EditState = "";
                roomEditMode = false;
                ClearEditMode();
#endif
            };
            building.OnLoaded();
            return building;
        }

#if EditMode && UNITY_EDITOR
        public bool EditMode = false;
        public const float Design_Width = 1280.0f;
        public const float Design_Height = 720.0f;
        public string EditState = "";
        private bool roomEditMode = false;
        private bool roomShowProperties = false;
        private bool wasInEditMode = false;
        private int selectedAction = 0;
        private List<string> Actions = new List<string> { "", "ShowObject", "HideObject", "GotoRoom" };
        [HideInInspector] public RoomObject SelectedObject = null;
        private Vector2 roomsScrollPos = Vector2.zero;
        private Vector2 objectsScrollPos = Vector2.zero;
        public Vector2 actionObjectScrollPos = Vector2.zero;
        public Vector2 actionRoomScrollPos = Vector2.zero;
        private bool renamingRoom = false;
        private string renameRoom = "";
        private Vector2 levelsScrollPos = Vector2.zero;
        private static bool wasEditMode = false;

        private void OnGUI()
        {
            if (!EditMode && !WindowManager.Instance.IsWindowOnTop("MainMenu"))
                return;
            //Calculate change aspects
            float DesignWidth = Design_Width;
            float DesignHeight = Design_Height;
            //Calculate change aspects
            bool usePortrait = Screen.width < Screen.height;
            if (usePortrait)
            {
                float temp = DesignWidth;
                DesignWidth = DesignHeight;
                DesignHeight = temp;
            }
            float resX = (float)(Screen.width) / DesignWidth;
            float resY = (float)(Screen.height) / DesignHeight;
            //Set matrix
            GUI.matrix = Matrix4x4.TRS(new Vector3(0, 0, 0), Quaternion.identity, new Vector3(resX, resY, 1));

            GUIStyle myButtonStyle = new GUIStyle(GUI.skin.button);
            myButtonStyle.normal.textColor = Color.green;

            if (EditMode)
            {
                Camera.main.clearFlags = CameraClearFlags.SolidColor;

                var building_ = FindObjectOfType<Building>();
                if (building_ == null)
                {
                    if (WindowManager.Instance.IsWindowOnTop(nameof(LevelLoaderMenu)))
                        return;
                    EditMode = false;
                    EditState = "";
                    SelectedObject = null;
                    return;
                }
                if (!EditState.Equals("EditMode"))
                {
                    if (usePortrait && !renamingRoom)
                    {
                        if (GUI.Button(new Rect(10, DesignHeight - 110, 150, 40), new GUIContent("Save"), myButtonStyle))
                        {
                            SaveBuilding();
                        }
                    }
                    if (!renamingRoom)
                    {
                        Rect renameRect = new Rect(150, DesignHeight - 70, 250, 40);
                        if (usePortrait)
                            renameRect = new Rect(10, DesignHeight - 155, 150, 40);
                        if (GUI.Button(renameRect, new GUIContent("Rename Room")))
                        {
                            var building = GetComponentInChildren<Building>();
                            renameRoom = building.activeRoom.name;
                            renamingRoom = true;
                        }
                    }
                    else
                    {
                        Rect renameRect = new Rect(150, DesignHeight - 70, 250, 40);
                        if (usePortrait)
                            renameRect = new Rect(10, DesignHeight - 155, 150, 40);
                        renameRoom = GUI.TextField(renameRect, renameRoom);
                        Rect changeRect = new Rect(420, DesignHeight - 70, 150, 40);
                        if (usePortrait)
                            changeRect = new Rect(10, DesignHeight - 110, 150, 40);
                        if (GUI.Button(changeRect, new GUIContent("Change"), myButtonStyle))
                        {
                            var building = GetComponentInChildren<Building>();
                            if (!building.rooms.Exists(room => room.name == renameRoom))
                            {
                                var lastName = building.activeRoom.name;
                                building.activeRoom.name = renameRoom;
                                building.activeRoom.GetData().Id = renameRoom;
                                if (!string.IsNullOrWhiteSpace(building.activeRoom.GetData().Script))
                                {
                                    var selectedFile = building.resource.scripts.FirstOrDefault(s => s.name == building.activeRoom.GetData().Script);
                                    if (selectedFile != null)
                                    {
                                        selectedFile.name = renameRoom;
#if UNITY_EDITOR
                                        var path = UnityEditor.AssetDatabase.GetAssetPath(selectedFile);
                                        UnityEditor.AssetDatabase.RenameAsset(path, renameRoom);
                                        UnityEditor.EditorUtility.SetDirty(selectedFile);
                                        UnityEditor.AssetDatabase.Refresh();
#endif
                                        building.activeRoom.GetData().Script = renameRoom;
                                    }
                                }

                                var objects = building.rooms.SelectMany(r => r.GetObjects()).ToList();
                                objects.ForEach(obj =>
                                {
                                    if (obj is ClickableObject)
                                    {
                                        var cObj = obj as ClickableObject;
                                        if (cObj != null)
                                        {
                                            if (cObj.GetDataProperty<string>("roomName") == lastName)
                                            {
                                                cObj.SetDataProperty("roomName", renameRoom);
                                            }
                                        }
                                    }
                                });
                                renamingRoom = false;
                                SaveBuilding();
                            }
                            else
                            {
                                UIManager.Instance.ShowMessage("Room name must be unique");
                            }
                        }
                    }
                    if (roomEditMode)
                    {
                        Rect roomsRect = new Rect(DesignWidth - 150, 0, 150, DesignHeight);
                        if (usePortrait)
                            roomsRect = new Rect(170, DesignHeight - 160, 150, 160);
                        GUILayout.BeginArea(roomsRect);
                        if (!usePortrait)
                        {
                            GUILayout.BeginVertical();
                            if (GUILayout.Button(new GUIContent("Save"), myButtonStyle, GUILayout.Width(140), GUILayout.Height(40)))
                            {
                                SaveBuilding();
                            }
                            GUILayout.EndVertical();
                        }
                        var rooms = GetComponentsInChildren<Room>().ToList();
                        var building = GetComponentInChildren<Building>();
                        building.EditMode = true;
                        var objects = building.activeRoom.GetObjects();
                        if (!wasInEditMode)
                        {
                            renamingRoom = false;
                            wasInEditMode = true;
                            foreach (var room in rooms)
                            {
                                foreach (var obj in room.GetObjects())
                                {
                                    var objTransform = obj.GetComponent<RectTransform>();

                                    var editor = Instantiate(ObjectEditorPrefab, obj.room.container);
                                    editor.objectTransform = objTransform;
                                    editor.roomObject = obj;
                                    editor.thisTransform.position = objTransform.position;
                                    editor.thisTransform.sizeDelta = objTransform.sizeDelta;
                                    editor.thisTransform.eulerAngles = objTransform.eulerAngles;
                                    editor.roomObject.editor = editor;
                                    editor.EditMode = false;
                                }
                            }
                            SelectedObject = null;
                        }

                        GUILayout.BeginVertical();

                        EditorGUILayout.LabelField("Rooms: ");
                        roomsScrollPos = GUILayout.BeginScrollView(roomsScrollPos, GUILayout.Width(150), GUILayout.Height(usePortrait ? 130 : 250));
                        GUILayout.BeginVertical();
                        for (int i = 0; i < building.rooms.Count; i++)
                        {
                            var obj = building.rooms[i];
                            if (GUILayout.Button(obj.name, GUILayout.Width(125), GUILayout.Height(50)))
                            {
                                for (int j = 0; j < objects.Count; j++)
                                    objects[j].editor.EditMode = false;
                                SelectedObject = null;

                                building.ActiveRoom(obj);
                            }
                        }
                        GUILayout.EndVertical();
                        GUILayout.EndScrollView();
                        GUILayout.EndVertical();

                        if (usePortrait)
                        {
                            GUILayout.EndArea();
                            GUILayout.BeginArea(new Rect(320, DesignHeight - 160, 150, 160));
                        }
                        GUILayout.BeginVertical();
                        EditorGUILayout.LabelField("Objects: ");
                        objectsScrollPos = GUILayout.BeginScrollView(objectsScrollPos, GUILayout.Width(150), GUILayout.Height(usePortrait ? 130 : 250));
                        GUILayout.BeginVertical();
                        if (GUILayout.Button("None", GUILayout.Width(125), GUILayout.Height(50)))
                        {
                            for (int j = 0; j < objects.Count; j++)
                                objects[j].editor.EditMode = false;
                            SelectedObject = null;
                        }
                        for (int i = 0; i < objects.Count; i++)
                        {
                            var obj = objects[i];
                            if (GUILayout.Button(obj.name, GUILayout.Width(125), GUILayout.Height(50)))
                            {
                                SelectObject(obj);
                            }
                        }
                        GUILayout.EndVertical();
                        GUILayout.EndScrollView();

                        GUILayout.EndVertical();
                        GUILayout.EndArea();
                    }
                    else
                    {
                        if (wasInEditMode)
                        {
                            //ClearEditMode();
#if UNITY_EDITOR
                            EditorApplication.isPlaying = false;
#endif
                        }
                    }
                }
            }
        }

        public void SaveBuilding()
        {
            renamingRoom = false;

            var building = GetComponentInChildren<Building>();
            var objects = building.activeRoom.GetObjects();
            for (int j = 0; j < objects.Count; j++)
                objects[j].editor.EditMode = false;
            SelectedObject = null;

            JsonSerializerSettings settings = new JsonSerializerSettings()
            {
                Formatting = Formatting.None,
                //DefaultValueHandling = DefaultValueHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                ObjectCreationHandling = ObjectCreationHandling.Replace,
                PreserveReferencesHandling = PreserveReferencesHandling.None,
                ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
            };
            //building.RefreshAllPositions();
            var fileData = JsonConvert.SerializeObject(building.GetBuildingData(), settings);

#if UNITY_EDITOR
            var asset = building.resource.GetBuildingTextAsset();
            if (asset != null)
            {
                string filePath = AssetDatabase.GetAssetPath(asset);
                File.WriteAllText(filePath, fileData);
                EditorUtility.SetDirty(asset);
                AssetDatabase.Refresh();
            }
#else

#if UNITY_STANDALONE_WIN
                        WindowsApi.SaveDialog("json", (path) =>
                        {
                            File.WriteAllText(path, fileData);
                        });
#endif

#endif
        }

        public void SelectObject(RoomObject obj)
        {
            if (obj.editor == null)
            {
                var objTransform = obj.GetComponent<RectTransform>();

                var editor = Instantiate(ObjectEditorPrefab, obj.room.container);
                editor.objectTransform = objTransform;
                editor.roomObject = obj;
                editor.thisTransform.position = objTransform.position;
                editor.thisTransform.sizeDelta = objTransform.sizeDelta;
                editor.thisTransform.eulerAngles = objTransform.eulerAngles;
                editor.roomObject.editor = editor;
                editor.EditMode = false;
            }

            var building = GetComponentInChildren<Building>();
            var objects = building.activeRoom.GetObjects();
            for (int j = 0; j < objects.Count; j++)
            {
                if (objects[j].editor != null)
                    objects[j].editor.EditMode = false;
            }
            if (obj.editor != null)
                obj.editor.EditMode = true;
            SelectedObject = obj;
            selectedAction = 0;
        }

        public void GotoLevelEditMode(long eventId, long levelId, bool isLevelPortrait = false)
        {
            EditMode = true;
            roomEditMode = true;
            LevelManager.Instance.LoadLevel(eventId, levelId, "", true, isLevelPortrait);
            EditState = "BuildingEdit";
        }

        private async void ClearEditMode()
        {
            var building = FindObjectOfType<Building>();
            if (building != null)
            {
                Destroy(building.gameObject);
            }
            EditState = "";
            roomEditMode = false;
            wasInEditMode = false;
            /*var building = GetComponentInChildren<Building>();
            var objects = building.activeRoom.GetObjects();
            for (int j = 0; j < objects.Count; j++)
                objects[j].editor.EditMode = false;
            SelectedObject = null;
            await Task.Delay(100);

            renamingRoom = false;
            wasInEditMode = false;
            var editors = GetComponentsInChildren<ObjectEditor>().ToList();
            foreach (var obj in editors)
            {
                DestroyImmediate(obj.gameObject);
            }

            building.EditMode = false;
            */
        }

        public void RefreshEditMode()
        {
        }

        public async void Reload(Action reloaded = null)
        {
            EditState = "";
            roomEditMode = false;
            roomShowProperties = false;
            wasInEditMode = false;
            selectedAction = 0;
            SelectedObject = null;
            renamingRoom = false;
            renameRoom = "";
            reloadRequested = true;
            var building = GetComponentInChildren<Building>();
            building.Quit();
            await Task.Delay(100);
            GotoLevelEditMode(building.EventId, building.LevelId, building.portrait);
            reloaded?.Invoke();
        }

        public void CloseRequested()
        {
#if EditMode && UNITY_EDITOR
            if (EditMode)
            {
                if (!reloadRequested)
                    UnityEditor.EditorApplication.isPlaying = false;
                reloadRequested = false;
            }
#endif
        }

#if UNITY_EDITOR
        public static async void CheckEditing()
        {
            if (Application.isPlaying && UnityEditor.EditorPrefs.HasKey("EditLevel"))
            {
                while (WindowManager.Instance == null)
                    await Task.Delay(10);
                long eventId = (long)UnityEditor.EditorPrefs.GetFloat("EditLevelEvent");
                long levelId = (long)UnityEditor.EditorPrefs.GetFloat("EditLevel");
                bool portrait = UnityEditor.EditorPrefs.GetBool("EditPortrait");
                UnityEditor.EditorPrefs.DeleteKey("EditLevelEvent");
                UnityEditor.EditorPrefs.DeleteKey("EditLevel");
                UnityEditor.EditorPrefs.DeleteKey("EditPortrait");
                BuildingBuilder.Instance.GotoLevelEditMode(eventId, levelId, portrait);
                wasEditMode = true;
            }
        }
        private void OnApplicationQuit()
        {
            if (UnityEditor.EditorPrefs.HasKey("EditLevel"))
            {
                UnityEditor.EditorPrefs.DeleteKey("EditLevelEvent");
                UnityEditor.EditorPrefs.DeleteKey("EditLevel");
                UnityEditor.EditorPrefs.DeleteKey("EditPortrait");
            }
            if (wasEditMode)
                ManageLevelsWindow.ShowWindow();
            wasEditMode = false;
        }
#endif

        /*public static T[] GetAllInstances<T>() where T : ScriptableObject
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);  //FindAssets uses tags check documentation for more info
            T[] a = new T[guids.Length];
            for (int i = 0; i < guids.Length; i++)         //probably could get optimized 
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                a[i] = AssetDatabase.LoadAssetAtPath<T>(path);
            }

            return a;

        }*/

#endif

    }
}