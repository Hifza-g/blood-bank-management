namespace BloodManagement.Properties
{
    partial class stockincrease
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(stockincrease));
            label1 = new Label();
            label2 = new Label();
            txtbloodgroup = new ComboBox();
            btnincrease = new Button();
            btnclose = new Button();
            dataGridView1 = new DataGridView();
            label4 = new Label();
            txtunits = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(302, 27);
            label1.Name = "label1";
            label1.Size = new Size(127, 21);
            label1.TabIndex = 0;
            label1.Text = "Stock(Increase)";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(55, 84);
            label2.Name = "label2";
            label2.Size = new Size(90, 22);
            label2.TabIndex = 1;
            label2.Text = "BloodGroup";
            // 
            // txtbloodgroup
            // 
            txtbloodgroup.DropDownStyle = ComboBoxStyle.DropDownList;
            txtbloodgroup.FormattingEnabled = true;
            txtbloodgroup.Items.AddRange(new object[] { "A+", "B+", "AB+", "A-", "B-", "O+", "O-", "AB-" });
            txtbloodgroup.Location = new Point(171, 78);
            txtbloodgroup.Name = "txtbloodgroup";
            txtbloodgroup.Size = new Size(121, 23);
            txtbloodgroup.TabIndex = 2;
            // 
            // btnincrease
            // 
            btnincrease.BackColor = Color.Transparent;
            btnincrease.FlatStyle = FlatStyle.Popup;
            btnincrease.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnincrease.Image = Resources.Inc;
            btnincrease.ImageAlign = ContentAlignment.TopLeft;
            btnincrease.Location = new Point(632, 83);
            btnincrease.Name = "btnincrease";
            btnincrease.Size = new Size(108, 30);
            btnincrease.TabIndex = 4;
            btnincrease.Text = "increase";
            btnincrease.TextAlign = ContentAlignment.TopCenter;
            btnincrease.UseVisualStyleBackColor = false;
            // 
            // btnclose
            // 
            btnclose.FlatStyle = FlatStyle.Popup;
            btnclose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclose.Image = (Image)resources.GetObject("btnclose.Image");
            btnclose.ImageAlign = ContentAlignment.MiddleLeft;
            btnclose.Location = new Point(665, 423);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(75, 34);
            btnclose.TabIndex = 6;
            btnclose.Text = "close";
            btnclose.UseVisualStyleBackColor = true;
            btnclose.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(33, 119);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(773, 284);
            dataGridView1.TabIndex = 7;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(326, 84);
            label4.Name = "label4";
            label4.Size = new Size(82, 17);
            label4.TabIndex = 8;
            label4.Text = "units";
            // 
            // txtunits
            // 
            txtunits.DropDownStyle = ComboBoxStyle.DropDownList;
            txtunits.FlatStyle = FlatStyle.Popup;
            txtunits.FormattingEnabled = true;
            txtunits.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            txtunits.Location = new Point(406, 83);
            txtunits.Name = "txtunits";
            txtunits.Size = new Size(121, 23);
            txtunits.TabIndex = 9;
            // 
            // stockincrease
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Resources.all_page_background_image;
            ClientSize = new Size(860, 590);
            Controls.Add(txtunits);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            Controls.Add(btnclose);
            Controls.Add(btnincrease);
            Controls.Add(txtbloodgroup);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "stockincrease";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "stockincrease";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox txtbloodgroup;
        private Button btnincrease;
        private Button btnclose;
        private DataGridView dataGridView1;
        private Label label4;
        private ComboBox txtunits;
    }
}