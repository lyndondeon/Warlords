using System;
using System.Collections.Generic;
using System.Text;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsMonsterStats
    {
        public static List<clsMonster> GetAllMonsters()
        {
            return new List<clsMonster>()
            {
                CreateSlime(),
                CreateZombie(),
                CreateBandits(),
                CreateWolf(),
            };
        }


        public static clsMonster CreateSlime()
        {
            return new clsMonster(
                "Slime",
                "A weak gelatinous creature that lurks in the wild.",
                enumRarity.Common,
                1, // Level
                clsGameImages.Monsters.Slime,
                2, // Base Attack
                2, // Base Defense
                3, // Base Speed
                100, // Base HP
                "Magic",
                2, // Exp
                clsMonsterDropsStats.CreateSlimeDrops(),
                clsMonsterSkillsStats.CreateSlimeSkills(),

                2, // Growth Attack
                2, // Growth Defense
                2, // Growth Speed
                2); // Growth HP
                
        }

        public static clsMonster CreateZombie()
        {
            return new clsMonster(
                "Zombie",
                "A mindless corpse that wanders in search of prey.",
                enumRarity.Common,
                1,
                clsGameImages.Monsters.Zombie,
                3,
                5,
                3,
                100,
                "Physical",
                1,
                clsMonsterDropsStats.CreateZombieDrops(),
                clsMonsterSkillsStats.CreateZombieSkills(),

                2, // Growth Attack
                2, // Growth  Defense
                2, // Growth Speed
                2); // Growth HP
        }

        public static clsMonster CreateWolf()
        {
            return new clsMonster(
                "Wolf",
                "A wild beast that attacks with speed and sharp fangs.",
                enumRarity.Common,
                1,
                clsGameImages.Monsters.Wolf,
                4,
                3,
                6,
                100,
                "Physical",
                1,
                clsMonsterDropsStats.CreateWolfDrops(),
                clsMonsterSkillsStats.CreateWolfSkills(),

                2, // Growth Attack
                2, // Growth  Defense
                2, // Growth Speed
                2); // Growth HP
        }

        public static clsMonster CreateBandits()
        {
            return new clsMonster(
                "Bandit",
                "Outlaws who ambush travelers for gold and supplies.",
                enumRarity.Common,
                1,
                clsGameImages.Monsters.Bandit,
                6,
                4,
                5,
                100,
                "Physical",
                1,
                clsMonsterDropsStats.CreateBanditDrops(),
                clsMonsterSkillsStats.CreateBanditSkills(),

                2, // Growth Attack
                2, // Growth  Defense
                2, // Growth Speed
                2); // Growth HP
        }

    }
}
