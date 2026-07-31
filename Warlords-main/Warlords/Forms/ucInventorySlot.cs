using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Warlords.Models;

namespace Warlords.Forms
{
    public partial class ucInventorySlot : UserControl
    {
        public ucInventorySlot()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ItemName { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image ItemIcon
        {
            get => pbItemIcon.Image;
            set => pbItemIcon.Image = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Quantity
        {
            get
            {
                return int.Parse(lblItemQuantity.Text.Replace("x", ""));
            }
            set
            {
                lblItemQuantity.Text = $"x{value}";
            }
        }

        public void SetItem(clsItemInventory item)
        {
            pbItemIcon.Image = item.Icon;
            lblItemName.Text = item.Name;
            lblItemQuantity.Text = "x" + item.Quantity;
        }


    }
}
