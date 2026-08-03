using System;
using System.Collections.Generic;
using System.Text;

namespace Warlords.Models
{
    public class clsGameImages
    {
        private static Image LoadImage(string folder, string fileName)
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "Resources",
                folder,
                fileName
            );

            if (!File.Exists(path))
                throw new FileNotFoundException(
                    $"Image not found: {path}"
                );

            return Image.FromFile(path);
        }

        public static class Monsters
        {
            public static Image Slime =>
                LoadImage("Monsters", "Slime.png");

            public static Image Zombie =>
                LoadImage("Monsters", "Zombie.png");
            public static Image Bandit =>
                LoadImage("Monsters", "Bandit.png");
            public static Image Wolf =>
                LoadImage("Monsters", "Wolf.png");
        }

        public static class Characters
        {
            public static Image Archer =>
                LoadImage("Characters", "Archer.png");

            public static Image Assassin =>
                LoadImage("Characters", "Assassin.png");

            public static Image Paladin =>
                LoadImage("Characters", "Paladin.png");

            public static Image Priest =>
                LoadImage("Characters", "Priest.png");

            public static Image Warrior =>
                LoadImage("Characters", "Warrior.png");

            public static Image Wizard =>
                LoadImage("Characters", "Wizard.png");
        }

        public static class Items
        {
            public static Image SlimeEye =>
                LoadImage("Items", "SlimeEye.png");
        }
    }

}
