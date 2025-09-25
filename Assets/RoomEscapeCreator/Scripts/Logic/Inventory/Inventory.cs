using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace RoomScape
{
    public class Inventory : MonoBehaviour
    {
#if EditMode
        public bool EditMode { get; set; }
#endif
        public InventorySlot slotPrefab = null;
        public Transform slotContainer = null;
        private List<InventorySlot> slots = new List<InventorySlot>();
        public List<InventoryObject> objects = new List<InventoryObject>();

        public async Task<InventorySlot> AddObject(InventoryObject obj)
        {
            var slot = Instantiate(slotPrefab, slotContainer);
            slot.inventory = this;
            slot.inventoryObject = obj;
            slots.Add(slot);
            slot.SetIcon(obj.Icon);
            objects.Add(obj);
            await obj.OnPicking(slot);
            obj.SetVisible(false);
            return slot;
        }
        public void RemoveObject(InventoryObject obj)
        {
            var index = slots.FindIndex(s => s.inventoryObject == obj);
            if (index >= 0)
            {
                var slot = slots[index];
                slots.RemoveAt(index);
                objects.Remove(obj);
                Destroy(slot.gameObject);
            }
        }

        public InventorySlot GetObjectSlot(InventoryObject obj)
        {
            var index = slots.FindIndex(s => s.inventoryObject == obj);
            if (index >= 0)
            {
                return slots[index];
            }
            return null;
        }

        public void DeselectSlot(InventorySlot slot)
        {
            slot.SetSelected(false);

            var selectedObject = slot.inventoryObject;
            if (selectedObject != null && selectedObject is PickableObject pickableObject)
            {
                var room = selectedObject.building.activeRoom;
                if (room != null && room.name == pickableObject.CombineRoom)
                {
                    if (room.CombineRoom)
                    {
                        selectedObject.building.ActiveRoom(room.PreviousRoomName);
                    }
                }
            }
        }
        public void SelectSlot(InventorySlot slot)
        {
            /*var selectedObj = GetSelectedObject();
            if (selectedObj != null && selectedObj.Combinable)
            {
                if (slot.inventoryObject != null)
                {
                    if (slot.inventoryObject.Combinable && selectedObj.CombinableWith == slot.inventoryObject.Id)
                    {
                        _ = selectedObj.Combine(slot.inventoryObject);
                    }
                }
            }*/
            for (int i = 0; i < slots.Count; i++)
            {
                var s = slots[i];
                s.SetSelected(s == slot);
            }

            var selectedObj = GetSelectedObject();
            if (selectedObj != null && selectedObj is PickableObject pickableObject && !string.IsNullOrWhiteSpace(pickableObject.CombineRoom))
            {
                var activeRoom = selectedObj.building.activeRoom;
                if (!activeRoom.CombineRoom)
                {
                    if (activeRoom.name != pickableObject.CombineRoom)
                    {
                        var room = selectedObj.building.ActiveRoom(pickableObject.CombineRoom);
                        if (room != null)
                        {
                            room.CombineRoom = true;
                            room.CombineRoomInitializer = selectedObj.name;
                            room.PreviousRoomName = activeRoom.name;
                            room.prevRoomButton.gameObject.SetActive(true);
                        }
                    }
                }
            }
        }

        public void DeselectAllSlots()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                slot.SetSelected(false);
            }
        }

        public void OnSlotSelected(InventorySlot selected)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot != selected)
                    slot.SetSelected(false);
            }
        }

        public InventoryObject GetSelectedObject()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.selected)
                    return slot.inventoryObject;
            }
            return null;
        }

        public bool ExistsObject(string id)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.inventoryObject != null)
                {
                    if (slot.inventoryObject.Id == id)
                        return true;
                }
            }
            return false;
        }
        public InventoryObject GetObject(string id)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.inventoryObject != null)
                {
                    if (slot.inventoryObject.Id == id)
                        return slot.inventoryObject;
                }
            }
            return null;
        }
    }
}