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

        public List<clsItemInventory> Inventory { get; set; } = new();

        public int Gold { get; set; } = 0;
        public string Location { get; set; } = "Village";


        public float playerAttack { get; set; }
        public float playerDefense { get; set; }
        public int playerMana { get; set; }
        public float playerSpeed { get; set; }
        public int playerHP { get; set; }

        public string playerDamageType { get; set; }


        public int playerCurrentMana { get; set; }
        public int playerCurrentHP { get; set; }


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

        public int OriginalHP { get; set; }

        //////////////////////////////////////////////////


        public void InitializeStats()
        {
            playerAttack = Character.Attack;
            playerDefense = Character.Defense;
            playerMana = Character.Mana;
            playerSpeed = Character.Speed;
            playerHP = Character.HP;
            playerDamageType = Character.DamageType;
        }

        public void AddItem(string itemName, Image icon, int amount = 1)
        {
            clsItemInventory item = Inventory.Find(x => x.Name == itemName);

            if (item != null)
            {
                item.Quantity += amount;
            }
            else
            {
                Inventory.Add(new clsItemInventory(itemName, icon, amount));
            }
        }
    }

}
