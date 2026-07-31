using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace Warlords.Models
{
    public class clsItem
    {
        public string Name { get; set; }
        public int Chance { get; set; } // For drop only (Rarity)
        public int Quantity { get; set; }
        public Image Icon { get; set; }

        public clsItem(string name, int chance, int amount, Image icon)
        {
            Name = name;
            Chance = chance;
            Quantity = amount;
            Icon = icon;
        }
    }
}
