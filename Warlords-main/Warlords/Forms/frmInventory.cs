using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using Warlords.Models;

namespace Warlords.Forms
{
    public partial class frmInventory : Form
    {
        private clsPlayer player;

        public frmInventory(clsPlayer player)
        {
            InitializeComponent();
            this.player = player;
        }

        private void frmInventory_Load(object sender, EventArgs e)
        {
            flpInventory.Controls.Clear();

            foreach (clsItemInventory item in player.Inventory)
            {
                ucInventorySlot slot = new ucInventorySlot();

                slot.SetItem(item);

                flpInventory.Controls.Add(slot);
            }

        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pbClose_MouseEnter(object sender, EventArgs e)
        {
            pbClose.Size = new Size(33, 33);
            pbClose.Location = new Point(pbClose.Left - 1, pbClose.Top - 1);
        }

        private void pbClose_MouseLeave(object sender, EventArgs e)
        {
            pbClose.Size = new Size(30, 30);
            pbClose.Location = new Point(pbClose.Left + 1, pbClose.Top + 1);
        }

        private void panel15_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }
}
