using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class CombineMenu : Window
    {
        public EmptyEventTrigger clickable = null;
        [HideInInspector] public InventoryObject inventoryObject = null;
        public Image iconImage = null;
        private bool isDone = false;

        public override void Start()
        {
            base.Start();
            iconImage.sprite = inventoryObject.Icon;
            clickable.OnClicked += async () =>
            {
                var selectedObj = inventoryObject.building.inventory.GetSelectedObject();
                if (selectedObj != null && selectedObj.Combinable)
                {
                    if (inventoryObject.Combinable && inventoryObject.CombinableWith == selectedObj.Id)
                    {
                        Close();
                        await inventoryObject.Combine(selectedObj);
                        isDone = true;
                    }
                }
            };
        }

        public override async Task Closing()
        {
            while (!isDone)
                await Task.Delay(10);
            await base.Closing();
        }
    }
}