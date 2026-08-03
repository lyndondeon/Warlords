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
                    Type = enumSkillType.Damage,
                    Damage = 3,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Body Slam",
                    Description = "Crushes the enemy with its body.",
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Damage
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
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Infectious Claw",
                    Description = "Tears at the enemy with diseased claws.",
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Poison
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
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Howl",
                    Description = "Lets out a chilling howl that boosts its fighting spirit.",
                    Type = enumSkillType.Damage,
                    Damage = 1,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Unarmed//HighMorale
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
                    Type = enumSkillType.Damage,
                    Damage = 5,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Slow
                },

                new clsSkills()
                {
                    Name = "Throwing Knife",
                    Description = "Hurls a hidden dagger from a distance.",
                    Type = enumSkillType.Damage,
                    Damage = 3,
                    ManaCost = 0,
                    Effect = enumSkillEffects.Bleed
                }
            };
        }
    }
}
