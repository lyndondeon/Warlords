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
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.Burn
                },

                new clsSkills()
                {
                    Name = "Iceball",
                    Description = "Has a chance to freeze the enemy.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 1,
                    ManaCost = 4,
                    Effect = clsEnumSkillEffects.Freeze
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
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.Stun
                },

                new clsSkills()
                {
                    Name = "Battle Cry",
                    Description = "Lets out a fierce roar to inspire fighting spirit.",
                    Type = clsEnumSkillType.Buff,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.HighMorale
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
                    Type = clsEnumSkillType.Buff,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.Shield
                },

                new clsSkills()
                {
                    Name = "Smite",
                    Description = "Strikes the enemy with holy justice.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 4,
                    ManaCost = 4,
                    Effect = clsEnumSkillEffects.Damage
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
                    Type = clsEnumSkillType.Damage,
                    Damage = 3,
                    ManaCost = 7,
                    Effect = clsEnumSkillEffects.Poison
                },

                new clsSkills()
                {
                    Name = "Smoke Bomb",
                    Description = "Throws a smoke bomb to confuse opponents.",
                    Type = clsEnumSkillType.Debuff,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.Unarmed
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
                    Type = clsEnumSkillType.Heal,
                    Damage = 0,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.Heal
                },

                new clsSkills()
                {
                    Name = "Holy Light",
                    Description = "Cast everlasting light",
                    Type = clsEnumSkillType.Heal,
                    Damage = 6,
                    ManaCost = 4,
                    Effect = clsEnumSkillEffects.Damage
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
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 5,
                    Effect = clsEnumSkillEffects.Damage
                },

                new clsSkills()
                {
                    Name = "Eagle Eye",
                    Description = "Focuses intensely to improve precision.t",
                    Type = clsEnumSkillType.Damage,
                    Damage = 6,
                    ManaCost =6,
                    Effect = clsEnumSkillEffects.Bleed
                }
            };
        }
    }
}
