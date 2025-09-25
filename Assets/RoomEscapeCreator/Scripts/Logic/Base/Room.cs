using TweenLib;
using MoonSharp.Interpreter;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class Room : MonoBehaviour
    {
        public Image dim = null;
        public Image image = null;
        public Image overlayImage = null;
        public AspectRatioFitter aspectRatioFitter = null;
        public class RoomData
        {
            public string Id;
            public List<RoomObject.RoomObjectData> Objects = null;
            public JObject Data = null;
            public string LeftRoom;
            public string RightRoom;
            public string PreviousRoomName;
            public bool ChildRoom = false;
            public string Script = null;
            [NonSerialized]
            public string ScriptData = null;
        }
        private RoomData roomData = null;

        private Building _building;

        public Building building { get { return _building; } }

        private List<RoomObject> objects = new List<RoomObject>();
        internal Dictionary<string, RoomObject> objectsDic = new Dictionary<string, RoomObject>();

        public Transform container = null;
        public Transform contextMenuPositionContainer = null;

        public CanvasGroup canvasGroup = null;
        public CanvasGroup darkOverlayCanvasGroup = null;
        public GameButton prevRoomButton = null;
        public GameButton leftRoomButton = null;
        public GameButton rightRoomButton = null;

        public bool isActive = false;

        [HideInInspector] public string PreviousRoomName = "";
        [HideInInspector] public string LeftRoomName = "";
        [HideInInspector] public string RightRoomName = "";

        [HideInInspector] internal bool CombineRoom = false;
        [HideInInspector] internal string CombineRoomInitializer = "";

        private Tweener<float, float> zoomTweener = null;
        private Tweener<float, float> fadeTweener = null;

        public EmptyEventTrigger Clickable = null;

        public event Action onLoaded = null;

        private Script script = null;

        private float defaultAspectRatio = 0;

        private bool isDestroyed = false;

        private static Dictionary<Script, Room> roomScripts = new Dictionary<Script, Room>();

        private Vector2 screenSize = Vector2.zero;
        void Awake()
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            darkOverlayCanvasGroup.alpha = 1;
            _building = GetComponentInParent<Building>();

#if EditMode && UNITY_EDITOR
            Clickable.OnRightClicked += OnRightClicked;
#endif

            screenSize = new Vector2(Screen.width, Screen.height);
        }
        void Start()
        {
            image.transform.localPosition = Vector3.zero;

            prevRoomButton.OnClicked += () =>
            {
                building.ActiveRoom(PreviousRoomName);
            };
            leftRoomButton.OnClicked += () =>
            {
                building.ActiveRoom(LeftRoomName);
            };
            rightRoomButton.OnClicked += () =>
            {
                building.ActiveRoom(RightRoomName);
            };
            if (!string.IsNullOrWhiteSpace(roomData.PreviousRoomName))
            {
                PreviousRoomName = roomData.PreviousRoomName;
                prevRoomButton.gameObject.SetActive(true);
            }
            else
            {
                prevRoomButton.gameObject.SetActive(false);
            }
            if (!string.IsNullOrWhiteSpace(roomData.LeftRoom))
            {
                LeftRoomName = roomData.LeftRoom;
                leftRoomButton.gameObject.SetActive(true);
            }
            else
            {
                leftRoomButton.gameObject.SetActive(false);
            }
            if (!string.IsNullOrWhiteSpace(roomData.RightRoom))
            {
                RightRoomName = roomData.RightRoom;
                rightRoomButton.gameObject.SetActive(true);
            }
            else
            {
                rightRoomButton.gameObject.SetActive(false);
            }

            var rectTransform = GetComponent<RectTransform>();
            var parentRectTransform = transform.parent.GetComponent<RectTransform>();
            var size = parentRectTransform.rect.size;
            var s = 1 / (rectTransform.sizeDelta.x / size.x);
            s = Math.Min(s, 1);
            rectTransform.localScale = new Vector3(s, s, s);
        }

        private void OnDestroy()
        {
            isDestroyed = true;
            try
            {
                _building.RemoveRoom(this);
            }
            catch (Exception ex)
            {

            }
            if (script != null)
                roomScripts.Remove(script);
        }

        public async void Remove()
        {
            var obj = building.GetObject(CombineRoomInitializer);
            if (obj == null)
                obj = building.inventory.GetObject(CombineRoomInitializer);
            if (obj != null)
            {
                Destroy(obj.gameObject);
            }
            building.rooms.Remove(this);
        }

        public virtual void Init(RoomData data)
        {
            roomData = data;
            name = data.Id;

            defaultAspectRatio = aspectRatioFitter.aspectRatio;
            dim.gameObject.SetActive(data.ChildRoom
#if EditMode
                && !building.EditMode
#endif
            );
            if (data.ChildRoom
#if EditMode
                && !building.EditMode
#endif
            )
            {
                darkOverlayCanvasGroup.alpha = 0;
                aspectRatioFitter.aspectRatio = 1;
            }

            if (roomData.Data["bgPath"] != null)
            {
                string path = roomData.Data.Value<string>("bgPath");
                image.sprite = AssetsManager.Instance.GetSprite(building.resource, path);
            }

            _building.AddRoom(this);
        }

        public void OnLoaded()
        {
            for (int i = 0; i < objects.Count; i++)
            {
                var obj = objects[i];
                if (objectsDic.ContainsKey(obj.Id))
                {
                    Debug.LogError("Object id is duplicate : " + obj.Id);
                    return;
                }
                objectsDic.Add(obj.Id, obj);
            }

            if (roomData.ScriptData != null)
            {
                script = Building.CreateScript();

                var objs = GetObjects();
                for (int j = 0; j < objs.Count; j++)
                {
                    var obj = objs[j];
                    Building.SetScriptObject(script, script.Globals, obj);
                }

                var inventoryProxy = new InventoryProxy(script, building.inventory);
                DynValue pObj = UserData.Create(inventoryProxy);
                script.Globals.Set("Inventory", pObj);
                var uiProxy = new UIProxy(script);
                DynValue uiObj = UserData.Create(uiProxy);
                script.Globals.Set("UI", uiObj);
                script.Globals["CreateObject"] = (Func<Script, string, string, float, float, float, RoomObjectProxy>)CreateObject;
                script.Globals["ActiveRoom"] = (Func<Script, string, bool>)ActiveRoom;
                script.Globals["Invoke"] = (Action<Script, string, float>)Invoke;
                script.Globals["GetObject"] = (Func<Script, string, RoomObjectProxy>)GetObject;
                script.Globals["GetRoom"] = (Func<Script, string, DynValue>)GetRoom;
                script.Globals["SetBackground"] = (Action<Script, string>)SetBackground;
                script.Globals["rgba"] = (Func<Script, int, int, int, int, Color>)Rgba;
                script.Globals["print"] = (Action<Script, string>)Print;
                script.Globals["PlaySound"] = (Action<Script, string>)PlaySound;
                script.Globals["PlaySoundDelayed"] = (Action<Script, string, float>)PlaySoundDelayed;

                DynValue function = script.Globals.Get("Blue");

                script.DoString(roomData.ScriptData);
                roomScripts.Add(script, this);
            }

            if (script != null
#if EditMode
                && !building.EditMode
#endif
                )
            {
                DynValue function = script.Globals.Get("Loaded");
                script.Call(function);
            }

            onLoaded?.Invoke();
        }
        private static RoomObjectProxy CreateObject(Script script, string type, string name, float x, float y, float z)
        {
            if (roomScripts.TryGetValue(script, out Room room))
            {
                if (room.objectsDic.ContainsKey(name))
                {
#if EditMode
                    UIManager.Instance.ShowMessage("Object Name must be unique");
#endif
                    return null;
                }
                var obj = room.CreateObject(type, name, new Vector3(x, y, z));
                return Building.SetScriptObject(script, script.Globals, obj);
            }
            return null;
        }
        private static bool ActiveRoom(Script script, string roomName)
        {
            if (roomScripts.TryGetValue(script, out Room room))
            {
                room.building.ActiveRoom(roomName);
                return true;
            }
            return false;
        }

        private static RoomObjectProxy GetObject(Script script, string name)
        {
            if (roomScripts.TryGetValue(script, out Room room))
            {
                var value = script.Globals.Get(name);
                return value.ToObject<RoomObjectProxy>();
            }
            return null;
        }
        private static DynValue GetRoom(Script script, string name)
        {
            if (roomScripts.TryGetValue(script, out Room room))
            {
                var value = room.building.script.Globals.Get(name);
                return value;
            }
            return null;
        }
        private static void SetBackground(Script script, string imagePath)
        {
            if (roomScripts.TryGetValue(script, out Room room))
            {
                room.overlayImage.DOKill();
                room.overlayImage.sprite = AssetsManager.Instance.GetSprite(room.building.resource, imagePath);
                var canvasGroup = room.overlayImage.GetComponent<CanvasGroup>();
                room.overlayImage.gameObject.SetActive(true);
                canvasGroup.alpha = 0;
                canvasGroup.DOFade(1, 0.3f).OnComplete(() =>
                {
                    if (room.isDestroyed)
                        return;
                    canvasGroup.alpha = 0;
                    room.overlayImage.gameObject.SetActive(false);
                    room.image.sprite = room.overlayImage.sprite;
                });
            }
        }
        private static void Print(Script script, string text)
        {
            Debug.Log(text);
        }

        private static void PlaySound(Script script, string id)
        {
            PlaySoundDelayed(script, id, 0);
        }
        private static void PlaySoundDelayed(Script script, string id, float delay)
        {
            if (roomScripts.TryGetValue(script, out Room room))
            {
                var sound = room.building.resource.GetSound(id);
                if (sound != null)
                    AudioManager.Instance.PlaySound(sound, delay);
                else
                    AudioManager.Instance.PlaySound(id, delay);
            }
        }

        private static async void Invoke(Script script, string function, float time)
        {
            await Task.Delay((int)(time * 1000));
            DynValue func = script.Globals.Get(function);
            script.Call(func);
        }
        public async void InvokeInRoom(string function, float time)
        {
            await Task.Delay((int)(time * 1000));
            DynValue func = script.Globals.Get(function);
            script.Call(func);
        }
        private static Color Rgba(Script script, int r, int g, int b, int a)
        {
            return new Color((float)r / 255, (float)g / 255, (float)b / 255, (float)a / 255);
        }

        public void AddObject(RoomObject obj)
        {
            objects.Add(obj);
        }

        public void RemoveObject(RoomObject obj)
        {
            objects.Remove(obj);
        }

        public RoomObject GetObject(string id)
        {
            if (objectsDic.TryGetValue(id, out RoomObject obj))
                return obj;
            return null;
        }
        public List<RoomObject> GetObjects()
        {
            return objects;
        }

        public void ClearBuilding()
        {
            _building = null;
        }

        public async Task Show()
        {
            if (!roomData.ChildRoom
#if EditMode
                || building.EditMode
#endif
                )
            {
                if (canvasGroup.alpha == 1)
                    return;
                if (zoomTweener != null)
                    zoomTweener.Kill();
                if (fadeTweener != null)
                    fadeTweener.Kill();
                var rectTransform = container.GetComponent<RectTransform>();
                rectTransform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                zoomTweener = rectTransform.DOScale(1f, 0.2f).SetEase(TweenEasing.OutCubic).OnComplete(() =>
                {
                    zoomTweener = null;
                });
                fadeTweener = DoTween.To(() => darkOverlayCanvasGroup.alpha, (float alpha) => darkOverlayCanvasGroup.alpha = alpha, 0, 0.2f).OnComplete(() =>
                {
                    fadeTweener = null;
                });
                canvasGroup.alpha = 1;
                await Task.Delay(200);
            }
            else
            {
                canvasGroup.DOFade(1, 0.2f).SetEase(TweenEasing.OutCubic);
                await Task.Delay(200);
            }
        }
        public async Task Hide()
        {
            if (!roomData.ChildRoom
#if EditMode
                || building.EditMode
#endif
                )
            {
                if (canvasGroup.alpha == 0)
                    return;
                if (zoomTweener != null)
                    zoomTweener.Kill();
                if (fadeTweener != null)
                    fadeTweener.Kill();
                fadeTweener = DoTween.To(() => darkOverlayCanvasGroup.alpha, (float alpha) => darkOverlayCanvasGroup.alpha = alpha, 1, 0.4f).SetDelay(0.2f).OnComplete(() =>
                {
                    fadeTweener = null;
                    canvasGroup.alpha = 0;
                });
                var rectTransform = container.GetComponent<RectTransform>();
                zoomTweener = rectTransform.DOScale(1.1f, 0.6f).SetEase(TweenEasing.InCubic).OnComplete(() =>
                {
                    zoomTweener = null;
                });
                await Task.Delay(700);
            }
            else
            {
                canvasGroup.DOFade(0, 0.2f).SetEase(TweenEasing.OutCubic);
                await Task.Delay(200);
            }

            if (isDestroyed)
                return;

            if (CombineRoom)
            {
                var selectedObject = building.inventory.GetSelectedObject();
                if (selectedObject != null)
                {
                    if (selectedObject.name == CombineRoomInitializer)
                    {
                        building.inventory.DeselectAllSlots();
                    }
                }
            }
        }
        public void SetActive(bool value)
        {
            if (isActive != value)
            {
                isActive = value;
                canvasGroup.interactable = value;
                canvasGroup.blocksRaycasts = value;
            }
        }

        public RoomObject CreateObject(string type, string name, Vector3 position)
        {
            var objectData = new RoomObject.RoomObjectData()
            {
                Type = type,
                Id = name,
                Position = position,
                Data = JObject.FromObject(new { }),
            };
            var newObject = RoomObjectBuilder.Instance.CreateObject(this, objectData);
            GetData().Objects.Add(objectData);
            objectsDic.Add(name, newObject);
            return newObject;
        }

        public RoomData GetData()
        {
            return roomData;
        }

        private void Update()
        {
            if (screenSize.x != Screen.width || screenSize.y != Screen.height)
            {
                if (building.activeRoom == this)
                {
                    screenSize = new Vector2(Screen.width, Screen.height);
                    building.Quit();
                }
            }
        }
#if UNITY_EDITOR && EditMode
        public void OnRightClicked()
        {
            if (building.EditMode)
            {
                var menuItems = new List<string>();
                menuItems.Add("Add Room");
                if (GetObjects().Count > 0)
                    menuItems.Add("Clear Objects");
                else
                {
                    if (building.rooms.Count > 1)
                        menuItems.Add("Remove Room");
                }
                if (building.rooms.Count > 1)
                {
                    menuItems.Add("Set Left Room");
                    menuItems.Add("Set Right Room");
                    menuItems.Add("Set Previous Room");
                }
                menuItems.Add("New Object");
                menuItems.Add("Toggle Child Mode");
                menuItems.Add("Set Background");
                if (string.IsNullOrWhiteSpace(GetData().Script))
                    menuItems.Add("Bind Script");
                menuItems.Add("Manage Scripts");

                EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, menuItems, (group, action) =>
                {
                    if (action.Equals("Add Room"))
                    {
                        var roomData = new RoomData()
                        {
                            Id = "Room_" + Time.time.ToString().Replace(".", "_"),
                            Objects = new List<RoomObject.RoomObjectData>(),
                            Data = JObject.FromObject(new
                            {
                                bgPath = ""
                            })
                        };
                        BuildingBuilder.Instance.RoomBuilder.CreateRoom(building, roomData);
                        building.GetBuildingData().Rooms.Add(roomData);
                        BuildingBuilder.Instance.SaveBuilding();
                        BuildingBuilder.Instance.Reload(() =>
                        {
                            var building = FindObjectOfType<Building>();
                            building.ActiveRoom(roomData.Id);
                        });
                    }
                    else if (action.Equals("Remove Room"))
                    {
                        if (GetObjects().Count <= 0)
                        {
                            var index = building.GetBuildingData().Rooms.FindIndex(r => r.Id == name);
                            if (index >= 0)
                                building.GetBuildingData().Rooms.RemoveAt(index);
                            Destroy(gameObject);
                        }
                    }
                    else if (action.Equals("Clear Objects"))
                    {
                        var objs = GetObjects();
                        foreach (var obj in objs)
                        {
                            Destroy(obj.gameObject);
                        }
                    }
                    else if (action.Equals("Set Left Room") ||
                             action.Equals("Set Right Room") ||
                             action.Equals("Set Previous Room"))
                    {
                        var rooms = building.rooms.Select(r => r.name).ToList();
                        rooms.Insert(0, "None");
                        EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, rooms, (group, selectedRoom) =>
                        {
                            if (selectedRoom == "None")
                                selectedRoom = null;
                            if (action.Equals("Set Left Room"))
                            {
                                roomData.LeftRoom = selectedRoom;
                                LeftRoomName = selectedRoom;
                            }
                            else if (action.Equals("Set Right Room"))
                            {
                                roomData.RightRoom = selectedRoom;
                                RightRoomName = selectedRoom;
                            }
                            else if (action.Equals("Set Previous Room"))
                            {
                                roomData.PreviousRoomName = selectedRoom;
                                PreviousRoomName = selectedRoom;
                            }
                            Start();
                        });

                    }
                    else if (action.Equals("New Object"))
                    {
                        var objectTypes = RoomObjectBuilder.Instance.Objects.Select(o => o.Type).ToList();
                        EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, objectTypes, async (group, selectedType) =>
                        {
                            var newObject = CreateObject(selectedType, "Object_" + Time.time.ToString().Replace(".", "_"), Vector3.zero);
                            BuildingBuilder.Instance.RefreshEditMode();
                            await Task.Delay(100);
                            BuildingBuilder.Instance.SelectObject(newObject);
                        });
                    }
                    else if (action.Equals("Toggle Child Mode"))
                    {
                        roomData.ChildRoom = !roomData.ChildRoom;
                        dim.gameObject.SetActive(roomData.ChildRoom);
                        if (!roomData.ChildRoom)
                            aspectRatioFitter.aspectRatio = defaultAspectRatio;
                        else
                            aspectRatioFitter.aspectRatio = 1;
                    }
                    else if (action.Equals("Set Background"))
                    {
                        var resources = building.resource.atlases.Select(a => a.name).ToList();
                        EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, resources, (selectedResource, selectedAtlas) =>
                        {
                            var atlas = building.resource.atlases.FirstOrDefault(a => a.name == selectedAtlas);
                            Sprite[] sprites = new Sprite[atlas.spriteCount];
                            atlas.GetSprites(sprites);
                            var spritesDic = sprites.ToDictionary(s => s.name.Substring(0, s.name.Length - "(Clone)".Length), s => s);
                            EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, spritesDic.Keys.ToList(), (group, selectedSprite) =>
                            {
                                var sprite = spritesDic[selectedSprite];
                                var path = $"{selectedResource}:{selectedAtlas}/{selectedSprite}";
                                //if (selectedResource == building.resource.ResourceName)
                                path = $"{selectedAtlas}/{selectedSprite}";

                                image.sprite = sprite;
                                GetData().Data["bgPath"] = path;
                            });
                        });
                    }
                    else if (action.Equals("Bind Script"))
                    {
                        var path = UnityEditor.AssetDatabase.GetAssetPath(building.resource);
                        path = Path.GetDirectoryName(path);
                        path = path + "/" + roomData.Id + ".txt";
                        File.WriteAllText(path, "function Loaded()\nend");
                        roomData.Script = roomData.Id;

                        UnityEditor.AssetDatabase.Refresh();
                        var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                        building.resource.scripts.Add(asset);
                        UnityEditor.EditorUtility.SetDirty(building.resource);
                        UnityEditor.EditorUtility.SetDirty(asset);
                        UnityEditor.AssetDatabase.SaveAssets();
                        UnityEditor.AssetDatabase.Refresh();

                        BuildingBuilder.Instance.SaveBuilding();
                    }
                    else if (action.Equals("Manage Scripts"))
                    {
                        var scriptNames = building.resource.scripts.Select(s => s.name).ToList();
                        EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, scriptNames, async (group, selectedScript) =>
                        {
                            var selectedFile = building.resource.scripts.FirstOrDefault(s => s.name == selectedScript);
                            if (selectedFile != null)
                            {
                                var path = UnityEditor.AssetDatabase.GetAssetPath(selectedFile);

                                var options = new List<string>() { "Edit" };
                                if (selectedScript != "Script")
                                    options.Add("Remove");
                                EditorModeMenuManager.Instance.ShowMenu(contextMenuPositionContainer.position, options, async (group, selectedAction) =>
                                {
                                    if (selectedAction.Equals("Edit"))
                                    {
                                        //EditorUtility.RevealInFinder(path);
                                        path = path.Replace(@"/", @"\");   // explorer doesn't like front slashes
                                        try
                                        {
                                            System.Diagnostics.Process.Start("notepad++.exe", path);
                                        }
                                        catch (Exception ex)
                                        {
                                            System.Diagnostics.Process.Start("notepad.exe", path);
                                        }
                                    }
                                    else if (selectedAction.Equals("Remove"))
                                    {
                                        building.resource.scripts.Remove(selectedFile);
                                        UnityEditor.EditorUtility.SetDirty(building.resource);
                                        UnityEditor.AssetDatabase.DeleteAsset(path);
                                        UnityEditor.AssetDatabase.SaveAssets();
                                        building.rooms.ForEach(r =>
                                        {
                                            if (r.roomData.Script == selectedScript)
                                            {
                                                r.roomData.Script = null;
                                            }
                                        });
                                        BuildingBuilder.Instance.SaveBuilding();
                                    }
                                });
                            }
                        });
                    }
                });
            }
        }
#endif
    }
}