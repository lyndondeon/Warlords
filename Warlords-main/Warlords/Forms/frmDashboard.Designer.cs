namespace Warlords
{
    partial class frmDashboard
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            panel1 = new Panel();
            lblplayerExp = new Label();
            lblGold = new Label();
            label99 = new Label();
            label4 = new Label();
            lblTitle = new Label();
            label1 = new Label();
            lblplayerLevel = new Label();
            pbarLevel = new ProgressBar();
            panel5 = new Panel();
            label8 = new Label();
            label3 = new Label();
            lblplayerMana = new Label();
            pbarMana = new ProgressBar();
            lblplayerHP = new Label();
            pbarHP = new ProgressBar();
            lblUsername = new Label();
            pbCharacter = new PictureBox();
            panel6 = new Panel();
            lblplayerSpeed = new Label();
            label19 = new Label();
            lblplayerDefense = new Label();
            lblplayerAttack = new Label();
            label16 = new Label();
            label18 = new Label();
            pbClose = new PictureBox();
            btnOp3 = new Button();
            panel4 = new Panel();
            label6 = new Label();
            lbActionLogs = new ListBox();
            rtbEventLogs = new RichTextBox();
            btnOp4 = new Button();
            btnOp2 = new Button();
            btnOp1 = new Button();
            btnExplore = new Button();
            pnlmonsterInfo = new Panel();
            lblmonsterLevel = new Label();
            label27 = new Label();
            panel7 = new Panel();
            label10 = new Label();
            lblmonsterSpeed = new Label();
            label20 = new Label();
            lblmonsterDefense = new Label();
            lblmonsterHP = new Label();
            lblmonsterAttack = new Label();
            label25 = new Label();
            label26 = new Label();
            pbarMonster = new ProgressBar();
            label11 = new Label();
            lblmonsterRarity = new Label();
            lblmonsterName = new Label();
            label7 = new Label();
            label2 = new Label();
            pbEnemy = new PictureBox();
            tmrMonsterAttack = new System.Windows.Forms.Timer(components);
            pbInventory = new PictureBox();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCharacter).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            panel4.SuspendLayout();
            pnlmonsterInfo.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbEnemy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbInventory).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblplayerExp);
            panel1.Controls.Add(lblGold);
            panel1.Controls.Add(label99);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblplayerLevel);
            panel1.Controls.Add(pbarLevel);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(pbCharacter);
            panel1.Location = new Point(12, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 164);
            panel1.TabIndex = 0;
            // 
            // lblplayerExp
            // 
            lblplayerExp.AutoSize = true;
            lblplayerExp.Location = new Point(144, 86);
            lblplayerExp.Name = "lblplayerExp";
            lblplayerExp.Size = new Size(38, 14);
            lblplayerExp.TabIndex = 21;
            lblplayerExp.Text = "label5";
            // 
            // lblGold
            // 
            lblGold.AutoSize = true;
            lblGold.Location = new Point(216, 112);
            lblGold.Name = "lblGold";
            lblGold.Size = new Size(31, 14);
            lblGold.TabIndex = 20;
            lblGold.Text = "Gold";
            // 
            // label99
            // 
            label99.AutoSize = true;
            label99.Location = new Point(176, 112);
            label99.Name = "label99";
            label99.Size = new Size(35, 14);
            label99.TabIndex = 19;
            label99.Text = "Gold:";
            label99.Click += label99_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(4, 112);
            label4.Name = "label4";
            label4.Size = new Size(35, 14);
            label4.TabIndex = 18;
            label4.Text = "Title:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(45, 112);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(48, 14);
            lblTitle.TabIndex = 17;
            lblTitle.Text = "Newbie";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 86);
            label1.Name = "label1";
            label1.Size = new Size(39, 14);
            label1.TabIndex = 16;
            label1.Text = "Level:";
            // 
            // lblplayerLevel
            // 
            lblplayerLevel.AutoSize = true;
            lblplayerLevel.Location = new Point(52, 86);
            lblplayerLevel.Name = "lblplayerLevel";
            lblplayerLevel.Size = new Size(28, 14);
            lblplayerLevel.TabIndex = 15;
            lblplayerLevel.Text = "999";
            // 
            // pbarLevel
            // 
            pbarLevel.Location = new Point(4, 82);
            pbarLevel.Name = "pbarLevel";
            pbarLevel.Size = new Size(339, 21);
            pbarLevel.TabIndex = 14;
            // 
            // panel5
            // 
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(label8);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(lblplayerMana);
            panel5.Controls.Add(pbarMana);
            panel5.Controls.Add(lblplayerHP);
            panel5.Controls.Add(pbarHP);
            panel5.Controls.Add(lblUsername);
            panel5.Location = new Point(72, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(271, 77);
            panel5.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(137, 58);
            label8.Name = "label8";
            label8.Size = new Size(72, 14);
            label8.TabIndex = 13;
            label8.Text = "Mana Points";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 58);
            label3.Name = "label3";
            label3.Size = new Size(79, 14);
            label3.TabIndex = 12;
            label3.Text = "Health Points";
            // 
            // lblplayerMana
            // 
            lblplayerMana.AutoSize = true;
            lblplayerMana.Location = new Point(145, 37);
            lblplayerMana.Name = "lblplayerMana";
            lblplayerMana.Size = new Size(72, 14);
            lblplayerMana.TabIndex = 11;
            lblplayerMana.Text = "Mana Points";
            // 
            // pbarMana
            // 
            pbarMana.Location = new Point(137, 34);
            pbarMana.Name = "pbarMana";
            pbarMana.Size = new Size(128, 21);
            pbarMana.TabIndex = 10;
            // 
            // lblplayerHP
            // 
            lblplayerHP.AutoSize = true;
            lblplayerHP.Location = new Point(3, 37);
            lblplayerHP.Name = "lblplayerHP";
            lblplayerHP.Size = new Size(79, 14);
            lblplayerHP.TabIndex = 9;
            lblplayerHP.Text = "Health Points";
            // 
            // pbarHP
            // 
            pbarHP.Location = new Point(3, 34);
            pbarHP.Name = "pbarHP";
            pbarHP.Size = new Size(128, 21);
            pbarHP.TabIndex = 2;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(3, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(128, 32);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // pbCharacter
            // 
            pbCharacter.BorderStyle = BorderStyle.FixedSingle;
            pbCharacter.Image = Properties.Resources.Wizard;
            pbCharacter.Location = new Point(3, 3);
            pbCharacter.Name = "pbCharacter";
            pbCharacter.Size = new Size(67, 77);
            pbCharacter.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCharacter.TabIndex = 0;
            pbCharacter.TabStop = false;
            pbCharacter.Click += pbCharacter_Click;
            // 
            // panel6
            // 
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(lblplayerSpeed);
            panel6.Controls.Add(label19);
            panel6.Controls.Add(lblplayerDefense);
            panel6.Controls.Add(lblplayerAttack);
            panel6.Controls.Add(label16);
            panel6.Controls.Add(label18);
            panel6.Location = new Point(12, 148);
            panel6.Name = "panel6";
            panel6.Size = new Size(348, 23);
            panel6.TabIndex = 9;
            // 
            // lblplayerSpeed
            // 
            lblplayerSpeed.AutoSize = true;
            lblplayerSpeed.Location = new Point(289, 2);
            lblplayerSpeed.Name = "lblplayerSpeed";
            lblplayerSpeed.Size = new Size(49, 14);
            lblplayerSpeed.TabIndex = 10;
            lblplayerSpeed.Text = "999999";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(237, 2);
            label19.Name = "label19";
            label19.Size = new Size(46, 14);
            label19.TabIndex = 9;
            label19.Text = "Speed:";
            // 
            // lblplayerDefense
            // 
            lblplayerDefense.AutoSize = true;
            lblplayerDefense.Location = new Point(176, 2);
            lblplayerDefense.Name = "lblplayerDefense";
            lblplayerDefense.Size = new Size(49, 14);
            lblplayerDefense.TabIndex = 6;
            lblplayerDefense.Text = "999999";
            // 
            // lblplayerAttack
            // 
            lblplayerAttack.AutoSize = true;
            lblplayerAttack.Location = new Point(52, 2);
            lblplayerAttack.Name = "lblplayerAttack";
            lblplayerAttack.Size = new Size(49, 14);
            lblplayerAttack.TabIndex = 5;
            lblplayerAttack.Text = "999999";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(114, 2);
            label16.Name = "label16";
            label16.Size = new Size(56, 14);
            label16.TabIndex = 3;
            label16.Text = "Defense:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(3, 2);
            label18.Name = "label18";
            label18.Size = new Size(47, 14);
            label18.TabIndex = 1;
            label18.Text = "Attack:";
            // 
            // pbClose
            // 
            pbClose.Image = (Image)resources.GetObject("pbClose.Image");
            pbClose.Location = new Point(366, 1);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(30, 30);
            pbClose.SizeMode = PictureBoxSizeMode.StretchImage;
            pbClose.TabIndex = 1;
            pbClose.TabStop = false;
            pbClose.Click += pbClose_Click;
            pbClose.MouseEnter += pbClose_MouseEnter;
            pbClose.MouseLeave += pbClose_MouseLeave;
            // 
            // btnOp3
            // 
            btnOp3.Location = new Point(229, 507);
            btnOp3.Name = "btnOp3";
            btnOp3.Size = new Size(75, 30);
            btnOp3.TabIndex = 5;
            btnOp3.Text = "Option 3";
            btnOp3.UseVisualStyleBackColor = true;
            btnOp3.Click += btnOp3_Click;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(lbActionLogs);
            panel4.Controls.Add(rtbEventLogs);
            panel4.Location = new Point(12, 339);
            panel4.Name = "panel4";
            panel4.Size = new Size(373, 162);
            panel4.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(108, 23);
            label6.TabIndex = 12;
            label6.Text = "Events Log:";
            // 
            // lbActionLogs
            // 
            lbActionLogs.FormattingEnabled = true;
            lbActionLogs.Items.AddRange(new object[] { "Option 1", "Option 2", "Option 3", "Option 4" });
            lbActionLogs.Location = new Point(3, 97);
            lbActionLogs.Name = "lbActionLogs";
            lbActionLogs.Size = new Size(365, 60);
            lbActionLogs.TabIndex = 11;
            lbActionLogs.MouseMove += lbActionLogs_MouseMove;
            // 
            // rtbEventLogs
            // 
            rtbEventLogs.Location = new Point(3, 26);
            rtbEventLogs.Name = "rtbEventLogs";
            rtbEventLogs.Size = new Size(361, 65);
            rtbEventLogs.TabIndex = 10;
            rtbEventLogs.Text = "";
            // 
            // btnOp4
            // 
            btnOp4.Location = new Point(229, 543);
            btnOp4.Name = "btnOp4";
            btnOp4.Size = new Size(75, 29);
            btnOp4.TabIndex = 7;
            btnOp4.Text = "Option 4";
            btnOp4.UseVisualStyleBackColor = true;
            btnOp4.Click += btnOp4_Click;
            // 
            // btnOp2
            // 
            btnOp2.Location = new Point(94, 543);
            btnOp2.Name = "btnOp2";
            btnOp2.Size = new Size(75, 29);
            btnOp2.TabIndex = 6;
            btnOp2.Text = "Option 2";
            btnOp2.UseVisualStyleBackColor = true;
            btnOp2.Click += btnOp2_Click;
            // 
            // btnOp1
            // 
            btnOp1.Location = new Point(94, 507);
            btnOp1.Name = "btnOp1";
            btnOp1.Size = new Size(75, 30);
            btnOp1.TabIndex = 3;
            btnOp1.Text = "Option 1";
            btnOp1.UseVisualStyleBackColor = true;
            btnOp1.Click += btnOp1_Click;
            // 
            // btnExplore
            // 
            btnExplore.Location = new Point(163, 578);
            btnExplore.Name = "btnExplore";
            btnExplore.Size = new Size(75, 29);
            btnExplore.TabIndex = 13;
            btnExplore.Text = "Explore";
            btnExplore.UseVisualStyleBackColor = true;
            btnExplore.Click += btnExplore_Click;
            // 
            // pnlmonsterInfo
            // 
            pnlmonsterInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlmonsterInfo.Controls.Add(lblmonsterLevel);
            pnlmonsterInfo.Controls.Add(label27);
            pnlmonsterInfo.Controls.Add(panel7);
            pnlmonsterInfo.Controls.Add(label11);
            pnlmonsterInfo.Controls.Add(lblmonsterRarity);
            pnlmonsterInfo.Controls.Add(lblmonsterName);
            pnlmonsterInfo.Controls.Add(label7);
            pnlmonsterInfo.Controls.Add(label2);
            pnlmonsterInfo.Controls.Add(pbEnemy);
            pnlmonsterInfo.Location = new Point(12, 181);
            pnlmonsterInfo.Name = "pnlmonsterInfo";
            pnlmonsterInfo.Size = new Size(373, 152);
            pnlmonsterInfo.TabIndex = 4;
            // 
            // lblmonsterLevel
            // 
            lblmonsterLevel.AutoSize = true;
            lblmonsterLevel.Font = new Font("Tahoma", 20F);
            lblmonsterLevel.Location = new Point(7, 100);
            lblmonsterLevel.Name = "lblmonsterLevel";
            lblmonsterLevel.Size = new Size(60, 33);
            lblmonsterLevel.TabIndex = 16;
            lblmonsterLevel.Text = "999";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(18, 132);
            label27.Name = "label27";
            label27.Size = new Size(35, 14);
            label27.TabIndex = 15;
            label27.Text = "Level";
            // 
            // panel7
            // 
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(label10);
            panel7.Controls.Add(lblmonsterSpeed);
            panel7.Controls.Add(label20);
            panel7.Controls.Add(lblmonsterDefense);
            panel7.Controls.Add(lblmonsterHP);
            panel7.Controls.Add(lblmonsterAttack);
            panel7.Controls.Add(label25);
            panel7.Controls.Add(label26);
            panel7.Controls.Add(pbarMonster);
            panel7.Location = new Point(76, 52);
            panel7.Name = "panel7";
            panel7.Size = new Size(288, 94);
            panel7.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(5, 27);
            label10.Name = "label10";
            label10.Size = new Size(79, 14);
            label10.TabIndex = 16;
            label10.Text = "Health Points";
            // 
            // lblmonsterSpeed
            // 
            lblmonsterSpeed.AutoSize = true;
            lblmonsterSpeed.Location = new Point(234, 49);
            lblmonsterSpeed.Name = "lblmonsterSpeed";
            lblmonsterSpeed.Size = new Size(49, 14);
            lblmonsterSpeed.TabIndex = 10;
            lblmonsterSpeed.Text = "999999";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(167, 49);
            label20.Name = "label20";
            label20.Size = new Size(46, 14);
            label20.TabIndex = 9;
            label20.Text = "Speed:";
            label20.Click += label20_Click;
            // 
            // lblmonsterDefense
            // 
            lblmonsterDefense.AutoSize = true;
            lblmonsterDefense.Location = new Point(73, 66);
            lblmonsterDefense.Name = "lblmonsterDefense";
            lblmonsterDefense.Size = new Size(49, 14);
            lblmonsterDefense.TabIndex = 6;
            lblmonsterDefense.Text = "999999";
            // 
            // lblmonsterHP
            // 
            lblmonsterHP.AutoSize = true;
            lblmonsterHP.Location = new Point(5, 6);
            lblmonsterHP.Name = "lblmonsterHP";
            lblmonsterHP.Size = new Size(79, 14);
            lblmonsterHP.TabIndex = 15;
            lblmonsterHP.Text = "Health Points";
            // 
            // lblmonsterAttack
            // 
            lblmonsterAttack.AutoSize = true;
            lblmonsterAttack.Location = new Point(73, 49);
            lblmonsterAttack.Name = "lblmonsterAttack";
            lblmonsterAttack.Size = new Size(49, 14);
            lblmonsterAttack.TabIndex = 5;
            lblmonsterAttack.Text = "999999";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(5, 66);
            label25.Name = "label25";
            label25.Size = new Size(56, 14);
            label25.TabIndex = 3;
            label25.Text = "Defense:";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(5, 49);
            label26.Name = "label26";
            label26.Size = new Size(47, 14);
            label26.TabIndex = 1;
            label26.Text = "Attack:";
            // 
            // pbarMonster
            // 
            pbarMonster.Location = new Point(5, 3);
            pbarMonster.Name = "pbarMonster";
            pbarMonster.Size = new Size(278, 21);
            pbarMonster.TabIndex = 14;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(0, 0);
            label11.Name = "label11";
            label11.Size = new Size(188, 23);
            label11.TabIndex = 13;
            label11.Text = "Monster Information:";
            // 
            // lblmonsterRarity
            // 
            lblmonsterRarity.AutoSize = true;
            lblmonsterRarity.Location = new Point(295, 30);
            lblmonsterRarity.Name = "lblmonsterRarity";
            lblmonsterRarity.Size = new Size(69, 14);
            lblmonsterRarity.TabIndex = 7;
            lblmonsterRarity.Text = "Uncommon";
            // 
            // lblmonsterName
            // 
            lblmonsterName.AutoSize = true;
            lblmonsterName.Location = new Point(124, 30);
            lblmonsterName.Name = "lblmonsterName";
            lblmonsterName.Size = new Size(86, 14);
            lblmonsterName.TabIndex = 5;
            lblmonsterName.Text = "Monster Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(247, 30);
            label7.Name = "label7";
            label7.Size = new Size(41, 14);
            label7.TabIndex = 2;
            label7.Text = "Rarity:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 30);
            label2.Name = "label2";
            label2.Size = new Size(42, 14);
            label2.TabIndex = 1;
            label2.Text = "Name:";
            // 
            // pbEnemy
            // 
            pbEnemy.Image = Properties.Resources.Assassin;
            pbEnemy.Location = new Point(3, 26);
            pbEnemy.Name = "pbEnemy";
            pbEnemy.Size = new Size(67, 73);
            pbEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemy.TabIndex = 0;
            pbEnemy.TabStop = false;
            // 
            // tmrMonsterAttack
            // 
            tmrMonsterAttack.Interval = 1000;
            tmrMonsterAttack.Tick += tmrMonsterAttack_Tick;
            // 
            // pbInventory
            // 
            pbInventory.Image = Properties.Resources.Inventory;
            pbInventory.Location = new Point(345, 507);
            pbInventory.Name = "pbInventory";
            pbInventory.Size = new Size(40, 40);
            pbInventory.SizeMode = PictureBoxSizeMode.StretchImage;
            pbInventory.TabIndex = 14;
            pbInventory.TabStop = false;
            pbInventory.Click += pbInventory_Click;
            pbInventory.MouseEnter += pbInventory_MouseEnter;
            pbInventory.MouseLeave += pbInventory_MouseLeave;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(397, 619);
            Controls.Add(pbInventory);
            Controls.Add(btnExplore);
            Controls.Add(panel4);
            Controls.Add(btnOp4);
            Controls.Add(btnOp2);
            Controls.Add(btnOp3);
            Controls.Add(pnlmonsterInfo);
            Controls.Add(btnOp1);
            Controls.Add(panel6);
            Controls.Add(pbClose);
            Controls.Add(panel1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmDashboard";
            Text = " ";
            Load += frmDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbCharacter).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            pnlmonsterInfo.ResumeLayout(false);
            pnlmonsterInfo.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbEnemy).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblUsername;
        private PictureBox pbCharacter;
        private PictureBox pbClose;
        private ProgressBar pbarHP;
        private Button btnOp3;
        private Panel panel4;
        private Label label6;
        private RichTextBox rtbEventLogs;
        private Button btnOp4;
        private Button btnOp2;
        private Button btnOp1;
        private Button btnExplore;
        private ListBox lbActionLogs;
        private Panel pnlmonsterInfo;
        private Panel panel5;
        private Label label7;
        private Label label2;
        private PictureBox pbEnemy;
        private Label lblmonsterRarity;
        private Label lblmonsterName;
        private Panel panel6;
        private Label lblplayerDefense;
        private Label lblplayerAttack;
        private Label label16;
        private Label label18;
        private Label label11;
        private Label lblplayerMana1;
        private Label label14;
        private Label lblplayerMana;
        private ProgressBar pbarMana;
        private Label lblplayerHP;
        private Label lblplayerSpeed;
        private Label label19;
        private Label lblmonsterLevel;
        private Label label27;
        private Label label8;
        private Label label3;
        private Panel panel7;
        private Label label10;
        private Label lblmonsterSpeed;
        private Label label20;
        private Label lblmonsterDefense;
        private Label lblmonsterHP;
        private Label lblmonsterAttack;
        private Label label25;
        private Label label26;
        private ProgressBar pbarMonster;
        private System.Windows.Forms.Timer tmrMonsterAttack;
        private ProgressBar pbarLevel;
        private Label label1;
        private Label lblplayerLevel;
        private Label lblGold;
        private Label label99;
        private Label label4;
        private Label lblTitle;
        private Label lblplayerExp;
        private PictureBox pbInventory;
    }
}