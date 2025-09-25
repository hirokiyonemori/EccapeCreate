using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RoomScape
{
    public class ObjectEditor : MonoBehaviour
    {
        public RectTransform thisTransform = null;
        public RectTransform objectTransform = null;
        public RoomObject roomObject = null;
        public CanvasGroup canvasGroup = null;
        public RTLTMPro.RTLTextMeshPro DetailText = null;
        public TMPro.TMP_InputField NameText = null;
        public EmptyEventTrigger clickable = null;
#if EditMode
        private List<ObjectResizeHandler> handlers = null;
        private Vector2 dragStartPos = Vector2.zero;
        public bool _EditMode = false;
        public bool EditMode
        {
            get { return _EditMode; }
            set
            {
                _EditMode = value;
                foreach (var handler in handlers)
                {
                    handler.gameObject.SetActive(_EditMode);
                }
                if (!_EditMode)
                {
                    canvasGroup.alpha = 0;
                    canvasGroup.blocksRaycasts = false;
                    canvasGroup.interactable = false;
                }
            }
        }
        void Awake()
        {
            handlers = GetComponentsInChildren<ObjectResizeHandler>().ToList();
        }
        private void Start()
        {
            roomObject.Destroyed += ObjectDestroyed;
            clickable.OnEnter += OnPointerEnter;
            clickable.OnExit += OnPointerExit;
            clickable.OnRightClicked += OnRightClicked;
            clickable.BeginDrag += OnBeginDrag;
            clickable.Drag += OnDrag;
            NameText.text = roomObject.name;
            NameText.onSubmit.AddListener((newName) =>
            {
                var objects = roomObject.room.building.rooms.SelectMany(r => r.GetObjects()).ToList();
                if (objects.Where(r => r.name == newName).Any())
                {
                    UIManager.Instance.ShowMessage("Duplicate Name: Name must be unique");
                    return;
                }
                var lastName = roomObject.name;
                roomObject.name = newName;
                roomObject.Id = newName;
                roomObject.GetData().Id = newName;

                objects.ForEach(obj =>
                {
                    if (obj is ActionObject cObj)
                    {
                        if (cObj.GetData().Data["objectId"] != null &&
                            cObj.GetData().Data.Value<string>("objectId") != null)
                        {
                            if (cObj.GetData().Data.Value<string>("objectId").Equals(lastName))
                                cObj.SetDataProperty("objectId", newName);
                        }
                        if (cObj.GetData().Data["require"] != null &&
                            cObj.GetData().Data.Value<string>("require") != null)
                        {
                            if (cObj.GetData().Data.Value<string>("require").Equals(lastName))
                                cObj.SetDataProperty("require", newName);
                        }
                    }
                });
            });
        }
        private void OnDestroy()
        {
            roomObject.Destroyed -= ObjectDestroyed;
        }
        private void ObjectDestroyed()
        {
            _EditMode = false;
            Destroy(gameObject);
        }
        private void Update()
        {
            if (_EditMode)
            {
                if (Input.GetKey(KeyCode.LeftAlt))
                {
                    var rot = thisTransform.localEulerAngles;
                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                        thisTransform.localEulerAngles = new Vector3(rot.x, rot.y, rot.z + 1);
                    if (Input.GetKeyDown(KeyCode.RightArrow))
                        thisTransform.localEulerAngles = new Vector3(rot.x, rot.y, rot.z - 1);
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                        thisTransform.localEulerAngles = new Vector3(rot.x - 1, rot.y, rot.z);
                    if (Input.GetKeyDown(KeyCode.DownArrow))
                        thisTransform.localEulerAngles = new Vector3(rot.x + 1, rot.y, rot.z);
                }
                else
                {
                    var pos = thisTransform.localPosition;
                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                        thisTransform.localPosition = new Vector3(pos.x - 1, pos.y, pos.z);
                    if (Input.GetKeyDown(KeyCode.RightArrow))
                        thisTransform.localPosition = new Vector3(pos.x + 1, pos.y, pos.z);
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                        thisTransform.localPosition = new Vector3(pos.x, pos.y + 1, pos.z);
                    if (Input.GetKeyDown(KeyCode.DownArrow))
                        thisTransform.localPosition = new Vector3(pos.x, pos.y - 1, pos.z);
                }

                canvasGroup.alpha = roomObject.gameObject.activeSelf ? 1 : 0;
                canvasGroup.blocksRaycasts = roomObject.gameObject.activeSelf;
                canvasGroup.interactable = roomObject.gameObject.activeSelf;
                objectTransform.position = thisTransform.position;
                objectTransform.sizeDelta = thisTransform.sizeDelta;
                objectTransform.localEulerAngles = thisTransform.localEulerAngles;

                roomObject.GetData().Position = objectTransform.localPosition;
                roomObject.GetData().Rotation = objectTransform.localEulerAngles;
                roomObject.GetData().Size = objectTransform.sizeDelta;
            }
        }

        public void OnPointerEnter()
        {
            DetailText.gameObject.SetActive(true);
            var data = roomObject.GetData();
            DetailText.text = "Name: " + roomObject.name + "\r\n";
            if (roomObject is ActionObject obj)
            {
                var action = (data.Data["action"] != null ? data.Data.Value<string>("action") : "");
                if (action != null)
                {
                    if (action.Equals("ShowObject") || action.Equals("HideObject"))
                    {
                        DetailText.text += "Type: " + roomObject.GetType().ToString() + "\r\n" +
                                          "Action: " + action + "\r\n" +
                                          "ObjectId: " + (data.Data["objectId"] != null ? data.Data.Value<string>("objectId") : "") + "\r\n" +
                                          "Require: " + (data.Data["require"] != null ? data.Data.Value<string>("require") : "") + "\r\n" +
                                          "HideSelf: " + roomObject.GetDataProperty<bool>("hideSelf") + "\r\n" +
                                          "Active: " + obj.isActive;
                    }
                    else if (action.Equals("GotoRoom"))
                    {
                        DetailText.text += "Type: " + roomObject.GetType().ToString() + "\r\n" +
                                          "Action: " + action + "\r\n" +
                                          "Room: " + (data.Data["roomName"] != null ? data.Data.Value<string>("roomName") : "") + "\r\n" +
                                          "Require: " + (data.Data["require"] != null ? data.Data.Value<string>("require") : "") + "\r\n" +
                                          "Active: " + obj.isActive;
                    }
                    else if (action.Equals("EndLevel"))
                    {
                        DetailText.text += "Type: " + roomObject.GetType().ToString() + "\r\n" +
                                          "Action: " + action + "\r\n" +
                                          "Require: " + (data.Data["require"] != null ? data.Data.Value<string>("require") : "") + "\r\n" +
                                          "Active: " + obj.isActive;
                    }
                    else
                    {
                        DetailText.text += "Active: " + obj.isActive;
                    }
                }
                else
                {
                    DetailText.text += "Active: " + obj.isActive;
                }
            }
            if (roomObject is ClickableObject clickable)
            {
                DetailText.text += "\r\n" + "PreserveAspect: " + clickable.image.preserveAspect;
                DetailText.text += "\r\n" + "Draggable: " + clickable.draggable;
            }

            if (roomObject is PickableObject pickableObject)
            {
                DetailText.text += "\r\n" + "PreserveAspect: " + pickableObject.image.preserveAspect + "\r\n" +
                                  "Combine Room: " + roomObject.GetDataProperty<string>("combineRoom") + "\r\n" +
                                  "Tip Order: " + roomObject.TipOrder;
            }

            if (roomObject is CombinableObject combinableObject)
            {
                DetailText.text += "\r\n" + "PreserveAspect: " + combinableObject.image.preserveAspect + "\r\n" +
                                  "Combinable With: " + roomObject.GetDataProperty<string>("combinableWith") + "\r\n" +
                                  "Combined Object: " + roomObject.GetDataProperty<string>("combinedObjectId") + "\r\n" +
                                  "Tip Order: " + roomObject.TipOrder;
            }

            if (roomObject is Minigame minigame)
            {
                DetailText.text += "\r\n" + "Tip Order: " + roomObject.TipOrder;
            }
            DetailText.text += "\r\n" + "Visible: " + roomObject.IsVisible();

        }

        public void OnPointerExit()
        {
            DetailText.gameObject.SetActive(false);
        }

        public void OnRightClicked()
        {
            if (EditMode)
            {
                var menuItems = new List<string>();
                menuItems.Add("Remove");
                if (roomObject is ClickableObject || roomObject is PickableObject || roomObject is CombinableObject || roomObject is Picture)
                {
                    menuItems.Add("Set Picture");
                    menuItems.Add("Set Native Size");
                    menuItems.Add("Preserve Aspect");
                    menuItems.Add("+10% Opacity");
                    menuItems.Add("-10% Opacity");
                    menuItems.Add("Absolute Background");
                }
                if (roomObject is SelectableObject)
                {
                    menuItems.Add("Set Second Picture");
                }
                if (roomObject is PickableObject)
                {
                    menuItems.Add("Set Icon");
                    menuItems.Add("Set Detail Room");
                }
                if (roomObject is CombinableObject)
                {
                    menuItems.Add("Set Combinable With");
                    menuItems.Add("Set Pickable");
                }
                if (roomObject is ActionObject)
                {
                    menuItems.Add("Choose Action");
                    menuItems.Add("Active/Deactive");
                }
                if (roomObject is ClickableObject)
                {
                    menuItems.Add("Set Requirement");
                    menuItems.Add("Set Draggable");
                }
                menuItems.Add("Set Parent");
                menuItems.Add("Toggle Visible");
                if (roomObject is SelectableObject)
                    menuItems.Add("Toggle Selected");


                if (roomObject is ClickableObject obj)
                {
                    if (obj.GetData().Data["objectId"] != null)
                    {
                        if (obj.GetDataProperty<string>("action") == "ShowObject" || obj.GetDataProperty<string>("action") == "HideObject")
                        {
                            menuItems.Add("Hide Self After");
                        }
                    }
                }

                if (roomObject is PickableObject || roomObject is CombinableObject || roomObject is Minigame)
                {
                    menuItems.Add("Set Tip Order");
                }

                menuItems.Add("Send To Back");
                menuItems.Add("Lock Position");

                EditorModeMenuManager.Instance.ShowMenu(transform.position, menuItems, (group, action) =>
                {
                    if (action.Equals("Choose Action"))
                    {
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, new List<string>() { "None", "ShowObject", "HideObject", "ActiveObject", "DeactiveObject", "PickObject", "GotoRoom", "GotoPrevRoom", "RemoveRoom", "EndLevel" }, (group, action) =>
                        {
                            if (action.Equals("None"))
                            {
                                roomObject.SetDataProperty("action", null);
                                roomObject.SetDataProperty("objectId", null);
                                roomObject.SetDataProperty("roomName", null);
                                roomObject.SetDataProperty("hideSelf", null);
                            }
                            else if (action.Equals("ShowObject") || action.Equals("HideObject"))
                            {
                                var rooms = roomObject.building.rooms;

                                var roomList = new Dictionary<string, Room>();
                                for (int j = 0; j < rooms.Count; j++)
                                    roomList.Add(j.ToString(), rooms[j]);

                                var objectsList = new List<Tuple<string, List<string>>>();
                                for (int j = 0; j < roomList.Count; j++)
                                {
                                    var objList = rooms[j].GetObjects().Select(r => r.Id).ToList();
                                    objectsList.Add(new Tuple<string, List<string>>(j.ToString(), objList));
                                }
                                EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, selected) =>
                                {
                                    var room = roomList[group];

                                    roomObject.SetDataProperty("action", action);
                                    roomObject.SetDataProperty("objectId", selected);
                                    roomObject.SetDataProperty("roomName", null);
                                });
                            }
                            else if (action.Equals("GotoRoom"))
                            {
                                var rooms = roomObject.building.rooms.Select(r => r.name).ToList();
                                EditorModeMenuManager.Instance.ShowMenu(transform.position, rooms, (group, selectedRoom) =>
                                {
                                    roomObject.SetDataProperty("action", "GotoRoom");
                                    roomObject.SetDataProperty("roomName", selectedRoom);
                                    roomObject.SetDataProperty("objectId", null);
                                });
                            }
                            else if (action.Equals("GotoPrevRoom"))
                            {
                                roomObject.SetDataProperty("action", "GotoPrevRoom");
                                roomObject.SetDataProperty("roomName", null);
                                roomObject.SetDataProperty("objectId", null);
                            }
                            else if (action.Equals("RemoveRoom"))
                            {
                                var rooms = roomObject.building.rooms.Select(r => r.name).ToList();
                                EditorModeMenuManager.Instance.ShowMenu(transform.position, rooms, (group, selectedRoom) =>
                                {
                                    roomObject.SetDataProperty("action", "RemoveRoom");
                                    roomObject.SetDataProperty("roomName", selectedRoom);
                                    roomObject.SetDataProperty("objectId", null);
                                });
                            }
                            else if (action.Equals("EndLevel"))
                            {
                                roomObject.SetDataProperty("action", "EndLevel");
                                roomObject.SetDataProperty("roomName", null);
                                roomObject.SetDataProperty("objectId", null);
                            }
                            else if (action.Equals("ActiveObject") || action.Equals("DeactiveObject"))
                            {
                                var rooms = roomObject.building.rooms;

                                var roomList = new Dictionary<string, Room>();
                                for (int j = 0; j < rooms.Count; j++)
                                    roomList.Add(j.ToString(), rooms[j]);

                                var objectsList = new List<Tuple<string, List<string>>>();
                                for (int j = 0; j < roomList.Count; j++)
                                {
                                    var objList = rooms[j].GetObjects().Select(r => r.Id).ToList();
                                    objectsList.Add(new Tuple<string, List<string>>(j.ToString(), objList));
                                }
                                EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, selected) =>
                                {
                                    var room = roomList[group];

                                    roomObject.SetDataProperty("action", action);
                                    roomObject.SetDataProperty("objectId", selected);
                                    roomObject.SetDataProperty("roomName", null);
                                });
                            }
                            else if (action.Equals("PickObject"))
                            {
                                var rooms = roomObject.building.rooms;

                                var roomList = new Dictionary<string, Room>();
                                for (int j = 0; j < rooms.Count; j++)
                                    roomList.Add(j.ToString(), rooms[j]);

                                var objectsList = new List<Tuple<string, List<string>>>();
                                for (int j = 0; j < roomList.Count; j++)
                                {
                                    var objList = rooms[j].GetObjects().Where(o => o is PickableObject).Select(r => r.Id).ToList();
                                    objectsList.Add(new Tuple<string, List<string>>(j.ToString(), objList));
                                }
                                EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, selected) =>
                                {
                                    var room = roomList[group];

                                    roomObject.SetDataProperty("action", action);
                                    roomObject.SetDataProperty("objectId", selected);
                                    roomObject.SetDataProperty("roomName", null);
                                });
                            }
                        });
                    }
                    else if (action.Equals("Set Native Size"))
                    {
                        var roomSize = roomObject.room.GetComponent<RectTransform>().sizeDelta;
                        var roomBGScale = roomObject.room.image.sprite.rect.size;
                        var scale = roomSize.y / roomBGScale.y;

                        if (roomObject is ClickableObject)
                        {
                            var obj = roomObject as ClickableObject;
                            thisTransform.sizeDelta = obj.image.sprite.rect.size * scale;
                        }
                        else if (roomObject is Picture)
                        {
                            var obj = roomObject as Picture;
                            thisTransform.sizeDelta = obj.image.sprite.rect.size * scale;
                        }
                        else if (roomObject is PickableObject)
                        {
                            var obj = roomObject as PickableObject;
                            thisTransform.sizeDelta = obj.image.sprite.rect.size * scale;
                        }
                        else if (roomObject is CombinableObject)
                        {
                            var obj = roomObject as CombinableObject;
                            thisTransform.sizeDelta = obj.image.sprite.rect.size * scale;
                        }
                    }
                    else if (action.Equals("Preserve Aspect"))
                    {
                        if (roomObject is ClickableObject)
                        {
                            var obj = roomObject as ClickableObject;
                            obj.image.preserveAspect = !obj.image.preserveAspect;
                            obj.SetDataProperty("preserveAspect", obj.image.preserveAspect);
                        }
                        else if (roomObject is Picture)
                        {
                            var obj = roomObject as Picture;
                            obj.image.preserveAspect = !obj.image.preserveAspect;
                            obj.SetDataProperty("preserveAspect", obj.image.preserveAspect);
                        }
                        else if (roomObject is PickableObject)
                        {
                            var obj = roomObject as PickableObject;
                            obj.image.preserveAspect = !obj.image.preserveAspect;
                            obj.SetDataProperty("preserveAspect", obj.image.preserveAspect);
                        }
                        else if (roomObject is CombinableObject)
                        {
                            var obj = roomObject as CombinableObject;
                            obj.image.preserveAspect = !obj.image.preserveAspect;
                            obj.SetDataProperty("preserveAspect", obj.image.preserveAspect);
                        }
                        OnPointerEnter();
                    }
                    else if (action.Equals("Remove"))
                    {
                        Destroy(roomObject.gameObject);
                        var index = roomObject.room.GetData().Objects.FindIndex(o => o.Id == roomObject.name);
                        if (index >= 0)
                            roomObject.room.GetData().Objects.RemoveAt(index);
                    }
                    else if (action.Equals("Set Parent"))
                    {
                        var objectsList = roomObject.room.GetObjects().Select(r => r.name).ToList();
                        objectsList.Insert(0, "None");
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, selected) =>
                        {
                            if (selected == "None")
                            {
                                roomObject.GetData().Parent = null;
                                roomObject.OnLoaded();
                            }
                            else
                            {
                                roomObject.GetData().Parent = selected;
                                roomObject.OnLoaded();
                            }
                        });
                    }
                    else if (action.Equals("Set Picture"))
                    {
                        var resources = roomObject.building.resource.atlases.Select(a => a.name).ToList();
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, resources, (selectedResource, selectedAtlas) =>
                        {
                            var atlas = roomObject.building.resource.atlases.FirstOrDefault(a => a.name == selectedAtlas);
                            Sprite[] sprites = new Sprite[atlas.spriteCount];
                            atlas.GetSprites(sprites);
                            var spritesDic = sprites.ToDictionary(s => s.name.Substring(0, s.name.Length - "(Clone)".Length), s => s);
                            EditorModeMenuManager.Instance.ShowMenu(transform.position, spritesDic.Keys.ToList(), (group, selectedSprite) =>
                            {
                                var sprite = spritesDic[selectedSprite];
                                var path = $"{selectedResource}:{selectedAtlas}/{selectedSprite}";
                                //if (selectedResource == roomObject.building.resource.name)
                                path = $"{selectedAtlas}/{selectedSprite}";

                                if (roomObject is ClickableObject)
                                {
                                    var obj = roomObject as ClickableObject;
                                    obj.image.sprite = sprite;
                                    obj.image.enabled = sprite != null;
                                    obj.SetDataProperty("path", path);
                                }
                                else if (roomObject is Picture)
                                {
                                    var obj = roomObject as Picture;
                                    obj.image.sprite = sprite;
                                    obj.SetDataProperty("path", path);
                                }
                                else if (roomObject is PickableObject)
                                {
                                    var obj = roomObject as PickableObject;
                                    obj.image.sprite = sprite;
                                    obj.image.enabled = sprite != null;
                                    obj.SetDataProperty("path", path);
                                }
                                else if (roomObject is CombinableObject)
                                {
                                    var obj = roomObject as CombinableObject;
                                    obj.image.sprite = sprite;
                                    obj.SetDataProperty("path", path);
                                }
                                if (roomObject is SelectableObject)
                                {
                                    var obj = roomObject as SelectableObject;
                                    obj.normalSprite = sprite;
                                }
                            });
                        });
                    }
                    else if (action.Equals("Set Second Picture"))
                    {
                        var resources = roomObject.building.resource.atlases.Select(a => a.name).ToList();
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, resources, (selectedResource, selectedAtlas) =>
                        {
                            var atlas = roomObject.building.resource.atlases.FirstOrDefault(a => a.name == selectedAtlas);
                            Sprite[] sprites = new Sprite[atlas.spriteCount];
                            atlas.GetSprites(sprites);
                            var spritesDic = sprites.ToDictionary(s => s.name.Substring(0, s.name.Length - "(Clone)".Length), s => s);
                            EditorModeMenuManager.Instance.ShowMenu(transform.position, spritesDic.Keys.ToList(), (group, selectedSprite) =>
                            {
                                var sprite = spritesDic[selectedSprite];
                                var path = $"{selectedResource}:{selectedAtlas}/{selectedSprite}";
                                //if (selectedResource == roomObject.building.resource.name)
                                path = $"{selectedAtlas}/{selectedSprite}";

                                if (roomObject is SelectableObject)
                                {
                                    var obj = roomObject as SelectableObject;
                                    obj.selectedSprite = sprite;
                                    if (obj.Selected)
                                    {
                                        obj.image.sprite = sprite;
                                        obj.image.enabled = sprite != null;
                                    }
                                    obj.SetDataProperty("secondPath", path);
                                }
                            });
                        });
                    }
                    else if (action.Equals("Set Icon"))
                    {
                        var resources = roomObject.building.resource.atlases.Select(a => a.name).ToList();
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, resources, (selectedResource, selectedAtlas) =>
                        {
                            var atlas = roomObject.building.resource.atlases.FirstOrDefault(a => a.name == selectedAtlas);
                            Sprite[] sprites = new Sprite[atlas.spriteCount];
                            atlas.GetSprites(sprites);
                            var spritesDic = sprites.ToDictionary(s => s.name.Substring(0, s.name.Length - "(Clone)".Length), s => s);
                            EditorModeMenuManager.Instance.ShowMenu(transform.position, spritesDic.Keys.ToList(), (group, selectedSprite) =>
                            {
                                var sprite = spritesDic[selectedSprite];
                                var path = $"{selectedResource}:{selectedAtlas}/{selectedSprite}";
                                //if (selectedResource == roomObject.building.resource.name)
                                path = $"{selectedAtlas}/{selectedSprite}";

                                if (roomObject is PickableObject)
                                {
                                    var obj = roomObject as PickableObject;
                                    obj.Icon = sprite;
                                    obj.SetDataProperty("iconPath", path);
                                }
                            });
                        });
                    }
                    else if (action.Equals("Toggle Visible"))
                    {
                        var visible = !roomObject.IsVisible();
                        roomObject.SetVisible(visible);
                        roomObject.GetData().Visible = visible;
                    }
                    else if (action.Equals("Set Requirement"))
                    {
                        var rooms = roomObject.building.rooms;

                        var roomList = new Dictionary<string, Room>();
                        for (int j = 0; j < rooms.Count; j++)
                            roomList.Add(j.ToString(), rooms[j]);

                        var objectsList = new List<Tuple<string, List<string>>>();
                        objectsList.Add(new Tuple<string, List<string>>("None", new List<string>() { "None" }));
                        for (int j = 0; j < roomList.Count; j++)
                        {
                            var objList = rooms[j].GetObjects().Select(r => r.Id).ToList();
                            objectsList.Add(new Tuple<string, List<string>>(j.ToString(), objList));
                        }
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, selected) =>
                        {
                            if (selected == "None")
                                roomObject.SetDataProperty("require", null);
                            else
                                roomObject.SetDataProperty("require", selected);
                        });
                    }
                    else if (action.Equals("Hide Self After"))
                    {
                        bool hideSelf = false;
                        if (roomObject.GetData().Data["hideSelf"] != null)
                        {
                            hideSelf = roomObject.GetDataProperty<bool>("hideSelf");
                        }
                        hideSelf = !hideSelf;

                        if (hideSelf)
                            roomObject.SetDataProperty("hideSelf", true);
                        else
                            roomObject.SetDataProperty("hideSelf", null);
                    }
                    else if (action.Equals("Set Detail Room"))
                    {
                        var rooms = roomObject.building.rooms.Select(r => r.name).ToList();
                        rooms.Insert(0, "None");
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, rooms, (group, selectedRoom) =>
                        {
                            if (selectedRoom == "None")
                            {
                                (roomObject as PickableObject).CombineRoom = null;
                                roomObject.SetDataProperty("combineRoom", null);
                            }
                            else
                            {
                                (roomObject as PickableObject).CombineRoom = selectedRoom;
                                roomObject.SetDataProperty("combineRoom", selectedRoom);
                            }
                        });
                    }
                    else if (action.Equals("Set Combinable With"))
                    {
                        var rooms = roomObject.building.rooms;

                        var roomList = new Dictionary<string, Room>();
                        for (int j = 0; j < rooms.Count; j++)
                            roomList.Add(j.ToString(), rooms[j]);

                        var objectsList = new List<Tuple<string, List<string>>>();
                        objectsList.Add(new Tuple<string, List<string>>("None", new List<string>() { "None" }));
                        for (int j = 0; j < roomList.Count; j++)
                        {
                            var objList = rooms[j].GetObjects().Select(r => r.Id).ToList();
                            objectsList.Add(new Tuple<string, List<string>>(j.ToString(), objList));
                        }
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, combinableWith) =>
                        {
                            if (combinableWith == "None")
                            {
                                roomObject.SetDataProperty("combinableWith", null);
                                roomObject.SetDataProperty("combinedObjectId", null);
                            }
                            else
                            {
                                EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, combinedObjectId) =>
                                {
                                    roomObject.SetDataProperty("combinableWith", combinableWith);
                                    roomObject.SetDataProperty("combinedObjectId", combinedObjectId);
                                }, true, "Select Combined Object");
                            }
                        }, true, "Select Combinable With");
                    }
                    else if (action.Equals("Set Pickable"))
                    {
                        var rooms = roomObject.building.rooms;

                        var roomList = new Dictionary<string, Room>();
                        for (int j = 0; j < rooms.Count; j++)
                            roomList.Add(j.ToString(), rooms[j]);

                        var objectsList = new List<Tuple<string, List<string>>>();
                        objectsList.Add(new Tuple<string, List<string>>("None", new List<string>() { "None" }));
                        for (int j = 0; j < roomList.Count; j++)
                        {
                            var objList = rooms[j].GetObjects().Select(r => r.Id).ToList();
                            objectsList.Add(new Tuple<string, List<string>>(j.ToString(), objList));
                        }
                        EditorModeMenuManager.Instance.ShowMenu(transform.position, objectsList, (group, pickable) =>
                        {
                            if (pickable == "None")
                            {
                                (roomObject as CombinableObject).Pickable = null;
                                roomObject.SetDataProperty("pickable", null);
                            }
                            else
                            {
                                (roomObject as CombinableObject).Pickable = pickable;
                                roomObject.SetDataProperty("pickable", pickable);
                            }
                        }, true);
                    }
                    else if (action.Equals("Set Tip Order"))
                    {
                        var maxOrder = roomObject.building.rooms.SelectMany(r => r.GetObjects()).Max(o => o.TipOrder);
                        var list = new List<string>();
                        list.Add("None");
                        for (int i = 1; i <= maxOrder + 1; i++)
                            list.Add(i.ToString());

                        EditorModeMenuManager.Instance.ShowMenu(transform.position, list, (group, selectedOrder) =>
                        {
                            if (selectedOrder == "None")
                            {
                                roomObject.TipOrder = 0;
                                roomObject.GetData().TipOrder = 0;
                            }
                            else
                            {
                                var order = Convert.ToInt32(selectedOrder);
                                roomObject.TipOrder = order;
                                roomObject.GetData().TipOrder = order;
                            }
                        });
                    }
                    else if (action.Equals("Toggle Selected"))
                    {
                        var obj = roomObject as SelectableObject;
                        obj.Selected = !obj.Selected;
                        roomObject.SetDataProperty("selected", obj.Selected);
                    }
                    else if (action.Equals("Send To Back"))
                    {
                        var objData = roomObject.GetData();
                        if (roomObject.room.GetData().Objects.Contains(objData))
                        {
                            roomObject.room.GetData().Objects.Remove(objData);
                            roomObject.room.GetData().Objects.Insert(0, objData);

                            roomObject.transform.SetSiblingIndex(2);
                        }
                    }
                    else if (action.Equals("Lock Position"))
                    {
                        handlers.ForEach(handler => handler.Locked = !handler.Locked);
                    }
                    else if (action.Equals("+10% Opacity"))
                    {
                        roomObject.GetData().Opacity = Math.Min(1, roomObject.GetData().Opacity + 0.1f);
                        roomObject.contentCanvasGroup.alpha = roomObject.GetData().Opacity;
                    }
                    else if (action.Equals("-10% Opacity"))
                    {
                        roomObject.GetData().Opacity = Math.Max(0, roomObject.GetData().Opacity - 0.1f);
                        roomObject.contentCanvasGroup.alpha = roomObject.GetData().Opacity;
                    }
                    else if (action.Equals("Active/Deactive"))
                    {
                        var obj = roomObject as ActionObject;
                        if (roomObject.GetData().Data["deactive"] != null)
                        {
                            bool deactive = roomObject.GetDataProperty<bool>("deactive");
                            roomObject.SetDataProperty("deactive", !deactive);
                            obj.isActive = deactive;
                        }
                        else
                        {
                            roomObject.SetDataProperty("deactive", true);
                            obj.isActive = false;
                        }
                    }
                    else if (action.Equals("Absolute Background"))
                    {
                        if (roomObject.GetData().Data["absoluteBG"] != null)
                        {
                            bool absolute = roomObject.GetDataProperty<bool>("absoluteBG");
                            roomObject.SetDataProperty("absoluteBG", !absolute);
                        }
                        else
                        {
                            roomObject.SetDataProperty("absoluteBG", true);
                        }

                        if (roomObject is ClickableObject)
                        {
                            var obj = roomObject as ClickableObject;
                            obj.RefreshBG(obj.image);
                        }
                        else if (roomObject is Picture)
                        {
                            var obj = roomObject as Picture;
                            obj.RefreshBG(obj.image);
                        }
                        else if (roomObject is PickableObject)
                        {
                            var obj = roomObject as PickableObject;
                            obj.RefreshBG(obj.image);
                        }
                        else if (roomObject is CombinableObject)
                        {
                            var obj = roomObject as CombinableObject;
                            obj.RefreshBG(obj.image);
                        }
                        if (roomObject is SelectableObject)
                        {
                            var obj = roomObject as SelectableObject;
                            obj.RefreshBG(obj.image);
                        }
                    }
                    else if (action.Equals("Set Draggable"))
                    {
                        var obj = roomObject as ClickableObject;
                        if (roomObject.GetData().Data["draggable"] != null)
                        {
                            bool draggable = roomObject.GetDataProperty<bool>("draggable");
                            roomObject.SetDataProperty("draggable", !draggable);
                            obj.draggable = draggable;
                        }
                        else
                        {
                            roomObject.SetDataProperty("draggable", true);
                            obj.draggable = false;
                        }
                    }
                });

            }

        }

        private Vector2 PointerDataToRelativePos(Vector2 pos)
        {
            Vector2 result;
            Vector2 clickPosition = pos;
            RectTransform thisRect = transform.parent.GetComponent<RectTransform>();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(thisRect, clickPosition, Camera.main, out result);
            result += thisRect.sizeDelta / 2;

            return result;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragStartPos = thisTransform.localPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (handlers.Any(h => h.Locked))
                return;
            Vector2 offset = PointerDataToRelativePos(eventData.position) - PointerDataToRelativePos(eventData.pressPosition);
            transform.localPosition = new Vector3(dragStartPos.x + offset.x, dragStartPos.y + offset.y, 0);
        }
#endif
    }
}