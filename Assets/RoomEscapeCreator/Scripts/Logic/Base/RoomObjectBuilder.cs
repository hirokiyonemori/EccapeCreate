using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class RoomObjectBuilder : MonoBehaviour
    {
        public static RoomObjectBuilder Instance = null;
        public List<RoomObject> Objects = null;
        private Dictionary<string, RoomObject> ObjectsDic = null;

        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);

            if (ObjectsDic == null)
            {
                ObjectsDic = new Dictionary<string, RoomObject>();
                for (int i = 0; i < Objects.Count; i++)
                {
                    var prefab = Objects[i];
                    ObjectsDic.Add(prefab.Type, prefab);
                }
            }
        }

        public RoomObject CreateObject(Room room, RoomObject.RoomObjectData data)
        {
            if (ObjectsDic.TryGetValue(data.Type, out RoomObject prefab))
            {
                var obj = Instantiate(prefab, room.container);
                obj.transform.localPosition = data.Position;
                obj.Init(data);
                return obj;
            }
            else
            {
                Debug.LogError("Room Object not found: " + data.Type);
            }
            return null;
        }
    }
}