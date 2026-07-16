using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using Warlords.Models;

namespace Warlords
{
    public partial class frmCharacterCreation : Form
    {
        private List<clsCharacter> characters;
        private int currentIndex = 0;

        public clsCharacter selectedCharacter;

        public frmCharacterCreation()
        {
            InitializeComponent();
        }

        private void frmCharacterCreation_Load(object sender, EventArgs e)
        {
            characters = new List<clsCharacter>()
            {
                clsCharacterStats.CreateAssassin(),
                clsCharacterStats.CreateWarrior(),
                clsCharacterStats.CreateWizard(),
                clsCharacterStats.CreatePriest(),
                clsCharacterStats.CreatePaladin(),
                clsCharacterStats.CreateArcher()
            };

            selectedCharacter = characters[currentIndex];
            DisplayCharacter();
        }

        private void DisplayCharacter()
        {
            lblClass.Text = selectedCharacter.Name;
            lblInfo.Text = selectedCharacter.Definiton;
            lblATK.Text = selectedCharacter.Attack.ToString();
            lblDFN.Text = selectedCharacter.Defense.ToString();
            lblMVS.Text = selectedCharacter.Speed.ToString();
            lblHP.Text = selectedCharacter.HP.ToString();
            lblDmgInput.Text = selectedCharacter.DamageType;

            pbClass.Image = selectedCharacter.Portrait;
        }

        private void btnNextChar_Click(object sender, EventArgs e)
        {
            currentIndex++;

            if (currentIndex >= characters.Count)
                currentIndex = 0;

            selectedCharacter = characters[currentIndex];
            DisplayCharacter();
        }

        private void btnPrevChar_Click(object sender, EventArgs e)
        {
            currentIndex--;

            if (currentIndex < 0)
                currentIndex = characters.Count - 1;

            selectedCharacter = characters[currentIndex];
            DisplayCharacter();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbUsername.Text))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            clsPlayer player = new clsPlayer();

            player.Username = tbUsername.Text;
            player.Character = selectedCharacter;

            player.InitializeStats();

            frmDashboard dashboard = new frmDashboard(player);
            dashboard.Show();

            this.Hide();
        }
    }
}
