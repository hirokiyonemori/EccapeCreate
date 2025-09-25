using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TweenLib;

namespace RoomScape
{
    public class InventoryObject : ActionObject
    {
        [HideInInspector] public Sprite Icon = null;
        [HideInInspector] public bool Combinable = false;
        [HideInInspector] public string CombinableWith = "";
        [HideInInspector] public string CombinedObjectId = "";
        public event Func<Task> Combining = null;
        public event Action Picked = null;
        private bool isPicked = false;

        protected override void OnDestroy()
        {
            try
            {
                inventory.RemoveObject(this);
                base.OnDestroy();
            }
            catch (Exception e)
            {
            }
        }
        public override void Init(RoomObjectData data)
        {
            base.Init(data);
            string path = objectData.Data.Value<string>("iconPath");
            Icon = AssetsManager.Instance.GetSprite(building.resource, path);
            if (objectData.Data["combinableWith"] != null &&
                objectData.Data["combinedObjectId"] != null)
            {
                Combinable = true;
                CombinableWith = objectData.Data.Value<string>("combinableWith");
                CombinedObjectId = objectData.Data.Value<string>("combinedObjectId");
            }
        }
        public async Task Pick()
        {
            if (isPicked)
                return;
            isPicked = true;
            AudioManager.Instance.PlaySound("Picking");
            var slot = await inventory.AddObject(this);
            Picked?.Invoke();
        }

        public bool IsPicked()
        {
            return isPicked;
        }

        public virtual async Task OnPicking(InventorySlot slot)
        {
            SetVisible(false);
            slot.canvasGroup.alpha = 0;
            slot.canvasGroup.interactable = false;
            var cRoom = room;
            if (cRoom.CombineRoom)
                cRoom = building.GetRoom(cRoom.PreviousRoomName);

            GameObject obj = new GameObject();
            obj.transform.parent = cRoom.container;
            var rectTransform = obj.AddComponent<RectTransform>();
            var canvas = obj.AddComponent<Canvas>();
            canvas.sortingOrder = 32000;
            canvas.overrideSorting = true;
            var img = obj.AddComponent<Image>();
            img.raycastTarget = false;
            img.sprite = Icon;
            rectTransform.sizeDelta = slot.iconImage.GetComponent<RectTransform>().sizeDelta;
            img.preserveAspect = true;
            obj.transform.position = transform.position;
            bool isDone = false;
            obj.transform.DOScale(1, 0.5f).SetEase(TweenEasing.OutElastic).OnComplete(() =>
             {
                 var tween = obj.transform.DOMove(slot.iconImage.transform.position, 1).SetEase(TweenEasing.OutCubic).OnComplete(() =>
                 {
                     isDone = true;
                 });
             });
            while (!isDone)
                await Task.Delay(30);
            Destroy(obj);
            slot.canvasGroup.alpha = 1;
            slot.canvasGroup.interactable = true;
        }

        public async Task<InventoryObject> Combine(InventoryObject obj, Action<InventoryObject> BeforeCombining = null)
        {
            var cobj = await OnCombining(obj);
            if (cobj != null)
            {
                BeforeCombining?.Invoke(cobj);
                obj.SetVisible(false);
                inventory.RemoveObject(this);
                inventory.RemoveObject(obj);
                if (Combining != null)
                    await Combining?.Invoke();
                SetVisible(false);
                cobj.SetVisible(true);
            }
            return cobj;
        }
        protected virtual async Task<InventoryObject> OnCombining(InventoryObject obj)
        {
            var roomObject = building.rooms.SelectMany(r => r.GetObjects()).FirstOrDefault(o => o.Id == CombinedObjectId);
            if (roomObject != null && roomObject is PickableObject inventoryObject)
            {
                return inventoryObject;
            }
            return null;
        }

        public void SelectInInventory()
        {
            var slot = inventory.GetObjectSlot(this);
            if (slot != null)
                slot.Toggle();
        }
    }
}