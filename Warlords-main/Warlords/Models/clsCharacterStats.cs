using System;
using System.Collections.Generic;
using System.Text;

namespace Warlords.Models
{
    public class clsCharacterStats
    {
        public static clsCharacter CreateWizard()
        {
            return new clsCharacter(
                "Wizard",
                "A swift melee fighter who excels at critical strikes and high agility.",
                35, // Base Attack
                5,  // Base Defense
                20, // Base Mana
                5, // Base Speed
                100, // Base HP
                "Magic",
                clsGameImages.Characters.Wizard,
                clsCharacterSkillsStats.CreateWizardSkills(),

                3, // Growth Attack
                3, // Growth Defense
                2, // Growth Mana
                2, // Growth Speed
                2 // Growth HP
                );
        }

        public static clsCharacter CreateWarrior()
        {
            return new clsCharacter(
                "Warrior",
                "A durable frontline fighter with high health and powerful physical attacks.",
                17, // Base Attack
                15, // Base Defense
                20, // Base Mana
                3, // Base Speed
                100, // Base HP
                "Physical",
                clsGameImages.Characters.Warrior,
                clsCharacterSkillsStats.CreateWarriorSkills(),

                3, // Growth Attack
                2, // Growth Defense
                2, // Growth Mana
                2, // Growth Speed
                3 // Growth HP
                );
        }

        public static clsCharacter CreatePaladin()
        {
            return new clsCharacter(
                "Paladin",
                "A holy knight with strong defense who protects allies and smites enemies.",
                10, // Base Attack
                17, // Base Defense
                20, // Base Mana
                3, // Base Speed
                100, // Base HP
                "Magic",
                clsGameImages.Characters.Paladin,
                clsCharacterSkillsStats.CreatePaladinSkills(),

                3, // Growth Attack
                2, // Growth Defense
                2, // Growth Mana
                2, // Growth Speed
                3 // Growth HP
                );
        }

        public static clsCharacter CreateAssassin()
        {
            return new clsCharacter(
                "Assassin",
                "A swift melee fighter who excels at critical strikes and high agility.",
                15, // Base Attack
                5, // Base Defense
                20, // Base Mana
                200, // Base Speed
                100, // Base HP
                "Physical",
                clsGameImages.Characters.Assassin,
                clsCharacterSkillsStats.CreateAssassinSkills(),

                3, // Growth Attack
                2, // Growth Defense
                2, // Growth Mana
                3, // Growth Speed
                2 // Growth HP
                );
        }

        public static clsCharacter CreatePriest()
        {
            return new clsCharacter(
                "Priest",
                "A support class that heals allies and uses holy magic against foes.",
                10, // Base Attack
                15, // Base Defense
                20, // Base Mana
                5, // Base Speed
                100, // Base HP
                "Magic",
                clsGameImages.Characters.Priest,
                clsCharacterSkillsStats.CreatePriestSkills(),

                3, // Growth Attack
                2, // Growth Defense
                2, // Growth Mana
                2, // Growth Speed
                3 // Growth HP
                );
        }

        public static clsCharacter CreateArcher()
        {
            return new clsCharacter(
                "Archer",
                "A ranged attacker who defeats enemies from a safe distance with precise shots.",
                25, // Base Attack
                5, // Base Defense
                20, // Base Mana
                15,// Base Speed
                100, // Base HP
                "Physical",
                clsGameImages.Characters.Archer,
                clsCharacterSkillsStats.CreateArcherSkills(),

                3, // Growth Attack
                2, // Growth Defense
                2, // Growth Mana
                3, // Growth Speed
                2); // Growth HP

        }
    }
}
