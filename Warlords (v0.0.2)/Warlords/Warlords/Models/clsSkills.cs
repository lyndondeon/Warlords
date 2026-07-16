using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms.VisualStyles;
using Warlords.Enum;

namespace Warlords.Models
{
    public class clsSkills
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public clsEnumSkillType Type { get; set; }
        public clsEnumSkillEffects Effect { get; set; }
        public int Damage { get; set; }
        public int ManaCost { get; set; }

    }
}
