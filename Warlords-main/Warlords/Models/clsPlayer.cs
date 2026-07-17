using System;
using System.Collections.Generic;
using System.Text;

namespace Warlords.Models
{
    public class clsPlayer
    {
        public string Username { get; set; }

        public clsCharacter Character { get; set; }

        public int Level { get; set; } = 1;
        public int CurrentExp { get; set; } = 0;

        public int RequiredExp
        {
            get
            {
                return Level * 100;
            }
        }



        public int Gold { get; set; } = 100;
        public string Location { get; set; } = "Village";


        public float playerAttack { get; set; }
        public float playerDefense { get; set; }
        public int playerMana { get; set; }
        public float playerSpeed { get; set; }
        public int playerHP { get; set; }

        public string playerDamageTyoe { get; set; }


        public int playerCurrentMana { get; set; } = 100;
        public int playerCurrentHP { get; set; }


        public void InitializeStats()
        {
            playerAttack = Character.Attack;
            playerDefense = Character.Defense;
            playerMana = Character.Mana;
            playerSpeed = Character.Speed;
            playerHP = Character.HP;
            playerDamageTyoe = Character.DamageType;
        }
    }

}
