using System;
using System.Collections.Generic;
using System.Text;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsMonsterSkillsStats
    {
        public static List<clsSkills> CreateSlimeSkills()
        {
            return new List<clsSkills>
            {
                new clsSkills()
                {
                    Name = "Slime Splash",
                    Description = "Throws sticky slime.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 3,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Body Slam",
                    Description = "Crushes the enemy with its body.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Damage
                }
            };
        }

        public static List<clsSkills> CreateZombieSkills()
        {
            return new List<clsSkills>
            {
                new clsSkills()
                {
                    Name = "Rotting Bite",
                    Description = "Bites the target with decaying jaws.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Infectious Claw",
                    Description = "Tears at the enemy with diseased claws.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Poison
                }
            };
        }

        public static List<clsSkills> CreateWolfSkills()
        {
            return new List<clsSkills>
            {
                new clsSkills()
                {
                    Name = "Savage Bite",
                    Description = "Lunges forward with powerful fangs.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Howl",
                    Description = "Lets out a chilling howl that boosts its fighting spirit.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 1,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Unarmed//HighMorale
                }
            };
        }

        public static List<clsSkills> CreateBanditSkills()
        {
            return new List<clsSkills>
            {
                new clsSkills()
                {
                    Name = "Quick Slash",
                    Description = "Strikes swiftly with a sharp blade.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Throwing Knife",
                    Description = "Hurls a hidden dagger from a distance.",
                    Type = clsEnumSkillType.Damage,
                    Damage = 3,
                    ManaCost = 0,
                    Effect = clsEnumSkillEffects.Bleed
                }
            };
        }
    }
}
