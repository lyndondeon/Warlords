using System;
using System.Collections.Generic;
using System.Text;

namespace Warlords.Models
{
    public class clsMonsterDropsStats
    {
        public static List<clsItem> CreateSlimeDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Slime Eye", 35, 1, Properties.Resources.Inventory),
                new clsItem("Slime Gel", 65, 1, Properties.Resources.Inventory),
                new clsItem("Slime Heart", 5, 1, Properties.Resources.Inventory)
            };
        }

        public static List<clsItem> CreateZombieDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Rotten Flesh", 60, 1, Properties.Resources.Inventory),
                new clsItem("Zombie Bone", 30, 1 ,Properties.Resources.Inventory),
                new clsItem("Zombie Heart", 3, 1, Properties.Resources.Inventory)
            };
        }

        public static List<clsItem> CreateBanditDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Cloth", 60, 2, Properties.Resources.Inventory),
                new clsItem("Dagger", 15, 1, Properties.Resources.Inventory),
                new clsItem("Bandit Mask", 5, 1, Properties.Resources.Inventory)
            };
        }

        public static List<clsItem> CreateWolfDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Fur", 50, 2, Properties.Resources.Inventory),
                new clsItem("Wolf Fang", 20, 1, Properties.Resources.Inventory),
                new clsItem("Sharp Claw", 10, 1, Properties.Resources.Inventory)
            };
        }
    }
}
