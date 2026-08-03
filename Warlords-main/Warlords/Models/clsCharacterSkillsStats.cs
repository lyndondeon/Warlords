using System;
using System.Collections.Generic;
using System.Text;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsCharacterSkillsStats
    {
        public static List<clsSkills> CreateWizardSkills()
        {
            return new List<clsSkills>()
            {
                new clsSkills()
                {
                    Name = "Fireball",
                    Description = "Launches a blazing fireball.",
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 5,
                    Effect = enumSkillEffects.Burn
                },

                new clsSkills()
                {
                    Name = "Iceball",
                    Description = "Has a chance to freeze the enemy.",
                    Type = enumSkillType.Damage,
                    Damage = 1,
                    ManaCost = 4,
                    Effect = enumSkillEffects.Freeze
                }
            };
        }

        public static List<clsSkills> CreateWarriorSkills()
        {
            return new List<clsSkills>()
            {
                new clsSkills()
                {
                    Name = "Heavy Strike",
                    Description = "Jump and strike enemy.",
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 5,
                    Effect = enumSkillEffects.Stun
                },

                new clsSkills()
                {
                    Name = "Battle Cry",
                    Description = "Lets out a fierce roar to inspire fighting spirit.",
                    Type = enumSkillType.Buff,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = enumSkillEffects.HighMorale
                }
            };
        }

        public static List<clsSkills> CreatePaladinSkills()
        {
            return new List<clsSkills>()
            {
                new clsSkills()
                {
                    Name = "Divine Shield",
                    Description = "Surrounds the body with an invincible holy barrier",
                    Type = enumSkillType.Buff,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = enumSkillEffects.Shield
                },

                new clsSkills()
                {
                    Name = "Smite",
                    Description = "Strikes the enemy with holy justice.",
                    Type = enumSkillType.Damage,
                    Damage = 4,
                    ManaCost = 4,
                    Effect = enumSkillEffects.Damage
                }
            };
        }


        public static List<clsSkills> CreateAssassinSkills()
        {
            return new List<clsSkills>()
            {
                new clsSkills()
                {
                    Name = "Poison Dagger",
                    Description = "Slashes the target with a poisoned blade.",
                    Type = enumSkillType.Damage,
                    Damage = 3,
                    ManaCost = 7,
                    Effect = enumSkillEffects.Poison
                },

                new clsSkills()
                {
                    Name = "Smoke Bomb",
                    Description = "Throws a smoke bomb to confuse opponents.",
                    Type = enumSkillType.Debuff,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = enumSkillEffects.Unarmed
                }
            };
        }

        public static List<clsSkills> CreatePriestSkills()
        {
            return new List<clsSkills>()
            {
                new clsSkills()
                {
                    Name = "Heal",
                    Description = "Restores a wounds with holy magic.",
                    Type = enumSkillType.Heal,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = enumSkillEffects.Heal
                },

                new clsSkills()
                {
                    Name = "Holy Light",
                    Description = "Cast everlasting light",
                    Type = enumSkillType.Heal,
                    Damage = 6,
                    ManaCost = 4,
                    Effect = enumSkillEffects.Damage
                }
            };
        }

        public static List<clsSkills> CreateArcherSkills()
        {
            return new List<clsSkills>()
            {
                new clsSkills()
                {
                    Name = "Quick Shot",
                    Description = "Fires a swift arrow at the target.",
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 5,
                    Effect = enumSkillEffects.Damage
                },

                new clsSkills()
                {
                    Name = "Eagle Eye",
                    Description = "Focuses intensely to improve precision.t",
                    Type = enumSkillType.Damage,
                    Damage = 6,
                    ManaCost =6,
                    Effect = enumSkillEffects.Bleed
                }
            };
        }
    }
}
