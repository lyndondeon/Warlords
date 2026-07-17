using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Warlords
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnAccCreation_Click(object sender, EventArgs e)
        {
            this.Hide();

            frmCharacterCreation newCharacter = new frmCharacterCreation();
            newCharacter.ShowDialog();
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pbClose_MouseEnter_1(object sender, EventArgs e)
        {
            pbClose.Size = new Size(30, 30);
            pbClose.Location = new Point(pbClose.Left - 1, pbClose.Top - 1);
        }

        private void pbClose_MouseLeave_1(object sender, EventArgs e)
        {
            pbClose.Size = new Size(26, 26);
            pbClose.Location = new Point(pbClose.Left + 1, pbClose.Top + 1);
        }
    }
}
