using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class ActionObject : RoomObject
    {
        private string action;
        public enum ActionType
        {
            None = 0,
            GotoRoom = 1,
            ShowObject = 2,
            HideObject = 3,
            EndLevel = 4,
            GotoPrevRoom = 5,
            RemoveRoom = 6,
            ActiveObject = 7,
            DeactiveObject = 8,
            PickObject = 9,
        }
        private bool hasRequiredObject = false;
        public bool isActive = true;
        public event Action OnAction = null;

        protected override void Start()
        {
            base.Start();

            if (objectData.Data["action"] != null)
                action = objectData.Data.Value<string>("action");
            if (objectData.Data["deactive"] != null)
                isActive = !objectData.Data.Value<bool>("deactive");
        }
        protected override void OnVisibleChanged(bool value)
        {
            base.OnVisibleChanged(value);
        }

        public void DoAction()
        {
            string requiredItem = "";
            if (objectData.Data["require"] != null)
            {
                if (!hasRequiredObject)
                {
                    requiredItem = objectData.Data.Value<string>("require");
                    if (!string.IsNullOrEmpty(requiredItem))
                    {
                        var selectedObj = inventory.GetSelectedObject();
                        if (selectedObj == null || selectedObj.Id != requiredItem)
                        {
                            UIManager.Instance.ShowMessage(requiredItem + " Required");
                            return;
                        }
                        else
                        {
                            inventory.RemoveObject(selectedObj);
                            selectedObj.SetVisible(false);
                            hasRequiredObject = true;
                        }
                    }
                }
            }
            if (System.Enum.TryParse(action, out ActionType actionType))
            {
                switch (actionType)
                {
                    case ActionType.GotoRoom:
                        if (objectData.Data["roomName"] != null)
                        {
                            var roomName = objectData.Data.Value<string>("roomName");
                            building.ActiveRoom(roomName);
                            building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, r = roomName });
                        }
                        break;
                    case ActionType.GotoPrevRoom:
                        if (building.activeRoom != null)
                        {
                            var room = building.activeRoom;
                            building.ActiveRoom(room.PreviousRoomName);
                            building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, r = room.PreviousRoomName });
                        }
                        break;
                    case ActionType.RemoveRoom:
                        if (objectData.Data["roomName"] != null)
                        {
                            var roomName = objectData.Data.Value<string>("roomName");
                            var room = building.GetRoom(roomName);
                            if (room != null)
                            {
                                building.ActiveRoom(room.PreviousRoomName);
                                room.Remove();
                                building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, r = roomName });
                            }
                        }
                        break;
                    case ActionType.ShowObject:
                        if (objectData.Data["objectId"] != null)
                        {
                            string id = objectData.Data.Value<string>("objectId");
                            var obj = building.GetObject(id);
                            if (obj != null)
                            {
                                if (GetDataProperty<bool>("hideSelf"))
                                    SetVisible(false);
                                obj.SetVisible(true);
                                obj.FadeTo(1, 0);
                                if (!string.IsNullOrWhiteSpace(requiredItem))
                                    inventory.RemoveObject(room.GetObject(requiredItem) as InventoryObject);

                                building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, i = id });
                            }
                        }
                        break;
                    case ActionType.HideObject:
                        if (objectData.Data["objectId"] != null)
                        {
                            string id = objectData.Data.Value<string>("objectId");
                            var obj = building.GetObject(id);
                            if (obj != null)
                            {
                                if (GetDataProperty<bool>("hideSelf"))
                                    SetVisible(false);
                                obj.SetVisible(false);
                                if (!string.IsNullOrWhiteSpace(requiredItem))
                                    inventory.RemoveObject(room.GetObject(requiredItem) as InventoryObject);

                                building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, i = id });
                            }
                        }
                        break;
                    case ActionType.EndLevel:
                        building.Success();

                        building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType });
                        break;
                    case ActionType.ActiveObject:
                        if (objectData.Data["objectId"] != null)
                        {
                            string id = objectData.Data.Value<string>("objectId");
                            var obj = building.GetObject(id);
                            if (obj != null && obj is ActionObject actionObject)
                            {
                                actionObject.SetDataProperty("deactive", false);
                                actionObject.isActive = true;

                                building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, i = id });
                            }
                        }
                        break;
                    case ActionType.DeactiveObject:
                        if (objectData.Data["objectId"] != null)
                        {
                            string id = objectData.Data.Value<string>("objectId");
                            var obj = building.GetObject(id);
                            if (obj != null && obj is ActionObject actionObject)
                            {
                                actionObject.SetDataProperty("deactive", true);
                                actionObject.isActive = false;

                                building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, i = id });
                            }
                        }
                        break;
                    case ActionType.PickObject:
                        if (objectData.Data["objectId"] != null)
                        {
                            string id = objectData.Data.Value<string>("objectId");
                            var obj = building.GetObject(id);
                            if (obj != null && obj is PickableObject pickableObject)
                            {
                                _ = pickableObject.Pick();

                                building.ReportOperation(Building.OperationLog.OperationType.Click, new { t = actionType, i = id });
                            }
                        }
                        break;
                }
                OnAction?.Invoke();
            }
            inventory.DeselectAllSlots();
        }
    }
}