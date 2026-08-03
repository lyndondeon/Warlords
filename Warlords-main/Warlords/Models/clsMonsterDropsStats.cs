using System;
using System.Collections.Generic;
using System.Text;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsMonsterDropsStats
    {
        public static List<clsItem> CreateSlimeDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Slime Eye", enumMonsterDropType.Main, 1, Properties.Resources.Inventory),
                new clsItem("Slime Gel", enumMonsterDropType.Secondary, 1, Properties.Resources.Inventory),
                new clsItem("Slime Heart", enumMonsterDropType.Tertiary, 1, Properties.Resources.Inventory),
                new clsItem("Sticky Slime Card", enumMonsterDropType.Card, 1, Properties.Resources.Inventory)
            };
        }

        public static List<clsItem> CreateZombieDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Rotten Flesh", enumMonsterDropType.Main, 1, Properties.Resources.Inventory),
                new clsItem("Zombie Bone", enumMonsterDropType.Secondary, 1 ,Properties.Resources.Inventory),
                new clsItem("Zombie Heart", enumMonsterDropType.Tertiary, 1, Properties.Resources.Inventory),
                new clsItem("Zombie Head Card", enumMonsterDropType.Card, 1, Properties.Resources.Inventory)
            };
        }

        public static List<clsItem> CreateBanditDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Cloth", enumMonsterDropType.Main, 1, Properties.Resources.Inventory),
                new clsItem("Dagger", enumMonsterDropType.Secondary, 1, Properties.Resources.Inventory),
                new clsItem("Bandit Mask", enumMonsterDropType.Tertiary, 1, Properties.Resources.Inventory),
                new clsItem("Crazy Bandit Card", enumMonsterDropType.Card, 1, Properties.Resources.Inventory)
            };
        }

        public static List<clsItem> CreateWolfDrops()
        {
            return new List<clsItem>()
            {
                new clsItem("Fur", enumMonsterDropType.Main, 1, Properties.Resources.Inventory),
                new clsItem("Wolf Fang", enumMonsterDropType.Secondary, 1, Properties.Resources.Inventory),
                new clsItem("Sharp Claw", enumMonsterDropType.Tertiary, 1, Properties.Resources.Inventory),
                new clsItem("Wild Wolf Card", enumMonsterDropType.Card, 1, Properties.Resources.Inventory)

            };
        }
    }
}
