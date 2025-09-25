using MoonSharp.Interpreter;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class Building : MonoBehaviour
    {
#if EditMode
        public bool _EditMode = false;
        public bool EditMode
        {
            get
            {
                return _EditMode;
            }
            set
            {
                _EditMode = value;
                inventory.EditMode = _EditMode;
            }
        }
#endif
        public class BuildingData
        {
            public List<Room.RoomData> Rooms = null;
            public int Duration = 0;
            public string Script = null;
            [NonSerialized]
            public string ScriptData = null;
        }
        private long eventId = -1;
        public long EventId => eventId;
        private long levelId = -1;
        public long LevelId => levelId;
        private BuildingData buildingData = null;
        public GameResource resource = null;
        public bool portrait = false;

        public List<Room> rooms = new List<Room>();
        public Inventory inventory = null;
        public Transform container = null;
        public Room activeRoom = null;
        private string roomName = "";
        internal Script script = null;
        public event Action<long, long> OnSuccess = null;
        public event Action<long, long> OnFailed = null;
        public class OperationLog
        {
            public enum OperationType
            {
                None = 0,
                Click = 1,
            }
            public OperationType Type = OperationType.None;
            public long time = 0;
            public object data = null;
        }
        private List<OperationLog> OperationsLog = new List<OperationLog>();

        private long startTime = 0;
        private bool isFirstShownRoom = true;
        private bool isDone = false;
        public event Action onLoaded = null;
        private bool showingTip = false;

        private static Dictionary<Script, Building> buildingScripts = new Dictionary<Script, Building>();

        protected virtual void Start()
        {

        }

        private void OnDestroy()
        {
            try
            {
                rooms.ForEach(room => room.ClearBuilding());
            }
            catch (Exception ex)
            {
            }
            if (script != null)
                buildingScripts.Remove(script);
        }

        public virtual void Init(long eventId, long levelId, BuildingData data, GameResource gameResource, bool isLevelPortrait = false)
        {
            this.eventId = eventId;
            this.levelId = levelId;
            buildingData = data;
            resource = gameResource;
            portrait = isLevelPortrait;
            var rectTransform = GetComponent<RectTransform>();
            rectTransform.localPosition = Vector3.zero;
            rectTransform.localScale = Vector3.one;
            rectTransform.anchorMin = Vector3.zero;
            rectTransform.anchorMax = Vector3.one;
        }

        public static Script CreateScript()
        {
            UserData.RegisterType<Color>();
            UserData.RegisterType<Vector2>();
            UserData.RegisterType<Vector3>();
            UserData.RegisterType<AnimationProxy>();
            UserData.RegisterType<RoomObjectProxy>();
            UserData.RegisterType<ActionObjectProxy>();
            UserData.RegisterType<CombinableObjectProxy>();
            UserData.RegisterType<PickableObjectProxy>();
            UserData.RegisterType<PictureProxy>();
            UserData.RegisterType<ClickableObjectProxy>();
            UserData.RegisterType<SelectableObjectProxy>();
            UserData.RegisterType<RoomObject.RoomObjectData>();
            UserData.RegisterType<MinigameObjectProxy>();
            UserData.RegisterType<TextObjectProxy>();
            UserData.RegisterType<InventoryProxy>();
            UserData.RegisterType<UIProxy>();

            var script = new Script();

            return script;
        }

        public static RoomObjectProxy SetScriptObject(Script script, Table table, RoomObject obj)
        {
            if (obj is Picture)
            {
                var picture = new PictureProxy(script, obj as Picture);
                DynValue pObj = UserData.Create(picture);
                table.Set(obj.name, pObj);
                return picture;
            }
            else if (obj is Minigame)
            {
                var actionObject = new MinigameObjectProxy(script, obj as Minigame);
                DynValue pObj = UserData.Create(actionObject);
                table.Set(obj.name, pObj);
                return actionObject;
            }
            else if (obj is TextObject)
            {
                var actionObject = new TextObjectProxy(script, obj as TextObject);
                DynValue pObj = UserData.Create(actionObject);
                table.Set(obj.name, pObj);
                return actionObject;
            }
            else if (obj is SelectableObject)
            {
                var selectableObject = new SelectableObjectProxy(script, obj as SelectableObject);
                DynValue pObj = UserData.Create(selectableObject);
                table.Set(obj.name, pObj);
                return selectableObject;
            }
            else if (obj is ClickableObject)
            {
                var clickableObject = new ClickableObjectProxy(script, obj as ClickableObject);
                DynValue pObj = UserData.Create(clickableObject);
                table.Set(obj.name, pObj);
                return clickableObject;
            }
            else if (obj is CombinableObject)
            {
                var actionObject = new CombinableObjectProxy(script, obj as CombinableObject);
                DynValue pObj = UserData.Create(actionObject);
                table.Set(obj.name, pObj);
                return actionObject;
            }
            else if (obj is PickableObject)
            {
                var actionObject = new PickableObjectProxy(script, obj as PickableObject);
                DynValue pObj = UserData.Create(actionObject);
                table.Set(obj.name, pObj);
                return actionObject;
            }
            else if (obj is ActionObject)
            {
                var actionObject = new ActionObjectProxy(script, obj as ActionObject);
                DynValue pObj = UserData.Create(actionObject);
                table.Set(obj.name, pObj);
                return actionObject;
            }
            return null;
        }

        public void AddRoom(Room room)
        {
            rooms.Add(room);
            if (rooms.Count == 1)
            {
                room.SetActive(true);
                _ = room.Show();
                activeRoom = room;

                if (isFirstShownRoom)
                    StartCountdown();
                isFirstShownRoom = false;
            }
        }

        public async Task RemoveRoom(Room room)
        {
            rooms.Remove(room);
            room.ClearBuilding();
            if (activeRoom == room && rooms.Count > 0)
            {
                activeRoom = rooms[0];
                await ActiveRoom(activeRoom);
            }
        }

        public Room ActiveRoom(string name)
        {
            var index = rooms.FindIndex(r => r.name.Equals(name));
            if (rooms.Count > index && index > -1)
            {
                var room = rooms[index];
                _ = ActiveRoom(room);
                return room;
            }
            return null;
        }
        public async Task ActiveRoom(Room room)
        {
            if (!room.GetData().ChildRoom
#if EditMode
                || EditMode
#endif
            )
            {
                for (int i = 0; i < rooms.Count; i++)
                {
                    Room r = rooms[i];
                    if (r != room && r.isActive)
                    {
                        r.SetActive(r == room);
                        _ = r.Hide();
                    }
                }
                await Task.Delay(500);
            }
            //room.PreviousRoomName = activeRoom != null ? activeRoom.name : "";
            if (!room.isActive)
            {
                room.transform.SetAsLastSibling();
                room.SetActive(true);
                await room.Show();
            }
            activeRoom = room;

        }
        public void OnLoaded()
        {
            if (buildingData.ScriptData != null)
            {
                script = CreateScript();

                for (int i = 0; i < rooms.Count; i++)
                {
                    var room = rooms[i];
                    Table table = new Table(script);
                    var objs = room.GetObjects();
                    for (int j = 0; j < objs.Count; j++)
                    {
                        var obj = objs[j];
                        SetScriptObject(script, table, obj);
                    }
                    table["PreviousRoom"] = room.PreviousRoomName;
                    script.Globals[room.name] = table;
                }

                var inventoryProxy = new InventoryProxy(script, inventory);
                DynValue pObj = UserData.Create(inventoryProxy);
                script.Globals.Set("Inventory", pObj);
                var uiProxy = new UIProxy(script);
                DynValue uiObj = UserData.Create(uiProxy);
                script.Globals.Set("UI", uiObj);
                script.Globals["CreateObject"] = (Func<Script, string, string, string, float, float, float, RoomObjectProxy>)CreateObject;
                script.Globals["ActiveRoom"] = (Func<Script, string, bool>)ActiveRoom;
                script.Globals["Invoke"] = (Action<Script, string, float>)Invoke;
                script.Globals["InvokeInRoom"] = (Action<Script, string, string, float>)InvokeRoomFunction;
                script.Globals["rgba"] = (Func<Script, int, int, int, int, Color>)Rgba;
                script.Globals["PlaySound"] = (Action<Script, string>)PlaySound;
                script.Globals["PlaySoundDelayed"] = (Action<Script, string, float>)PlaySoundDelayed;

                script.DoString(buildingData.ScriptData);
                buildingScripts.Add(script, this);
            }
            if (script != null
#if EditMode
                && !EditMode
#endif
            )
            {
                DynValue function = script.Globals.Get("Loaded");
                script.Call(function);
            }

            onLoaded?.Invoke();
        }

        private static RoomObjectProxy CreateObject(Script script, string room, string type, string name, float x, float y, float z)
        {
            if (buildingScripts.TryGetValue(script, out Building building))
            {
                var index = building.rooms.FindIndex(r => r.name == room);
                if (index >= 0)
                {
                    var roomObj = building.rooms[index];
                    if (roomObj.objectsDic.ContainsKey(name))
                    {
#if EditMode
                        UIManager.Instance.ShowMessage("Object Name must be unique");
#endif
                        return null;
                    }
                    var obj = roomObj.CreateObject(type, name, new Vector3(x, y, z));
                    return Building.SetScriptObject(script, script.Globals, obj);
                }
            }
            return null;
        }

        private static bool ActiveRoom(Script script, string room)
        {
            if (buildingScripts.TryGetValue(script, out Building building))
            {
                building.ActiveRoom(room);
                return true;
            }
            return false;
        }

        private static void Invoke(Script script, string function, float time)
        {
            CallWithDelay(script, function, time);
        }
        private static void InvokeRoomFunction(Script script, string room, string function, float time)
        {
            if (buildingScripts.TryGetValue(script, out Building building))
            {
                var roomObj = building.GetRoom(room);
                if (roomObj != null)
                    roomObj.InvokeInRoom(function, time);
            }
        }

        private static async void CallWithDelay(Script script, string function, float time)
        {
            await Task.Delay((int)(time * 1000));
            DynValue func = script.Globals.Get(function);
            script.Call(func);
        }

        private static Color Rgba(Script script, int r, int g, int b, int a)
        {
            return new Color((float)r / 255, (float)g / 255, (float)b / 255, (float)a / 255);
        }
        public static void PlaySound(Script script, string id)
        {
            PlaySoundDelayed(script, id, 0);
        }
        public static void PlaySoundDelayed(Script script, string id, float delay)
        {
            if (buildingScripts.TryGetValue(script, out Building building))
            {
                var sound = building.resource.GetSound(id);
                if (sound != null)
                    AudioManager.Instance.PlaySound(sound, delay);
                else
                    AudioManager.Instance.PlaySound(id, delay);
            }
        }

        public void StartCountdown()
        {
            startTime = GetCurrentUnixTimestampMillis();
        }

        public void Success()
        {
            if (!isDone)
            {
                OnSuccess?.Invoke(eventId, levelId);

                LevelManager.Instance.LevelSuccess(eventId, levelId, true, OperationsLog, PassedSeconds(), portrait);
            }
            isDone = true;
        }

        public void Fail()
        {
            if (!isDone)
            {
                OnFailed?.Invoke(eventId, levelId);

                LevelManager.Instance.LevelFailed(eventId, levelId, PassedSeconds(), portrait);
            }
            isDone = true;
        }
        public long PassedSeconds()
        {
            var passedTime = (float)(GetCurrentUnixTimestampMillis() - startTime);
            var duration = (int)Math.Floor((float)(passedTime / 1000));
            if (duration > buildingData.Duration && buildingData.Duration > 0)
                return buildingData.Duration;
            return duration;
        }
        public long RemainingSeconds()
        {
            var passedTime = (float)(GetCurrentUnixTimestampMillis() - startTime);
            var remaining = buildingData.Duration - (int)Math.Floor(passedTime / 1000);
            if (remaining < 0)
                return 0;
            return remaining;
        }

        public void ReportOperation(Building.OperationLog.OperationType operation, object data = null)
        {
            OperationsLog.Add(new OperationLog()
            {
                Type = operation,
                time = GetCurrentUnixTimestampMillis(),
                data = data,
            });
        }

        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public static long GetCurrentUnixTimestampMillis()
        {
            return (long)(DateTime.UtcNow - UnixEpoch).TotalMilliseconds;
        }
        public static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixTimeStamp);
            return dtDateTime;
        }

        private RoomObject SelectBestTipObject()
        {
            var allObjects = rooms.SelectMany(r => r.GetObjects()).ToList();
            var tipObjects = allObjects.Where(d => d.TipOrder > 0).OrderBy(d => d.TipOrder).ToList();
            if (tipObjects.Count > 0)
            {
                foreach (var obj in tipObjects)
                {
                    if (obj is PickableObject pickableObject)
                    {
                        if (!pickableObject.IsPicked())
                            return pickableObject;
                    }
                    else if (obj is CombinableObject combinableObject)
                    {
                        if (!combinableObject.IsDone())
                        {
                            if (inventory.ExistsObject(combinableObject.CombinableWith))
                                return combinableObject;
                        }
                    }
                    else if (obj is Minigame minigame)
                    {
                        if (!minigame.IsDone())
                            return minigame;
                    }
                }
            }
            return null;
        }

        public async Task ShowTip()
        {
            if (showingTip)
                return;
            showingTip = true;
            var tipObject = SelectBestTipObject();
            if (tipObject != null)
            {
                if (tipObject is Minigame minigame)
                {
                    var result = await GameManager.Instance.UseTip(3);
                    if (result)
                    {
                        if (tipObject.room != activeRoom)
                            await ActiveRoom(tipObject.room);
                        minigame.Done();
                    }
                    else
                    {
                        UIManager.Instance.ShowMessage("TipUnavailable");
                    }
                }
                else
                {
                    var result = await GameManager.Instance.UseTip(1);
                    if (result)
                    {
                        if (tipObject is PickableObject pickableObject)
                        {
                            await pickableObject.Pick();
                        }
                        else if (tipObject is CombinableObject combinableObject)
                        {
                            var cobj = inventory.GetObject(combinableObject.CombinableWith);
                            if (cobj != null)
                            {
                                await combinableObject.Combine(cobj);
                                var pObj = GetObject(combinableObject.CombinedObjectId);
                                if (pObj != null && pObj is PickableObject pickable)
                                {
                                    await pickable.Pick();
                                }
                            }
                        }
                        else
                        {
                            UIManager.Instance.ShowMessage("UnknownAction");
                        }
                    }
                    else
                    {
                        UIManager.Instance.ShowMessage("TipUnavailable");
                    }
                }
            }
            else
            {
                UIManager.Instance.ShowMessage("TipUnavailable");
            }
            showingTip = false;
        }

        /*private RoomObject SelectDependency(RoomObject obj)
        {
            var overlapedObject = obj.GetObjectOver();
            if (overlapedObject != null)
                return SelectDependency(overlapedObject);

            if (!obj.IsVisible())
            {
                var allObjects = rooms.SelectMany(r => r.GetObjects()).ToList();
                var clickableObj = allObjects.Select(o => o as ClickableObject).Where(o => o != null)
                                             .Where(o => o.GetDataProperty<string>("action") == "ShowObject" && o.GetDataProperty<string>("objectId").Equals(obj.name))
                                             .FirstOrDefault();
                if (clickableObj != null)
                {
                    return SelectDependency(clickableObj);
                }

                var combinableObj = allObjects.Select(o => o as CombinableObject).Where(o => o != null)
                                             .Where(o => o.GetDataProperty<string>("combinedObjectId").Equals(obj.name))
                                             .FirstOrDefault();
                if (combinableObj != null)
                {
                    var cObj = GetObject(combinableObj.CombinableWith);
                    if (cObj != null)
                    {
                        var dObj = SelectDependency(cObj);
                        if (cObj != dObj)
                            return dObj;
                    }
                    return SelectDependency(combinableObj);
                }

            }

            if (obj is PickableObject pickableObject)
            {
                if (!string.IsNullOrEmpty(pickableObject.GetData().Parent))
                {
                    var parent = obj.room.GetObject(pickableObject.GetData().Parent);
                    if (parent != null)
                    {
                        if (parent.IsVisible())
                            return obj;
                        else
                            return SelectDependency(parent);
                    }
                }
            }
            else if (obj is ClickableObject clickable)
            {
                var require = clickable.GetDataProperty<string>("require");
                if (!string.IsNullOrEmpty(require))
                {
                    var allObjects = rooms.SelectMany(r => r.GetObjects()).ToList();
                    var requireObj = allObjects.FirstOrDefault(o => o.name.Equals(require));
                    if (requireObj != null)
                    {
                        return SelectDependency(requireObj);
                    }
                }
            }
            else if (obj is Minigame minigame)
            {
                if (!minigame.isDone)
                    return minigame;
            }

            return null;
        }*/

        public void Quit()
        {
#if EditMode && UNITY_EDITOR
            if (EditMode)
                BuildingBuilder.Instance.CloseRequested();
            else
#endif
                Fail();
        }
        public Room GetRoom(string name)
        {
            var index = rooms.FindIndex(r => r.name.Equals(name));
            if (rooms.Count > index && index > -1)
            {
                return rooms[index];
            }
            return null;
        }
        public RoomObject GetObject(string name)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                var room = rooms[i];
                var obj = room.GetObject(name);
                if (obj != null)
                {
                    return obj;
                }
            }
            return null;
        }

#if EditMode
        public BuildingData GetBuildingData()
        {
            return buildingData;
        }

        /*public void RefreshAllPositions()
        {
            var allObjects = rooms.SelectMany(r => r.GetObjects()).ToList();
            allObjects.ForEach(o => o.GetData().Position = o.transform.localPosition);
            allObjects.ForEach(o => o.GetData().Size = o.GetComponent<RectTransform>().sizeDelta);
        }*/
#endif
    }
}