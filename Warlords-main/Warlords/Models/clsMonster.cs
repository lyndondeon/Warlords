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

        public enumRarity Rarity { get; set; }
        public int Level { get; set; }

        public Image Portrait { get; set; }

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
        public List<clsItem> Loot { get; set; }
        ////////////////////////////////////

        ///////////////////// DEBUFF /////////////////////

        public bool IsBurning { get; set; }
        public int BurnTurns { get; set; }


        public bool IsFrozen { get; set; }
        public int FreezeTurns { get; set; }


        public bool IsStunned { get; set; }
        public int StunTurns { get; set; }


        public bool IsPoisoned { get; set; }
        public int PoisonTurns { get; set; }
        public int PoisonDamage { get; set; }


        public bool IsBleeding { get; set; }
        public int BleedTurns { get; set; }


        public bool IsUnarmed { get; set; }
        public int UnarmedTurns { get; set; }
        public float OriginalDefense { get; set; }


        public float Shield { get; set; }
        public bool HasShield { get; set; }


        public int ArmorTurns { get; set; }

        public float ArmorBonusDefense { get; set; }
        public int ArmorBonusHP { get; set; }


        public bool IsSlowed { get; set; }
        public int SlowTurns { get; set; }
        public float OriginalSpeed { get; set; }


        public bool IsSpeedBoosted { get; set; }
        public int SpeedBoostTurns { get; set; }
        public float OriginalSpeedBoost { get; set; }


        public bool HasHighMorale { get; set; }
        public int HighMoraleTurns { get; set; }

        public float OriginalAttack { get; set; }
        /*public float OriginalDefense { get; set; }
        public float OriginalSpeed { get; set; }*/

        public int OriginalHP { get; set; }


        //////////////////////////////////////////////////


        public clsMonster(
            string name,
            string definition,
            enumRarity rarity,
            int level,
            Image portrait,

            float attack,
            float defense,
            float speed,
            int hp,
            string damageType,
            int exp,
            List<clsItem> loot,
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
            Portrait = portrait;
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
