namespace Warlords.Forms
{
    partial class ucInventorySlot
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblItemQuantity = new Label();
            pbItemIcon = new PictureBox();
            pnlItemSlot = new Panel();
            lblItemName = new Label();
            ((System.ComponentModel.ISupportInitialize)pbItemIcon).BeginInit();
            pnlItemSlot.SuspendLayout();
            SuspendLayout();
            // 
            // lblItemQuantity
            // 
            lblItemQuantity.AutoSize = true;
            lblItemQuantity.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemQuantity.Location = new Point(47, 55);
            lblItemQuantity.Name = "lblItemQuantity";
            lblItemQuantity.Size = new Size(27, 14);
            lblItemQuantity.TabIndex = 0;
            lblItemQuantity.Text = "x99";
            // 
            // pbItemIcon
            // 
            pbItemIcon.Location = new Point(9, 4);
            pbItemIcon.Name = "pbItemIcon";
            pbItemIcon.Size = new Size(65, 65);
            pbItemIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pbItemIcon.TabIndex = 1;
            pbItemIcon.TabStop = false;
            // 
            // pnlItemSlot
            // 
            pnlItemSlot.BackColor = SystemColors.ActiveBorder;
            pnlItemSlot.Controls.Add(lblItemName);
            pnlItemSlot.Controls.Add(lblItemQuantity);
            pnlItemSlot.Controls.Add(pbItemIcon);
            pnlItemSlot.Location = new Point(0, 0);
            pnlItemSlot.Name = "pnlItemSlot";
            pnlItemSlot.Size = new Size(84, 84);
            pnlItemSlot.TabIndex = 2;
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Location = new Point(22, 70);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(38, 14);
            lblItemName.TabIndex = 2;
            lblItemName.Text = "Name";
            // 
            // ucInventorySlot
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlItemSlot);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ucInventorySlot";
            Size = new Size(84, 84);
            ((System.ComponentModel.ISupportInitialize)pbItemIcon).EndInit();
            pnlItemSlot.ResumeLayout(false);
            pnlItemSlot.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblItemQuantity;
        private PictureBox pbItemIcon;
        private Panel pnlItemSlot;
        private Label lblItemName;
    }
}
