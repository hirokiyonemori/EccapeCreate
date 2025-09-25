using MoonSharp.Interpreter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoomScape
{
    public class InventoryProxy
    {
        private Script script = null;
        private Inventory inventory = null;
        public InventoryProxy(Script script, Inventory inventory)
        {
            this.script = script;
            this.inventory = inventory;
        }

        public string GetSelectedObject()
        {
            var selected = inventory.GetSelectedObject();
            if (selected != null)
            {
                return selected.name;
            }
            return "";
        }
    }
}