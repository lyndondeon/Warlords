namespace Warlords
{
    partial class frmCharacterCreation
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
            label1 = new Label();
            label2 = new Label();
            tbUsername = new TextBox();
            btnNext = new Button();
            pbClass = new PictureBox();
            lblClass = new Label();
            panel1 = new Panel();
            lblDmgInput = new Label();
            lblHP = new Label();
            lblMVS = new Label();
            lblDFN = new Label();
            lblATK = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            lblInfo = new Label();
            btnPrevChar = new Button();
            btnNextChar = new Button();
            ((System.ComponentModel.ISupportInitialize)pbClass).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 323);
            label1.Name = "label1";
            label1.Size = new Size(42, 14);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(43, 9);
            label2.Name = "label2";
            label2.Size = new Size(318, 39);
            label2.TabIndex = 1;
            label2.Text = "Character Creation";
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(118, 320);
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(178, 22);
            tbUsername.TabIndex = 2;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(180, 356);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 23);
            btnNext.TabIndex = 7;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // pbClass
            // 
            pbClass.Image = Properties.Resources.Wizard;
            pbClass.Location = new Point(11, 70);
            pbClass.Name = "pbClass";
            pbClass.Size = new Size(160, 236);
            pbClass.SizeMode = PictureBoxSizeMode.StretchImage;
            pbClass.TabIndex = 8;
            pbClass.TabStop = false;
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Font = new Font("Tahoma", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClass.Location = new Point(82, 0);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(77, 23);
            lblClass.TabIndex = 10;
            lblClass.Text = "Wizard";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblDmgInput);
            panel1.Controls.Add(lblHP);
            panel1.Controls.Add(lblMVS);
            panel1.Controls.Add(lblDFN);
            panel1.Controls.Add(lblATK);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lblInfo);
            panel1.Controls.Add(lblClass);
            panel1.Location = new Point(167, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(226, 236);
            panel1.TabIndex = 11;
            // 
            // lblDmgInput
            // 
            lblDmgInput.AutoSize = true;
            lblDmgInput.Location = new Point(170, 200);
            lblDmgInput.Name = "lblDmgInput";
            lblDmgInput.Size = new Size(37, 14);
            lblDmgInput.TabIndex = 21;
            lblDmgInput.Text = "Magic";
            // 
            // lblHP
            // 
            lblHP.AutoSize = true;
            lblHP.Location = new Point(186, 176);
            lblHP.Name = "lblHP";
            lblHP.Size = new Size(21, 14);
            lblHP.TabIndex = 20;
            lblHP.Text = "00";
            // 
            // lblMVS
            // 
            lblMVS.AutoSize = true;
            lblMVS.Location = new Point(186, 153);
            lblMVS.Name = "lblMVS";
            lblMVS.Size = new Size(21, 14);
            lblMVS.TabIndex = 19;
            lblMVS.Text = "00";
            // 
            // lblDFN
            // 
            lblDFN.AutoSize = true;
            lblDFN.Location = new Point(186, 128);
            lblDFN.Name = "lblDFN";
            lblDFN.Size = new Size(21, 14);
            lblDFN.TabIndex = 18;
            lblDFN.Text = "00";
            // 
            // lblATK
            // 
            lblATK.AutoSize = true;
            lblATK.Location = new Point(186, 105);
            lblATK.Name = "lblATK";
            lblATK.Size = new Size(21, 14);
            lblATK.TabIndex = 17;
            lblATK.Text = "00";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(13, 200);
            label7.Name = "label7";
            label7.Size = new Size(99, 14);
            label7.TabIndex = 16;
            label7.Text = "Damage Input:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(13, 176);
            label6.Name = "label6";
            label6.Size = new Size(28, 14);
            label6.TabIndex = 15;
            label6.Text = "HP:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 152);
            label5.Name = "label5";
            label5.Size = new Size(49, 14);
            label5.TabIndex = 14;
            label5.Text = "Speed:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(13, 128);
            label4.Name = "label4";
            label4.Size = new Size(60, 14);
            label4.TabIndex = 13;
            label4.Text = "Defense:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 105);
            label3.Name = "label3";
            label3.Size = new Size(52, 14);
            label3.TabIndex = 12;
            label3.Text = "Attack:";
            // 
            // lblInfo
            // 
            lblInfo.Location = new Point(6, 23);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(217, 67);
            lblInfo.TabIndex = 11;
            lblInfo.Text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.";
            lblInfo.UseCompatibleTextRendering = true;
            // 
            // btnPrevChar
            // 
            btnPrevChar.Location = new Point(12, 312);
            btnPrevChar.Name = "btnPrevChar";
            btnPrevChar.Size = new Size(42, 36);
            btnPrevChar.TabIndex = 12;
            btnPrevChar.Text = "<<";
            btnPrevChar.UseVisualStyleBackColor = true;
            btnPrevChar.Click += btnPrevChar_Click;
            // 
            // btnNextChar
            // 
            btnNextChar.Location = new Point(351, 312);
            btnNextChar.Name = "btnNextChar";
            btnNextChar.Size = new Size(42, 36);
            btnNextChar.TabIndex = 13;
            btnNextChar.Text = ">>";
            btnNextChar.UseVisualStyleBackColor = true;
            btnNextChar.Click += btnNextChar_Click;
            // 
            // frmCharacterCreation
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 391);
            Controls.Add(btnNextChar);
            Controls.Add(btnPrevChar);
            Controls.Add(panel1);
            Controls.Add(pbClass);
            Controls.Add(btnNext);
            Controls.Add(tbUsername);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmCharacterCreation";
            Text = "Character Creation";
            Load += frmCharacterCreation_Load;
            ((System.ComponentModel.ISupportInitialize)pbClass).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbUsername;
        private Button btnNext;
        private PictureBox pbClass;
        private Label lblClass;
        private Panel panel1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblInfo;
        private Label label6;
        private Label label7;
        private Label lblDFN;
        private Label lblATK;
        private Label lblHP;
        private Label lblMVS;
        private Label lblDmgInput;
        private Button btnPrevChar;
        private Button btnNextChar;
    }
}