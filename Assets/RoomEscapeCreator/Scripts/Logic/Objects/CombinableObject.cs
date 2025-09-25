using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class CombinableObject : InventoryObject
    {
        [HideInInspector] public string Pickable = "";
        public Image image = null;
        public EmptyEventTrigger clickable = null;
        public GameObject particleContainer = null;
        private bool isDone = false;
        protected override void Start()
        {
            base.Start();
            image.transform.localPosition = Vector3.zero;
            string path = objectData.Data.Value<string>("path");
            image.sprite = AssetsManager.Instance.GetSprite(building.resource, path);

            var rectTransform = GetComponent<RectTransform>();
            rectTransform.localScale = new Vector3(1, 1, 1);

            if (objectData.Data["anchor"] != null)
            {
                Vector4 anchor = objectData.Data.Value<JObject>("anchor").ToObject<Vector4>();
                rectTransform.anchorMin = new Vector2(anchor.x, anchor.y);
                rectTransform.anchorMax = new Vector2(anchor.z, anchor.w);
            }

            if (objectData.Data["preserveAspect"] != null)
                image.preserveAspect = objectData.Data.Value<bool>("preserveAspect");

            if (objectData.Data["pickable"] != null)
            {
                Pickable = objectData.Data.Value<string>("pickable");
            }

            clickable.OnClicked += async () =>
            {
#if EditMode
                if (EditMode)
                    return;
#endif
                if (HasAnimation())
                    return;

                if (isDone)
                    return;

                if (!isActive)
                    return;

                var selectedObj = building.inventory.GetSelectedObject();
                if (selectedObj != null) ;// && selectedObj.Combinable)
                {
                    if (Combinable && CombinableWith == selectedObj.Id)
                    {
                        isDone = true;

                        var room = building.activeRoom;
                        AudioManager.Instance.PlaySound("Combining");
                        await Combine(selectedObj, (newObject) =>
                        {
                            if (!string.IsNullOrWhiteSpace(Pickable))
                            {
                                var pickable = building.rooms.SelectMany(r => r.GetObjects()).FirstOrDefault(o => o.Id == Pickable);
                                if (pickable != null && pickable is InventoryObject obj)
                                {
                                    inventory.RemoveObject(obj);
                                    //obj.SetVisible(false);
                                    obj.Icon = newObject.Icon;
                                    inventory.AddObject(obj);
                                }
                            }
                        });
                        AudioManager.Instance.PlaySound("Combined");
                        particleContainer.gameObject.SetActive(true);
                    }
                }
            };

#if EditMode && UNITY_EDITOR
            clickable.OnRightClicked += () =>
            {
                if (EditMode)
                    BuildingBuilder.Instance.SelectObject(this);
            };
#endif
            RefreshBG(image);
        }
        public bool IsDone()
        {
            return isDone;
        }
        public override async Task OnPicking(InventorySlot slot)
        {
            await base.OnPicking(slot);
        }

        protected override void OnVisibleChanged(bool value)
        {
            base.OnVisibleChanged(value);
        }
    }
}