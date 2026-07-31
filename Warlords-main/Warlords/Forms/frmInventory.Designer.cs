namespace Warlords.Forms
{
    partial class frmInventory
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInventory));
            lblTitle = new Label();
            pbClose = new PictureBox();
            label1 = new Label();
            lblGold = new Label();
            panel2 = new Panel();
            btnItemAll = new Button();
            btnItemMaterials = new Button();
            btnItemEquipment = new Button();
            btnItemUsable = new Button();
            flpInventory = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(137, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(150, 33);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Inventory";
            // 
            // pbClose
            // 
            pbClose.Image = (Image)resources.GetObject("pbClose.Image");
            pbClose.Location = new Point(435, 9);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(30, 30);
            pbClose.SizeMode = PictureBoxSizeMode.StretchImage;
            pbClose.TabIndex = 2;
            pbClose.TabStop = false;
            pbClose.Click += pbClose_Click;
            pbClose.MouseEnter += pbClose_MouseEnter;
            pbClose.MouseLeave += pbClose_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(35, 14);
            label1.TabIndex = 3;
            label1.Text = "Gold:";
            // 
            // lblGold
            // 
            lblGold.AutoSize = true;
            lblGold.Location = new Point(44, 6);
            lblGold.Name = "lblGold";
            lblGold.Size = new Size(42, 14);
            lblGold.TabIndex = 4;
            lblGold.Text = "lblGold";
            // 
            // panel2
            // 
            panel2.Controls.Add(lblGold);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(12, 59);
            panel2.Name = "panel2";
            panel2.Size = new Size(116, 25);
            panel2.TabIndex = 5;
            // 
            // btnItemAll
            // 
            btnItemAll.FlatStyle = FlatStyle.Flat;
            btnItemAll.Location = new Point(12, 90);
            btnItemAll.Name = "btnItemAll";
            btnItemAll.Size = new Size(90, 23);
            btnItemAll.TabIndex = 7;
            btnItemAll.Text = "All";
            btnItemAll.UseVisualStyleBackColor = true;
            // 
            // btnItemMaterials
            // 
            btnItemMaterials.FlatStyle = FlatStyle.Flat;
            btnItemMaterials.Location = new Point(107, 90);
            btnItemMaterials.Name = "btnItemMaterials";
            btnItemMaterials.Size = new Size(90, 23);
            btnItemMaterials.TabIndex = 8;
            btnItemMaterials.Text = "Materials";
            btnItemMaterials.UseVisualStyleBackColor = true;
            // 
            // btnItemEquipment
            // 
            btnItemEquipment.FlatStyle = FlatStyle.Flat;
            btnItemEquipment.Location = new Point(206, 90);
            btnItemEquipment.Name = "btnItemEquipment";
            btnItemEquipment.Size = new Size(90, 23);
            btnItemEquipment.TabIndex = 9;
            btnItemEquipment.Text = "Equipment";
            btnItemEquipment.UseVisualStyleBackColor = true;
            // 
            // btnItemUsable
            // 
            btnItemUsable.FlatStyle = FlatStyle.Flat;
            btnItemUsable.Location = new Point(302, 90);
            btnItemUsable.Name = "btnItemUsable";
            btnItemUsable.Size = new Size(90, 23);
            btnItemUsable.TabIndex = 10;
            btnItemUsable.Text = "Usable";
            btnItemUsable.UseVisualStyleBackColor = true;
            // 
            // flpInventory
            // 
            flpInventory.Location = new Point(12, 119);
            flpInventory.Name = "flpInventory";
            flpInventory.Size = new Size(453, 414);
            flpInventory.TabIndex = 11;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Inventory;
            pictureBox1.Location = new Point(105, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // frmInventory
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 545);
            Controls.Add(pictureBox1);
            Controls.Add(flpInventory);
            Controls.Add(btnItemUsable);
            Controls.Add(btnItemEquipment);
            Controls.Add(btnItemMaterials);
            Controls.Add(btnItemAll);
            Controls.Add(panel2);
            Controls.Add(pbClose);
            Controls.Add(lblTitle);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmInventory";
            Text = "frmInventory";
            Load += frmInventory_Load;
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private PictureBox pbClose;
        private Label label1;
        private Label lblGold;
        private Panel panel2;
        private Button btnItemAll;
        private Button btnItemMaterials;
        private Button btnItemEquipment;
        private Button btnItemUsable;
        private FlowLayoutPanel flpInventory;
        private PictureBox pictureBox1;
    }
}