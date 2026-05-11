namespace BloodManagement.Properties
{
    partial class UpdateDonardetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateDonardetails));
            label1 = new Label();
            label2 = new Label();
            txtN = new TextBox();
            button1 = new Button();
            btnclose = new Button();
            btnsave = new Button();
            txtDOB = new DateTimePicker();
            txtBG = new ComboBox();
            txtG = new ComboBox();
            txtA = new RichTextBox();
            txtC = new TextBox();
            txtM = new TextBox();
            txtno = new TextBox();
            txtMN = new TextBox();
            txtFN = new TextBox();
            txtDID = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(297, 9);
            label1.Name = "label1";
            label1.Size = new Size(166, 21);
            label1.TabIndex = 0;
            label1.Text = "UpdateDonarDetails";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(245, 60);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "DonarID";
            // 
            // txtN
            // 
            txtN.Location = new Point(194, 115);
            txtN.Name = "txtN";
            txtN.Size = new Size(116, 23);
            txtN.TabIndex = 2;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Image = Resources.search1;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(501, 53);
            button1.Name = "button1";
            button1.Size = new Size(75, 26);
            button1.TabIndex = 3;
            button1.Text = "Search";
            button1.TextAlign = ContentAlignment.MiddleRight;
            button1.UseVisualStyleBackColor = true;
            // 
            // btnclose
            // 
            btnclose.BackColor = Color.FromArgb(255, 255, 128);
            btnclose.FlatStyle = FlatStyle.Popup;
            btnclose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclose.ForeColor = Color.Black;
            btnclose.Image = (Image)resources.GetObject("btnclose.Image");
            btnclose.Location = new Point(534, 441);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(106, 35);
            btnclose.TabIndex = 51;
            btnclose.Text = "close";
            btnclose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnclose.UseVisualStyleBackColor = false;
            btnclose.Click += btnclose_Click;
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(255, 255, 128);
            btnsave.FlatStyle = FlatStyle.Popup;
            btnsave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsave.ForeColor = Color.Black;
            btnsave.Image = Resources.save;
            btnsave.ImageAlign = ContentAlignment.MiddleLeft;
            btnsave.Location = new Point(220, 441);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(85, 35);
            btnsave.TabIndex = 49;
            btnsave.Text = "Update";
            btnsave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // txtDOB
            // 
            txtDOB.Format = DateTimePickerFormat.Short;
            txtDOB.Location = new Point(194, 275);
            txtDOB.Name = "txtDOB";
            txtDOB.Size = new Size(121, 23);
            txtDOB.TabIndex = 47;
            // 
            // txtBG
            // 
            txtBG.DropDownStyle = ComboBoxStyle.DropDownList;
            txtBG.FormattingEnabled = true;
            txtBG.Items.AddRange(new object[] { "A+", "B+", "AB+", "O+", "O-", "AB-", "A-", "B-" });
            txtBG.Location = new Point(616, 179);
            txtBG.Name = "txtBG";
            txtBG.Size = new Size(121, 23);
            txtBG.TabIndex = 46;
            // 
            // txtG
            // 
            txtG.DropDownStyle = ComboBoxStyle.DropDownList;
            txtG.FormattingEnabled = true;
            txtG.Items.AddRange(new object[] { "Male", "Female", "Other" });
            txtG.Location = new Point(194, 374);
            txtG.Name = "txtG";
            txtG.Size = new Size(121, 23);
            txtG.TabIndex = 45;
            // 
            // txtA
            // 
            txtA.Location = new Point(605, 279);
            txtA.Name = "txtA";
            txtA.Size = new Size(120, 124);
            txtA.TabIndex = 44;
            txtA.Text = "";
            // 
            // txtC
            // 
            txtC.Location = new Point(616, 235);
            txtC.Name = "txtC";
            txtC.Size = new Size(120, 23);
            txtC.TabIndex = 43;
            // 
            // txtM
            // 
            txtM.Location = new Point(616, 113);
            txtM.Name = "txtM";
            txtM.Size = new Size(120, 23);
            txtM.TabIndex = 42;
            // 
            // txtno
            // 
            txtno.Location = new Point(194, 322);
            txtno.Name = "txtno";
            txtno.Size = new Size(121, 23);
            txtno.TabIndex = 41;
            // 
            // txtMN
            // 
            txtMN.Location = new Point(194, 220);
            txtMN.Name = "txtMN";
            txtMN.Size = new Size(121, 23);
            txtMN.TabIndex = 40;
            // 
            // txtFN
            // 
            txtFN.Location = new Point(194, 169);
            txtFN.Name = "txtFN";
            txtFN.Size = new Size(121, 23);
            txtFN.TabIndex = 39;
            // 
            // txtDID
            // 
            txtDID.Location = new Point(326, 57);
            txtDID.Name = "txtDID";
            txtDID.Size = new Size(121, 23);
            txtDID.TabIndex = 38;
            txtDID.TextChanged += txtN_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(501, 275);
            label12.Name = "label12";
            label12.Size = new Size(57, 17);
            label12.TabIndex = 37;
            label12.Text = "Address";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(501, 232);
            label11.Name = "label11";
            label11.Size = new Size(32, 17);
            label11.TabIndex = 36;
            label11.Text = "City";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(501, 179);
            label10.Name = "label10";
            label10.Size = new Size(82, 17);
            label10.TabIndex = 35;
            label10.Text = "BloodGroup";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(518, 115);
            label9.Name = "label9";
            label9.Size = new Size(42, 17);
            label9.TabIndex = 34;
            label9.Text = "Email";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(67, 380);
            label8.Name = "label8";
            label8.Size = new Size(52, 17);
            label8.TabIndex = 33;
            label8.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(67, 323);
            label7.Name = "label7";
            label7.Size = new Size(69, 17);
            label7.TabIndex = 32;
            label7.Text = "MobileNo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(67, 279);
            label6.Name = "label6";
            label6.Size = new Size(36, 17);
            label6.TabIndex = 31;
            label6.Text = "DOB";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(67, 226);
            label5.Name = "label5";
            label5.Size = new Size(89, 17);
            label5.TabIndex = 30;
            label5.Text = "MotherName";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(67, 169);
            label4.Name = "label4";
            label4.Size = new Size(83, 17);
            label4.TabIndex = 29;
            label4.Text = "FatherName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(67, 114);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 28;
            label3.Text = "Name";
            // 
            // UpdateDonardetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Resources.all_page_background_image;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(860, 519);
            Controls.Add(btnclose);
            Controls.Add(btnsave);
            Controls.Add(txtDOB);
            Controls.Add(txtBG);
            Controls.Add(txtG);
            Controls.Add(txtA);
            Controls.Add(txtC);
            Controls.Add(txtM);
            Controls.Add(txtno);
            Controls.Add(txtMN);
            Controls.Add(txtFN);
            Controls.Add(txtDID);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(txtN);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UpdateDonardetails";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UpdateDonardetails";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtN;
        private Button button1;
        private Button btnclose;
        private Button btnsave;
        private DateTimePicker txtDOB;
        private ComboBox txtBG;
        private ComboBox txtG;
        private RichTextBox txtA;
        private TextBox txtC;
        private TextBox txtM;
        private TextBox txtno;
        private TextBox txtMN;
        private TextBox txtFN;
        private TextBox txtDID;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
    }
}