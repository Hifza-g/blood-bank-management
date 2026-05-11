namespace BloodManagement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            btnHideShow = new LinkLabel();
            btnlogin = new Button();
            checkBox = new CheckBox();
            label2 = new Label();
            textpassword = new TextBox();
            textuser = new TextBox();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 0, 0);
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnHideShow);
            panel1.Controls.Add(btnlogin);
            panel1.Controls.Add(checkBox);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textpassword);
            panel1.Controls.Add(textuser);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(325, 592);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(95, 563);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 11;
            label4.Text = "Read T/C";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(21, 530);
            label3.Name = "label3";
            label3.Size = new Size(277, 20);
            label3.TabIndex = 10;
            label3.Text = "Accept our Terms and Conditions to Login";
            // 
            // btnHideShow
            // 
            btnHideShow.ActiveLinkColor = Color.Maroon;
            btnHideShow.AutoSize = true;
            btnHideShow.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnHideShow.ForeColor = Color.Black;
            btnHideShow.LinkColor = Color.White;
            btnHideShow.Location = new Point(160, 298);
            btnHideShow.Name = "btnHideShow";
            btnHideShow.Size = new Size(42, 20);
            btnHideShow.TabIndex = 9;
            btnHideShow.TabStop = true;
            btnHideShow.Text = "show";
            btnHideShow.LinkClicked += btnHideShow_LinkClicked;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.White;
            btnlogin.ForeColor = Color.FromArgb(192, 0, 0);
            btnlogin.Location = new Point(95, 435);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(94, 65);
            btnlogin.TabIndex = 8;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // checkBox
            // 
            checkBox.AutoSize = true;
            checkBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            checkBox.ForeColor = Color.White;
            checkBox.Location = new Point(9, 366);
            checkBox.Name = "checkBox";
            checkBox.Size = new Size(88, 21);
            checkBox.TabIndex = 7;
            checkBox.Text = "Accept T/C";
            checkBox.UseVisualStyleBackColor = true;
            checkBox.CheckedChanged += checkBox_CheckedChanged;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Image = Properties.Resources.passwrod1;
            label2.ImageAlign = ContentAlignment.MiddleLeft;
            label2.Location = new Point(9, 265);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 6;
            label2.Text = "Password";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textpassword
            // 
            textpassword.BackColor = SystemColors.MenuBar;
            textpassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textpassword.ForeColor = Color.FromArgb(192, 0, 0);
            textpassword.Location = new Point(52, 321);
            textpassword.Name = "textpassword";
            textpassword.PasswordChar = '*';
            textpassword.Size = new Size(137, 25);
            textpassword.TabIndex = 5;
            textpassword.TextAlign = HorizontalAlignment.Center;
            textpassword.TextChanged += textpassword_TextChanged;
            // 
            // textuser
            // 
            textuser.BackColor = Color.Gainsboro;
            textuser.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textuser.ForeColor = Color.FromArgb(192, 0, 0);
            textuser.Location = new Point(52, 221);
            textuser.Name = "textuser";
            textuser.Size = new Size(137, 25);
            textuser.TabIndex = 4;
            textuser.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Image = Properties.Resources.icons8_name_25;
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(9, 180);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 3;
            label1.Text = "Username";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.login_btn;
            pictureBox2.Location = new Point(9, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(269, 148);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Firebrick;
            pictureBox1.Image = Properties.Resources.bloodmangg;
            pictureBox1.Location = new Point(325, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(786, 585);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Red;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(1092, -3);
            label5.Name = "label5";
            label5.Size = new Size(19, 21);
            label5.TabIndex = 12;
            label5.Text = "x";
            label5.Click += label5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1123, 594);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "login";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private CheckBox checkBox;
        private Label label2;
        private TextBox textpassword;
        private TextBox textuser;
        private Label label1;
        private Button btnlogin;
        private LinkLabel btnHideShow;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private Label label5;
    }
}
