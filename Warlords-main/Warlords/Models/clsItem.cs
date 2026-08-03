using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsItem
    {
        public string Name { get; set; }
        public enumMonsterDropType DropType { get; set; }
        public int Quantity { get; set; }
        public Image Icon { get; set; }

        public clsItem(
            string name,
            enumMonsterDropType dropType,
            int amount, 
            Image icon)
        {
            Name = name;
            DropType = dropType;
            Quantity = amount;
            Icon = icon;
        }
    }
}
