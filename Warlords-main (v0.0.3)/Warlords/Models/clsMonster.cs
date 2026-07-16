using System;
using System.Collections.Generic;
using System.Text;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsMonster
    {
        ////////////// COMBAT //////////////
        public string Name { get; set; }

        public string Definition { get; set; }

        public clsEnumRarity Rarity { get; set; }
        public int Level { get; set; }
        ////////////////////////////////////

        ////////////// COMBAT //////////////
        public float Attack { get; set; }
        public float Defense { get; set; }
        public float Speed { get; set; }
        public int HP { get; set; }
        public string DamageType { get; set; }

        public List<clsSkills> Skills { get; set; }



        public float growthMonsterAttack { get; set; }
        public float growthMonsterDefense { get; set; }
        public float growthMonsterSpeed { get; set; }
        public float growthMonsterHP { get; set; }

        public int monsterCurrentHP { get; set; }



        ////////////////////////////////////

        ///////////// OTHERS //////////////
        public int Experience { get; set; }
        public string Loot { get; set; }
        ////////////////////////////////////


        public clsMonster(
            string name,
            string definition,
            clsEnumRarity rarity,
            int level,
            float attack,
            float defense,
            float speed,
            int hp,
            string damageType,
            int exp,
            string loot,
            List<clsSkills> skills,


            float gmonsterAttack,
            float gmonsterDefense,
            float gmonsterSpeed,
            int gmonsterHP)
        {
            Name = name;
            Definition = definition;
            Rarity = rarity;
            Level = level;
            Attack = attack;
            Defense = defense;
            Speed = speed;
            HP = hp;
            DamageType = damageType;
            Experience = exp;
            Loot = loot;
            Skills = skills;


            this.growthMonsterAttack = gmonsterAttack;
            this.growthMonsterDefense = gmonsterDefense;
            this.growthMonsterSpeed = gmonsterSpeed;
            this.growthMonsterHP = gmonsterHP;
        }

    }
}
