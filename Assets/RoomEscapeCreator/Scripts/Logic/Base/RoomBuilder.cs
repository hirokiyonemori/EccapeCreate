using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class RoomBuilder : MonoBehaviour
    {
        public Room RoomPrefab_Landscape = null;
        public Room RoomPrefab_Portrait = null;
        public RoomObjectBuilder ObjectBuilder = null;

        void Awake()
        {
        }

        public void CreateRoom(Building building, Room.RoomData roomData)
        {
            var script = AssetsManager.Instance.GetScript(building.resource, roomData.Script);
            if (script != null)
                roomData.ScriptData = script.text;

            bool usePortrait = Screen.width < Screen.height;

            var room = Instantiate(usePortrait ? RoomPrefab_Portrait : RoomPrefab_Landscape, building.container);
            room.Init(roomData);
            var objects = new List<RoomObject>();
            for (int j = 0; j < roomData.Objects.Count; j++)
            {
                var objData = roomData.Objects[j];
                var obj = ObjectBuilder.CreateObject(room, objData);
                objects.Add(obj);
            }
            room.OnLoaded();
            for (int j = 0; j < objects.Count; j++)
            {
                objects[j].OnLoaded();
            }
        }
    }
}