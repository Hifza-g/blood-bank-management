namespace BloodManagement.Properties
{
    partial class stockdecrease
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(stockdecrease));
            txtunits = new ComboBox();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            btnclose = new Button();
            btndecrease = new Button();
            txtbloodgroup = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtunits
            // 
            txtunits.DropDownStyle = ComboBoxStyle.DropDownList;
            txtunits.FlatStyle = FlatStyle.Popup;
            txtunits.FormattingEnabled = true;
            txtunits.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            txtunits.Location = new Point(409, 91);
            txtunits.Name = "txtunits";
            txtunits.Size = new Size(121, 23);
            txtunits.TabIndex = 17;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(329, 92);
            label4.Name = "label4";
            label4.Size = new Size(82, 17);
            label4.TabIndex = 16;
            label4.Text = "units";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(36, 127);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(773, 284);
            dataGridView1.TabIndex = 15;
            // 
            // btnclose
            // 
            btnclose.FlatStyle = FlatStyle.Popup;
            btnclose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclose.Image = (Image)resources.GetObject("btnclose.Image");
            btnclose.ImageAlign = ContentAlignment.MiddleLeft;
            btnclose.Location = new Point(668, 431);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(75, 34);
            btnclose.TabIndex = 14;
            btnclose.Text = "close";
            btnclose.UseVisualStyleBackColor = true;
            btnclose.Click += btnclose_Click;
            // 
            // btndecrease
            // 
            btndecrease.BackColor = Color.Transparent;
            btndecrease.FlatStyle = FlatStyle.Popup;
            btndecrease.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndecrease.Image = Resources.Inc;
            btndecrease.ImageAlign = ContentAlignment.TopLeft;
            btndecrease.Location = new Point(635, 91);
            btndecrease.Name = "btndecrease";
            btndecrease.Size = new Size(108, 30);
            btndecrease.TabIndex = 13;
            btndecrease.Text = "decrease";
            btndecrease.TextAlign = ContentAlignment.TopCenter;
            btndecrease.UseVisualStyleBackColor = false;
            // 
            // txtbloodgroup
            // 
            txtbloodgroup.DropDownStyle = ComboBoxStyle.DropDownList;
            txtbloodgroup.FormattingEnabled = true;
            txtbloodgroup.Items.AddRange(new object[] { "A+", "B+", "AB+", "A-", "B-", "O+", "O-", "AB-" });
            txtbloodgroup.Location = new Point(174, 86);
            txtbloodgroup.Name = "txtbloodgroup";
            txtbloodgroup.Size = new Size(121, 23);
            txtbloodgroup.TabIndex = 12;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(58, 92);
            label2.Name = "label2";
            label2.Size = new Size(90, 22);
            label2.TabIndex = 11;
            label2.Text = "BloodGroup";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(305, 35);
            label1.Name = "label1";
            label1.Size = new Size(131, 21);
            label1.TabIndex = 10;
            label1.Text = "Stock(decrease)";
            // 
            // stockdecrease
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Resources.all_page_background_image;
            ClientSize = new Size(844, 501);
            Controls.Add(txtunits);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            Controls.Add(btnclose);
            Controls.Add(btndecrease);
            Controls.Add(txtbloodgroup);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "stockdecrease";
            Text = "stockdecrease";
            WindowState = FormWindowState.Maximized;
            Load += stockdecrease_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox txtunits;
        private Label label4;
        private DataGridView dataGridView1;
        private Button btnclose;
        private Button btndecrease;
        private ComboBox txtbloodgroup;
        private Label label2;
        private Label label1;
    }
}