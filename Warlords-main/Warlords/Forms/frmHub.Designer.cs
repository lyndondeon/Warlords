namespace Warlords
{
    partial class frmHub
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
            listBox1 = new ListBox();
            rtbEventLogs = new RichTextBox();
            panel3 = new Panel();
            label5 = new Label();
            lblLocation = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            lblLevel = new Label();
            label1 = new Label();
            lblUsername = new Label();
            pbCharacter = new PictureBox();
            progressBar1 = new ProgressBar();
            label6 = new Label();
            label7 = new Label();
            btnSubmit = new Button();
            cbAction = new ComboBox();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCharacter).BeginInit();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "Option 1", "Option 2", "Option 3", "Option 4" });
            listBox1.Location = new Point(12, 267);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(279, 60);
            listBox1.TabIndex = 20;
            // 
            // rtbEventLogs
            // 
            rtbEventLogs.Location = new Point(12, 203);
            rtbEventLogs.Name = "rtbEventLogs";
            rtbEventLogs.Size = new Size(279, 58);
            rtbEventLogs.TabIndex = 19;
            rtbEventLogs.Text = "";
            // 
            // panel3
            // 
            panel3.Controls.Add(label5);
            panel3.Controls.Add(lblLocation);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(12, 89);
            panel3.Name = "panel3";
            panel3.Size = new Size(279, 69);
            panel3.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(112, 50);
            label5.Name = "label5";
            label5.Size = new Size(71, 14);
            label5.TabIndex = 8;
            label5.Text = "000,000.00";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(109, 36);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(41, 14);
            lblLocation.TabIndex = 7;
            lblLocation.Text = "Village";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 50);
            label4.Name = "label4";
            label4.Size = new Size(35, 14);
            label4.TabIndex = 6;
            label4.Text = "Gold:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(62, 23);
            label2.TabIndex = 5;
            label2.Text = "Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 36);
            label3.Name = "label3";
            label3.Size = new Size(57, 14);
            label3.TabIndex = 0;
            label3.Text = "Location:";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblLevel);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblUsername);
            panel1.Controls.Add(pbCharacter);
            panel1.Controls.Add(progressBar1);
            panel1.Location = new Point(12, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(243, 72);
            panel1.TabIndex = 12;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(112, 40);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(21, 14);
            lblLevel.TabIndex = 3;
            lblLevel.Text = "99";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 40);
            label1.Name = "label1";
            label1.Size = new Size(39, 14);
            label1.TabIndex = 2;
            label1.Text = "Level:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(57, 3);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(128, 32);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // pbCharacter
            // 
            pbCharacter.Image = Properties.Resources.Wizard;
            pbCharacter.Location = new Point(3, 3);
            pbCharacter.Name = "pbCharacter";
            pbCharacter.Size = new Size(50, 55);
            pbCharacter.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCharacter.TabIndex = 0;
            pbCharacter.TabStop = false;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(57, 37);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(181, 21);
            progressBar1.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 177);
            label6.Name = "label6";
            label6.Size = new Size(101, 23);
            label6.TabIndex = 9;
            label6.Text = "Events Log";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 349);
            label7.Name = "label7";
            label7.Size = new Size(46, 14);
            label7.TabIndex = 9;
            label7.Text = "Action:";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(216, 345);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 23);
            btnSubmit.TabIndex = 22;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // cbAction
            // 
            cbAction.FormattingEnabled = true;
            cbAction.Location = new Point(64, 345);
            cbAction.Name = "cbAction";
            cbAction.Size = new Size(146, 22);
            cbAction.TabIndex = 23;
            cbAction.Text = "Choose your Action";
            // 
            // frmHub
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(303, 454);
            Controls.Add(cbAction);
            Controls.Add(btnSubmit);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(listBox1);
            Controls.Add(rtbEventLogs);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmHub";
            Text = "frmHub";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbCharacter).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private RichTextBox rtbEventLogs;
        private Panel panel3;
        private Label label5;
        private Label lblLocation;
        private Label label4;
        private Label label2;
        private Label label3;
        private Panel panel1;
        private Label lblLevel;
        private Label label1;
        private Label lblUsername;
        private PictureBox pbCharacter;
        private ProgressBar progressBar1;
        private Label label6;
        private Label label7;
        private Button btnSubmit;
        private ComboBox cbAction;
    }
}