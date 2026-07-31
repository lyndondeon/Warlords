using System;
using System.Collections.Generic;
using System.Text;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsItemInventory
    {
        public string Name { get; set; }

        public Image Icon { get; set; }

        public int Quantity { get; set; }

        public clsEnumRarity Rarity { get; set; }

        public clsItemInventory(string name, Image icon, int quantity)
        {
            Name = name;
            Icon = icon;
            Quantity = quantity;
        }
    }
}
