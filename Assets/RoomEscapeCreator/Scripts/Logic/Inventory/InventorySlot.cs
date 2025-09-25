using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class InventorySlot : MonoBehaviour
    {
        public CanvasGroup canvasGroup = null;
        [HideInInspector] public Inventory inventory = null;
        [HideInInspector] public InventoryObject inventoryObject = null;
        public Image iconImage = null;
        public EmptyEventTrigger clickable = null;
        public Image selectedBG = null;
        [HideInInspector] public bool selected = false;
        void Start()
        {
            clickable.OnClicked += () =>
            {
#if EditMode
                if (inventory.EditMode)
                    return;
#endif
                Toggle();
            };
        }

        public void SetIcon(Sprite icon)
        {
            iconImage.sprite = icon;
        }

        public void SetSelected(bool value) //dont call it, its called by inventorySlot
        {
            selected = value;
            selectedBG.gameObject.SetActive(value);
        }

        public void Toggle()
        {
            if (selected)
                inventory.DeselectSlot(this);
            else
                inventory.SelectSlot(this);
        }
    }
}