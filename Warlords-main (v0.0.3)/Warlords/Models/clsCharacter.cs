using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace Warlords.Models
{
    public class clsCharacter
    {
        public string Name { get; set; }

        public string Definiton { get; set; }

        public float Attack { get; set; }
        public float Defense { get; set; }
        public int Mana { get; set; }
        public float Speed { get; set; }
        public int HP { get; set; }
        public Image Portrait { get; set; }

        public string DamageType { get; set; }

        public List<clsSkills> Skills { get; set; }



        public float growthAttack { get; set; }
        public float growthDefense { get; set; }
        public int growthMana { get; set; }
        public float growthSpeed { get; set; }
        public int growthHP { get; set; }


        public clsCharacter(
            string name,
            string definiton,
            float attack,
            float defense,
            int mana,
            float speed,
            int hp,
            string damageType,
            Image portrait,
            List<clsSkills> skills,

            float growthattack,
            float growthdefense,
            int growthmana,
            float growthmpeed,
            int growthhp)
        {
            Name = name;
            Definiton = definiton;
            Attack = attack;
            Defense = defense;
            Mana = mana;
            Speed = speed;
            HP = hp;
            DamageType = damageType;
            Portrait = portrait;
            Skills = skills;

            growthAttack = growthattack;
            growthDefense = growthdefense;
            growthMana = growthmana;
            growthSpeed = growthmpeed;
            growthHP = growthhp;
        }

    }
}
