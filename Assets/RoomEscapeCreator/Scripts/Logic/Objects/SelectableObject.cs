using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class SelectableObject : ClickableObject
    {
        public Sprite normalSprite = null;
        public Sprite selectedSprite = null;
        private bool selected = false;
        public bool Selected
        {
            get
            {
                return selected;
            }
            set
            {
                selected = value;
                image.sprite = selected ? selectedSprite : normalSprite;
            }
        }
        protected override void Start()
        {
            if (clickable != null)
            {
                clickable.OnClicked += () =>
                {
#if EditMode
                    if (EditMode)
                        return;
#endif
                    if (HasAnimation())
                        return;

                    if (!isActive)
                        return;

                    Selected = !Selected;
                };
            }

            base.Start();
            normalSprite = image.sprite;

            string path = objectData.Data.Value<string>("secondPath");
            selectedSprite = AssetsManager.Instance.GetSprite(building.resource, path);

            Selected = objectData.Data.Value<bool>("selected");
        }
    }
}