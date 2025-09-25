using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class PictureProxy : RoomObjectProxy
    {
        private Picture picture = null;
        public Color color
        {
            get
            {
                return picture.image.color;
            }
            set
            {
                picture.image.color = value;
            }
        }
        public PictureProxy(Script script, Picture obj) : base(script, obj)
        {
            this.picture = obj;
        }

        public void SetPicture(string path)
        {
            picture.image.sprite = AssetsManager.Instance.GetSprite(picture.building.resource, path);
        }

        public void SetNativeSize()
        {
            var roomSize = picture.room.GetComponent<RectTransform>().sizeDelta;
            var roomBGScale = picture.room.image.sprite.rect.size;
            var scale = roomSize.y / roomBGScale.y;

            if (picture.image.sprite != null)
                picture.GetComponent<RectTransform>().sizeDelta = picture.image.sprite.rect.size * scale;
        }
    }
}